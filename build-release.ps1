<#
Builds the signed Mosaic app for a phone: artifacts\Mosaic-<version>.apk
The first run also creates the signing key.

    powershell -ExecutionPolicy Bypass -File .\build-release.ps1

Keep the key file and its password. Without both, a phone will not accept updates,
and the app has to be uninstalled first, which deletes its logs.
#>
param([string]$KeyFile = "$HOME\MosaicKey\mosaic.keystore")

$ErrorActionPreference = 'Stop'
$alias = 'mosaic'

function Read-Password([string]$Prompt) {
    # NetworkCredential is the simplest way to turn hidden input back into text.
    [Net.NetworkCredential]::new('', (Read-Host $Prompt -AsSecureString)).Password
}

function Stop-OnError([string]$Message) {
    if ($LASTEXITCODE -ne 0) { throw $Message }
}

# Terminals opened before the tools were installed do not know where they are.
$env:JAVA_HOME = [Environment]::GetEnvironmentVariable('JAVA_HOME', 'Machine')
$env:ANDROID_HOME = [Environment]::GetEnvironmentVariable('ANDROID_HOME', 'User')
$keytool = Join-Path $env:JAVA_HOME 'bin\keytool.exe'
$isNewKey = -not (Test-Path $KeyFile)

# The password is passed on by the name of this variable, so it never appears in a command or a file.
$passwordWasSet = [bool]$env:MOSAIC_KEY_PASSWORD
try {
    if (-not $passwordWasSet) {
        if ($isNewKey) { Write-Host "No signing key yet. Choose a password for a new one (6 characters or more)." }
        $env:MOSAIC_KEY_PASSWORD = Read-Password 'Signing key password'
        if ($isNewKey -and (Read-Password 'Same password again') -cne $env:MOSAIC_KEY_PASSWORD) { throw 'The passwords are different. Nothing was created.' }
    }
    if ($env:MOSAIC_KEY_PASSWORD.Length -lt 6) { throw 'The password needs 6 characters or more.' }

    if ($isNewKey) {
        New-Item -ItemType Directory -Force (Split-Path $KeyFile) | Out-Null
        & $keytool -genkeypair -keystore $KeyFile -alias $alias -keyalg RSA -keysize 4096 -validity 18250 `
            -dname 'CN=Mosaic' -storetype PKCS12 -storepass:env MOSAIC_KEY_PASSWORD
        Stop-OnError 'The key could not be created.'
        Write-Host "Key created: $KeyFile"
    }
    else {
        & $keytool -list -keystore $KeyFile -alias $alias -storepass:env MOSAIC_KEY_PASSWORD | Out-Null
        Stop-OnError 'That password does not open the key.'
    }

    Write-Host 'Building. This takes a minute or two.'
    $project = Join-Path $PSScriptRoot 'src\Mosaic.App\Mosaic.App.csproj'
    # No build servers: they stay running afterwards, and would still hold the password.
    dotnet build $project -c Release --nologo -v quiet --disable-build-servers -nodeReuse:false `
        -p:AndroidPackageFormat=apk -p:AndroidKeyStore=true "-p:AndroidSigningKeyStore=$KeyFile" "-p:AndroidSigningKeyAlias=$alias" `
        -p:AndroidSigningStorePass=env:MOSAIC_KEY_PASSWORD -p:AndroidSigningKeyPass=env:MOSAIC_KEY_PASSWORD
    Stop-OnError 'The build failed.'
}
finally {
    if (-not $passwordWasSet) { Remove-Item Env:MOSAIC_KEY_PASSWORD -ErrorAction SilentlyContinue }
}

$version = ([xml](Get-Content $project)).SelectSingleNode('//ApplicationDisplayVersion').InnerText
$apk = Join-Path $PSScriptRoot "artifacts\Mosaic-$version.apk"
New-Item -ItemType Directory -Force (Split-Path $apk) | Out-Null
Copy-Item (Join-Path $PSScriptRoot 'src\Mosaic.App\bin\Release\net11.0-android\app.mosaic.habits-Signed.apk') $apk -Force

$apksigner = Get-ChildItem "$env:ANDROID_HOME\build-tools\*\apksigner.bat" | Select-Object -Last 1
& $apksigner.FullName verify $apk
Stop-OnError 'The finished app is not signed correctly.'
Write-Host "Ready: $apk"
if ($isNewKey) { Write-Host "Now copy $KeyFile somewhere safe, and keep the password with it." }

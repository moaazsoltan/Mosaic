// Dates and streaks. No screen and no storage here, so it is easy to test.
// A day is a 'YYYY-MM-DD' string in the phone's own time zone.
const pad = n => String(n).padStart(2, '0');
export const toDay = d => `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
// Noon avoids clock changes moving a date to the day before.
export const fromDay = s => { const [y, m, d] = s.split('-').map(Number); return new Date(y, m - 1, d, 12); };
export const addDays = (s, n) => { const d = fromDay(s); d.setDate(d.getDate() + n); return toDay(d); };
export const weekday = s => (fromDay(s).getDay() + 6) % 7; // Monday is 0

export const isDue = (habit, day) => habit.days.includes(weekday(day));

// Planned days done in a row. Today does not break a streak until it is over,
// and days the habit is not planned for are skipped.
export function streak(habit, isDone, today, firstDay) {
  let count = 0;
  for (let day = today; day >= firstDay; day = addDays(day, -1)) {
    if (isDone(day)) count++;
    else if (isDue(habit, day) && day !== today) break;
  }
  return count;
}

export function monthDays(year, month) {
  const n = new Date(year, month + 1, 0).getDate();
  return Array.from({ length: n }, (_, i) => `${year}-${pad(month + 1)}-${pad(i + 1)}`);
}

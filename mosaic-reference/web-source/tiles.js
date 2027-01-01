// Six tile patterns, drawn as SVG on a 40 x 40 grid.
// a = light glaze, b = second tone.
export const COLOURS = [
  { name: 'Cobalt', base: '#2447a8', a: '#dfe9ff', b: '#6f9bf0' },
  { name: 'Turquoise', base: '#0b7f86', a: '#d5f5ef', b: '#4fc4bd' },
  { name: 'Tomato', base: '#c43d2c', a: '#ffe7dc', b: '#f39477' },
  { name: 'Mustard', base: '#b87a0a', a: '#fff3cf', b: '#f2c34f' },
  { name: 'Leaf', base: '#3a7443', a: '#e6f5d5', b: '#93c96f' },
  { name: 'Plum', base: '#7b3a73', a: '#fbe3f4', b: '#cf8cc2' },
];
export const PATTERNS = [
  { name: 'Star', shapes: [['b', 'M0 0H13L0 13ZM40 0V13L27 0ZM40 40H27L40 27ZM0 40V27L13 40Z'], ['a', 'M20 3L25 15L37 20L25 25L20 37L15 25L3 20L15 15Z']] },
  { name: 'Petals', shapes: [['a', 'M2 2Q20 2 20 20Q2 20 2 2ZM38 2Q38 20 20 20Q20 2 38 2ZM38 38Q20 38 20 20Q38 20 38 38ZM2 38Q2 20 20 20Q20 38 2 38Z'], ['b', 'M20 14L26 20L20 26L14 20Z']] },
  { name: 'Pinwheel', shapes: [['a', 'M0 0H20V20ZM40 0V20H20ZM40 40H20V20ZM0 40V20H20Z'], ['b', 'M20 0H40L20 20ZM20 40H0L20 20Z']] },
  { name: 'Diamond', shapes: [['a', 'M20 0L40 20L20 40L0 20Z'], ['base', 'M20 8L32 20L20 32L8 20Z'], ['b', 'M20 14L26 20L20 26L14 20Z']] },
  { name: 'Arches', shapes: [['a', 'M0 40V4A36 36 0 0 1 36 40Z'], ['base', 'M0 40V14A26 26 0 0 1 26 40Z'], ['b', 'M0 40V24A16 16 0 0 1 16 40Z']] },
  { name: 'Waves', shapes: [['a', 'M0 20A10 10 0 0 1 20 20A10 10 0 0 0 40 20V30A10 10 0 0 1 20 30A10 10 0 0 0 0 30Z'], ['b', 'M0 0H20A10 10 0 0 1 0 0ZM20 40A10 10 0 0 1 40 40Z']] },
];
const NS = 'http://www.w3.org/2000/svg';
export function tile(pattern, colour) {
  const c = COLOURS[colour] ?? COLOURS[0];
  const svg = document.createElementNS(NS, 'svg');
  svg.setAttribute('viewBox', '0 0 40 40');
  svg.setAttribute('aria-hidden', 'true');
  const add = (fill, d) => {
    const p = document.createElementNS(NS, 'path');
    p.setAttribute('fill', c[fill]); p.setAttribute('d', d); svg.append(p);
  };
  add('base', 'M0 0H40V40H0Z');
  for (const [fill, d] of (PATTERNS[pattern] ?? PATTERNS[0]).shapes) add(fill, d);
  return svg;
}

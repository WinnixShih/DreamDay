/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,ts,jsx,tsx}'],
  theme: {
    extend: {
      colors: {
        dream: {
          bg: '#0f0a1e',
          surface: '#1a1035',
          border: '#2d2060',
          accent: '#7c3aed',
          glow: '#a78bfa',
        },
      },
    },
  },
  plugins: [],
}

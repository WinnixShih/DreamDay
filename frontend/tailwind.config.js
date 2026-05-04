/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,ts,jsx,tsx}'],
  theme: {
    extend: {
      colors: {
        dream: {
          bg:          '#f0f9fc',
          surface:     '#ffffff',
          border:      '#c0e9f0',
          primary:     '#e0ffff',
          accent:      '#d4a5f5',
          secondary:   '#f8a8d8',
          glow:        '#006d87',
          text:        '#1a4d5e',
          'text-soft': '#2a4858',
          muted:       '#3f6b78',
        },
      },
      keyframes: {
        fadeInUp: {
          '0%':   { opacity: '0', transform: 'translateY(12px)' },
          '100%': { opacity: '1', transform: 'translateY(0)' },
        },
      },
      animation: {
        'fade-in-up': 'fadeInUp 0.4s ease-out',
      },
    },
  },
  plugins: [],
}

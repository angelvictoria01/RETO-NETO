/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,jsx}'],
  theme: {
    extend: {
      colors: {
        // ── Equivalentes digitales aproximados de los Pantone del manual FASTI.
        // La referencia maestra sigue siendo Pantone (376 C / 116 C / Warm Red C).
        fasti: {
          green: '#6BC248',
          greenDeep: '#4E9E2E',
          greenInk: '#2F6B1C',
          greenSoft: '#E8F5E1',
          greenMist: '#F3FAEF',
          yellow: '#FFC23C',
          yellowSoft: '#FFF3D6',
          red: '#FF5231',
          redSoft: '#FFE7E1',
        },
        ink: {
          DEFAULT: '#1D2B18',
          soft: '#4B5A46',
          muted: '#7C8A78',
          line: '#E3EADF',
        },
        // Paleta categórica para series de datos — validada para daltonismo
        // (deutan/protan/tritan) sobre superficie clara.
        series: {
          telcel: '#55A437',
          att: '#155E8F',
          movistar: '#BC70C4',
          omv: '#B93D0B',
        },
      },
      fontFamily: {
        sans: ['"Fasti Sans"', 'Inter', 'system-ui', '-apple-system', 'Segoe UI', 'sans-serif'],
        display: ['"Fasti Display"', '"Poetsen One"', 'Inter', 'system-ui', 'sans-serif'],
      },
      borderRadius: {
        card: '20px',
        pill: '999px',
      },
      boxShadow: {
        card: '0 1px 2px rgba(29,43,24,0.04), 0 8px 24px -12px rgba(29,43,24,0.14)',
        lift: '0 2px 4px rgba(29,43,24,0.05), 0 18px 40px -18px rgba(29,43,24,0.22)',
      },
    },
  },
  plugins: [],
};

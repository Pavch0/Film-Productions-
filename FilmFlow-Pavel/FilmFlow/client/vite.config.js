import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// Заявките към /api се препращат към ASP.NET Core API-то, за да работят бисквитките без CORS
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': { target: 'http://localhost:5187', changeOrigin: false },
    },
  },
})

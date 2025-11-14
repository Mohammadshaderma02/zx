import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vite.dev/config/
export default defineConfig({
  base: '/EmployeePortal', // ✅ This is required when deploying under a sub-path
  plugins: [react()],
})

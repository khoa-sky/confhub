import { defineConfig } from "vitest/config";
import react from "@vitejs/plugin-react";
import tailwindcss from "@tailwindcss/vite";
export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: { port: 5173, proxy: { "/api": { target: "http://localhost:5000", changeOrigin: true } } },
  test: { include: ["src/**/*.test.{ts,tsx}"], environment: "jsdom", environmentOptions: { jsdom: { url: "http://localhost:5173" } } },
});

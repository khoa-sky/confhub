import { defineConfig } from "vitest/config";
import react from "@vitejs/plugin-react";
import tailwindcss from "@tailwindcss/vite";
export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: { port: 5173, proxy: { "/api": { target: process.env.VITE_API_TARGET ?? "http://localhost:5129", changeOrigin: true } } },
  test: { include: ["src/**/*.test.{ts,tsx}"], environment: "jsdom", environmentOptions: { jsdom: { url: "http://localhost:5173" } } },
});

import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      // Ajustar target al puerto que imprime `dotnet run` (https por defecto).
      "/api": {
        target: "http://localhost:55016",
        changeOrigin: true,
        secure: false,
      },
    },
  },
});

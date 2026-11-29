import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import "./index.css";

// TODO [FE-1]: Wire QueryClientProvider and RouterProvider from ./app/router
createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <main className="p-6">
      <h1 className="text-xl font-bold">ConfHub Frontend Skeleton</h1>
      <p>TODO [FE-1]: Mount app router and layout.</p>
    </main>
  </StrictMode>
);

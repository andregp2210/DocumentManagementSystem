import { Toaster } from "./modules/core/components/ui/sonner";
import { AppRouter } from "./modules/core/routes/AppRouter";
import "@/modules/core/lib/axiosConfig";

function App() {
  return (
    <>
      <AppRouter />
      <Toaster
        position="top-right"
        theme="light"
        toastOptions={{
          style: {
            borderRadius: "10px",
            padding: "12px",
            fontSize: "14px",
          },
          className: "shadow-lg",
        }}
        richColors
      />
    </>
  );
}

export default App;

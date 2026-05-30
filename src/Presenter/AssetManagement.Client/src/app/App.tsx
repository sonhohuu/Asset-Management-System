import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { BrowserRouter, Route, Routes } from "react-router-dom";

import { Toaster } from "@/components/ui/sonner";
import { AppLayout } from "@/layouts/AppLayout";

import { appRoutes, publicRoutes } from "./router/routes";
import { ProtectedRoute } from "./router/ProtectedRoute";
import { AuthProvider } from "@/providers/AuthProvider";
import { PublicLayout } from "@/layouts/PublicLayout";

const queryClient = new QueryClient();

function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <AuthProvider>
        <BrowserRouter>
          <Routes>
            <Route element={<PublicLayout />}>
              <Route
                path={publicRoutes.login.path}
                element={publicRoutes.login.element}
              />
            </Route>

            <Route
              path={publicRoutes.test.path}
              element={publicRoutes.test.element}
            />

            <Route element={<ProtectedRoute />}>
              <Route element={<AppLayout />}>
                {appRoutes.map((route) => (
                  <Route
                    key={route.path}
                    element={
                      <ProtectedRoute allowedRoles={route.allowedRoles} />
                    }
                  >
                    <Route path={route.path} element={route.element} />
                  </Route>
                ))}
              </Route>
            </Route>

            <Route element={<PublicLayout />}>
              <Route
                path={publicRoutes.notFound.path}
                element={publicRoutes.notFound.element}
              />
            </Route>
          </Routes>
        </BrowserRouter>
      </AuthProvider>
      <Toaster position="top-right" theme="light" richColors />
    </QueryClientProvider>
  );
}

export default App;

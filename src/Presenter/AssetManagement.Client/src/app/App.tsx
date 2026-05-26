import { BrowserRouter, Route, Routes } from "react-router-dom";

import { Toaster } from "@/components/ui/sonner";
import { AppLayout } from "@/layouts/AppLayout";

import { appRoutes, publicRoutes } from "./router/routes";
import { ProtectedRoute } from "./router/ProtectedRoute";

function App() {
  return (
    <>
      <BrowserRouter>
        <Routes>
          <Route
            path={publicRoutes.login.path}
            element={publicRoutes.login.element}
          />

          <Route
            path={publicRoutes.test.path}
            element={publicRoutes.test.element}
          />

          <Route element={<ProtectedRoute />}>
            <Route element={<AppLayout />}>
              {appRoutes.map((route) => (
                <Route
                  key={route.path}
                  element={<ProtectedRoute allowedRoles={route.allowedRoles} />}
                >
                  <Route path={route.path} element={route.element} />
                </Route>
              ))}
            </Route>
          </Route>

          <Route
            path={publicRoutes.notFound.path}
            element={publicRoutes.notFound.element}
          />
        </Routes>
      </BrowserRouter>
      <Toaster position="top-right" theme="light" richColors />
    </>
  );
}

export default App;

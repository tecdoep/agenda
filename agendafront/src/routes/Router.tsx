import BlankLayout from "@/components/BlankLayout";
import Layout from "@/components/Layout";
import { LazyRoute } from "@/components/LazyRoute";
import ApoyosPage from "@/pages/catalogos/ApoyosPage";
import PersonasPage from "@/pages/catalogos/PersonasPage";
import ReporteSeguimiento from "@/pages/Reportes/ReporteSeguimiento";
import SeguimientoEventoPage from "@/pages/SeguimientoEventoPage";

import ProtectedRoutes from "@/security/ProtectedRoutes";
import { RoleGuard } from "@/security/RoleGuard";
import { lazy } from "react";
import { createBrowserRouter, Navigate } from "react-router";

const Auth = lazy(() => import("@/pages/Auth"));
const Dashboard = lazy(() => import("@/pages/Dashboard"));
const CalendarPage = lazy(() => import("@/pages/CalendarPage"));
const Search = lazy(() => import("@/pages/Search"));
const Profile = lazy(() => import("@/pages/Profile"));
const SeguimientosPage = lazy(() => import("@/pages/SegumientosPage"));
const Users = lazy(() => import("@/pages/Users"));
const Error = lazy(() => import("@/security/Error"));

const Router = [
  {
    path: "/",
    element: <Navigate to="/auth" replace />,
  },
  {
    path: "/auth",
    element: <BlankLayout />,
    children: [
      {
        path: "",
        element: (
          <LazyRoute>
            <Auth />
          </LazyRoute>
        ),
      },
      {
        path: "404",
        element: (
          <LazyRoute>
            <Error />
          </LazyRoute>
        ),
      },
    ],
  },
  {
    element: <ProtectedRoutes claims={["auth"]} />,
    children: [
      {
        path: "/",
        element: <Layout />,
        children: [
          {
            path: "dashboard",
            element: (
              <LazyRoute>
                <RoleGuard blockedRoles={["seguimiento"]}>
                  <Dashboard />
                </RoleGuard>
              </LazyRoute>
            ),
          },
          {
            path: "calendar",
            element: (
              <LazyRoute>
                <RoleGuard blockedRoles={["seguimiento"]}>
                  <CalendarPage />
                </RoleGuard>
              </LazyRoute>
            ),
          },
          {
            path: "search",
            element: (
              <LazyRoute>
                <RoleGuard blockedRoles={["seguimiento"]}>
                  <Search />
                </RoleGuard>
              </LazyRoute>
            ),
          },
          {
            path: "profile",
            element: (
              <LazyRoute>
                <Profile />
              </LazyRoute>
            ),
          },
          {
            path: "seguimientos",
            element: (
              <LazyRoute>
                <SeguimientosPage />
              </LazyRoute>
            ),
          },
          {
            path: "/seguimientos/:id",
            element: (
              <LazyRoute>
                <SeguimientoEventoPage />
              </LazyRoute>
            ),
          },
          {
            path: "users",
            element: (
              <LazyRoute>
                <RoleGuard allowedRoles={["administrador"]}>
                  <Users />
                </RoleGuard>
              </LazyRoute>
            ),
          },
          {
            path: "catalogo/apoyos",
            element: (
              <LazyRoute>
                <RoleGuard allowedRoles={["administrador"]}>
                  <ApoyosPage />
                </RoleGuard>
              </LazyRoute>
            ),
          },
          {
            path: "catalogo/personas",
            element: (
              <LazyRoute>
                <RoleGuard allowedRoles={["administrador"]}>
                  <PersonasPage />
                </RoleGuard>
              </LazyRoute>
            ),
          },
          {
            path: "reportes/segumiento",
            element: (
              <LazyRoute>
                <RoleGuard allowedRoles={["administrador", "capturista"]}>
                  <ReporteSeguimiento />
                </RoleGuard>
              </LazyRoute>
            ),
          },
          {
            path: "404",
            element: (
              <LazyRoute>
                <Error />
              </LazyRoute>
            ),
          },
        ],
      },
    ],
  },
  {
    path: "*",
    element: <Navigate to="/auth/404" replace />,
  },
];

const router = createBrowserRouter(Router, {
  basename: "/agenda",
});
export default router;

import { AdminRoute } from "@/components/AdminRoute";
import BlankLayout from "@/components/BlankLayout";
import Layout from "@/components/Layout";
import { LazyRoute } from "@/components/LazyRoute";

import ProtectedRoutes from "@/security/ProtectedRoutes";
import { lazy } from "react";
import { createBrowserRouter, Navigate } from "react-router";

const Auth = lazy(() => import("@/pages/Auth"));
const Dashboard = lazy(() => import("@/pages/Dashboard"));
const CalendarPage = lazy(() => import("@/pages/CalendarPage"));
const Search = lazy(() => import("@/pages/Search"));
const Profile = lazy(() => import("@/pages/Profile"));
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
                <Dashboard />
              </LazyRoute>
            ),
          },
          {
            path: "calendar",
            element: (
              <LazyRoute>
                <CalendarPage />
              </LazyRoute>
            ),
          },
          {
            path: "search",
            element: (
              <LazyRoute>
                <Search />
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
            path: "users",
            element: (
              <LazyRoute>
                <AdminRoute>
                  <Users />
                </AdminRoute>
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

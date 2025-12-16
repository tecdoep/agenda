import { AdminRoute } from "@/components/AdminRoute";
import BlankLayout from "@/components/BlankLayout";
import Layout from "@/components/Layout";
import Auth from "@/pages/Auth";
import CalendarPage from "@/pages/CalendarPage";
import Dashboard from "@/pages/Dashboard";
import Profile from "@/pages/Profile";
import Search from "@/pages/Search";
import Users from "@/pages/Users";
import Error from "@/security/Error";
import ProtectedRoutes from "@/security/ProtectedRoutes";
import { createBrowserRouter, Navigate } from "react-router";

const Router = [
  {
    path: "/",
    element: <Navigate to="/auth" replace />,
  },
  {
    path: "/auth",
    element: <BlankLayout />,
    children: [
      { path: "", element: <Auth /> },
      { path: "404", element: <Error /> },
    ],
  },
  {
    element: <ProtectedRoutes claims={["auth"]} />,
    children: [
      {
        path: "/",
        element: <Layout />,
        children: [
          { path: "dashboard", element: <Dashboard /> },
          { path: "calendar", element: <CalendarPage /> },
          { path: "search", element: <Search /> },
          { path: "profile", element: <Profile /> },
          {
            path: "users",
            element: (
              <AdminRoute>
                <Users />
              </AdminRoute>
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

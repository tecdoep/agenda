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
    element: <ProtectedRoutes claims={["auth"]} />,
    children: [
      {
        path: "/",
        element: <Layout />,
        children: [
          { path: "/dashboard", exact: true, element: <Dashboard /> },
          { path: "/calendar", element: <CalendarPage /> },
          { path: "/search", element: <Search /> },
          { path: "/profile", element: <Profile /> },
          { path: "/users", element: <Users /> },
          { path: "*", element: <Navigate to="/auth/404" /> },
        ],
      },
    ],
  },
  {
    path: "/",
    element: <BlankLayout />,
    children: [
      { path: "/auth", exact: true, element: <Auth /> },
      { path: "/auth/404", element: <Error /> },
      { path: "*", element: <Navigate to="/auth/404" /> },
    ],
  },
];

const router = createBrowserRouter(Router);
export default router;

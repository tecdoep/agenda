import { getToken, logout } from "@/context/Jwt";
import axios from "axios";
import { toast } from "sonner";

export const agendaApi = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  timeout: 50000,
  headers: {
    "Content-Type": "application/json",
    "Access-Control-Allow-Origin": "*",
  },
});

agendaApi.interceptors.request.use((config) => {
  const token = getToken();
  if (token) {
    if (!isTokenValid(token)) {
      logout();
      toast.error("Tu sesión ha expirado.");
      window.location.href = "/agenda/auth";
      return Promise.reject(new Error("Token expired"));
    }

    if (isTokenExpiringSoon(token)) {
      toast.warning("Tu sesión está por vencer. Serás redirigido al login.");
      window.location.href = "/agenda/auth";
      return Promise.reject(new Error("Token expiring soon"));
    }
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

const isTokenValid = (token: string): boolean => {
  try {
    const payload = JSON.parse(atob(token.split(".")[1]));
    const currentTime = Date.now() / 1000;
    return payload.exp > currentTime;
  } catch (error) {
    return false;
  }
};
const isTokenExpiringSoon = (token: string): boolean => {
  try {
    const payload = JSON.parse(atob(token.split(".")[1]));
    const currentTime = Date.now() / 1000;
    const expirationTime = payload.exp;
    return expirationTime - currentTime < 300;
  } catch (error) {
    return true;
  }
};

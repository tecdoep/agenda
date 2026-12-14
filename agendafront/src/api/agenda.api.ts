import { getRefreshToken, getToken, logout, saveToken } from "@/context/Jwt";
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

agendaApi.interceptors.request.use(async (config) => {
  let token = getToken();
  if (token) {
    if (!isTokenValid(token)) {
      logout();
      toast.error("Tu sesión ha expirado.");
      window.location.href = "/agenda/auth";
      return Promise.reject(new Error("Token expired"));
    }

    if (isTokenExpiringSoon(token)) {
      const refreshToken = getRefreshToken();
      const { data } = await axios.post("/user/refresh", { refreshToken });
      saveToken(data);
      token = getToken();
    }
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

agendaApi.interceptors.response.use(
  (res) => res,
  async (error) => {
    const original = error.config;
    if (error.response?.status === 401 && !original._retry) {
      original._retry = true;
      const refreshToken = getRefreshToken();
      const { data } = await axios.post("/user/refresh", { refreshToken });
      saveToken(data);
      original.headers.Authorization = `Bearer ${data.token}`;
      return agendaApi(original);
    }

    return Promise.reject(error);
  },
);

agendaApi.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response && error.response.status === 403) {
      toast.error("No tienes permisos para realizar esta acción.");
    }
    return Promise.reject(error);
  },
);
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

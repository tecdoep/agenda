import type Claim from "./Claim";

interface AuthResponse {
  token: string;
  refreshToken: string;
  expiresIn: number;
}

const tokenKey = "token";
const refreshTokenKey = "refreshToken";
const expiresInKey = "expiresIn";

export function saveToken(auth: AuthResponse) {
  localStorage.setItem(tokenKey, auth.token);
  localStorage.setItem(refreshTokenKey, auth.refreshToken);
  localStorage.setItem(expiresInKey, auth.expiresIn.toString());
}

export function logout() {
  localStorage.removeItem(tokenKey);
  localStorage.removeItem(refreshTokenKey);
  localStorage.removeItem(expiresInKey);
}

export function getClaims() {
  const token = localStorage.getItem(tokenKey);
  const expiresIn = localStorage.getItem(expiresInKey);
  if (!token || !expiresIn) {
    return [];
  }
  const expirationDate = new Date(
    new Date().getTime() + parseInt(expiresIn) * 1000,
  );

  if (isNaN(expirationDate.getTime()) || expirationDate < new Date()) {
    return [];
  }

  try {
    const base64Url = token.split(".")[1];
    const base64 = base64Url.replace(/-/g, "+").replace(/_/g, "/");
    const jsonPayload = decodeURIComponent(
      atob(base64)
        .split("")
        .map((c) => "%" + ("00" + c.charCodeAt(0).toString(16)).slice(-2))
        .join(""),
    );
    const dataToken = JSON.parse(jsonPayload);
    const claims: Claim[] = Object.entries(dataToken).map(([key, value]) => ({
      key,
      value: String(value),
    }));
    return claims;
  } catch (e) {
    console.error(e);
    logout();
    return [];
  }
}

export function getToken() {
  return localStorage.getItem(tokenKey);
}

export function getRefreshToken() {
  return localStorage.getItem(refreshTokenKey);
}

import type Claim from "./Claim";

interface AuthResponse {
  token: string;
  expires_in: number;
}

const tokenKey = "token";
const expiresInKey = "expires_in";

export function saveToken(auth: AuthResponse) {
  localStorage.setItem(tokenKey, auth.token);
  localStorage.setItem(expiresInKey, auth.expires_in.toString());
}

export function logout() {
  localStorage.removeItem(tokenKey);
  localStorage.removeItem(expiresInKey);
}

export function getClaims() {
  const token = localStorage.getItem(tokenKey);
  const expiresIn = localStorage.getItem(expiresInKey);
  if (!token || !expiresIn) {
    return [];
  }
  const expirationDate = new Date(
    new Date().getTime() + parseInt(expiresIn) * 1000
  );

  if (isNaN(expirationDate.getTime()) || expirationDate < new Date()) {
    return [];
  }

  try {
    const dataToken = JSON.parse(atob(token.split(".")[1]));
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

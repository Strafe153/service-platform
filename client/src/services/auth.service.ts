import Keycloak from "keycloak-js";
import { baseUrl, keycloakClientId, keycloakMinTokenValidity, keycloakRealm, keycloakUrl } from "../configuration/configs";

const userResource = "user";

const keycloak = new Keycloak({
  url: keycloakUrl,
  realm: keycloakRealm,
  clientId: keycloakClientId,
});

export async function initKeycloak(): Promise<void> {
  await keycloak.init({
    onLoad: "check-sso",
    silentCheckSsoRedirectUri: `${location.origin}/silent-check-sso.html`,
    silentCheckSsoFallback: false,
  });
}

export function login(): Promise<void> {
  return keycloak.login({
    redirectUri: baseUrl,
  });
}

export function logOut(): Promise<void> {
  return keycloak.logout();
}

export async function getToken(): Promise<string | undefined> {
  await keycloak.updateToken(keycloakMinTokenValidity);
  return keycloak.token;
}

export function isAuthenticated(): boolean {
  return keycloak.authenticated;
}

export function isAdmin(): boolean {
  return keycloak.hasResourceRole("admin", userResource);
}

export function getSubId(): string | undefined {
  return keycloak.subject;
}

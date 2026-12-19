export const keycloakUrl = import.meta.env.VITE_KEYCLOAK_URL;
export const keycloakRealm = import.meta.env.VITE_KEYCLOAK_REALM;
export const keycloakClientId = import.meta.env.VITE_KEYCLOAK_CLIENT_ID;
export const keycloakMinTokenValidity = +import.meta.env.VITE_KEYCLOAK_MIN_TOKEN_VALIDITY;

export const baseUrl = import.meta.env.VITE_BASE_URL;
export const usersUrl = import.meta.env.VITE_USERS_URL;
export const presignedUrlTime = +import.meta.env.VITE_PRESIGNED_URL_TIME_SECONDS * 1000;

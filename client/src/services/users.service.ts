import { usersUrl } from "../configuration/configs";
import type { Guid, Page } from "../types/common.types";
import type { GetUsersDto, FetchPicturePresignedUrlDto, UserReadDto, UserRegisterDto, UserUpdateDto, UploadPicturePresignedUrlDto, UserUpdateProfilePictureKeyDto, UserUpdateCurrentProfilePictureKeyDto } from "../types/user.types";
import { fetchJson, populateQueryParameters } from "../utils/api.utils";

const meUrl = `${usersUrl}/me`;

export function registerUser(dto: UserRegisterDto): Promise<void> {
  return fetchJson(usersUrl, {
    method: "POST",
    body: JSON.stringify(dto),
  }, false);
}

export function getUsers(dto: GetUsersDto): Promise<Page<UserReadDto>> {
  const parametrizedUrl = populateQueryParameters(usersUrl, dto);
  return fetchJson(parametrizedUrl);
}

export function getUser(id: Guid): Promise<UserReadDto> {
  return fetchJson(`${usersUrl}/${id}`);
}

export function updateUser(id: Guid, dto: UserUpdateDto): Promise<void> {
  return fetchJson(`${usersUrl}/${id}`, {
    method: "PUT",
    body: JSON.stringify(dto),
  });
}

export function deleteUser(id: Guid): Promise<void> {
  return fetchJson(`${usersUrl}/${id}`, {
    method: "DELETE",
  });
}

export function updateUserProfilePictureKey(dto: UserUpdateProfilePictureKeyDto): Promise<void> {
  return fetchJson(`${usersUrl}/profile-picture-key`, {
    method: "PUT",
    body: JSON.stringify(dto),
  });
}

export function getCurrentUser(): Promise<UserReadDto> {
  return fetchJson(meUrl);
}

export function updateCurrentUser(dto: UserUpdateDto): Promise<void> {
  return fetchJson(meUrl, {
    method: "PUT",
    body: JSON.stringify(dto),
  });
}

export function deleteCurrentUser(): Promise<void> {
  return fetchJson(meUrl, {
    method: "DELETE",
  });
}

export function updateCurrentUserProfilePictureKey(dto: UserUpdateCurrentProfilePictureKeyDto): Promise<void> {
  return fetchJson(`${meUrl}/profile-picture-key`, {
    method: "PUT",
    body: JSON.stringify(dto),
  });
}

export function getFetchPresignedUrl(key: string): Promise<FetchPicturePresignedUrlDto> {
  return fetchJson(`${usersUrl}/fetch-picture-url/${key}`);
}

export function getUploadPresignedUrl(type: string): Promise<UploadPicturePresignedUrlDto> {
  const encodedType = encodeURIComponent(type);
  return fetchJson(`${usersUrl}/upload-picture-url?type=${encodedType}`);
}

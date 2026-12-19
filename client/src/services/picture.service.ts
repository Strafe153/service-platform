export function getPicture(url: string): Promise<Response> {
  return fetch(url);
}

export function uploadPicture(url: string, file: File): Promise<Response> {
  return fetch(url, {
    method: "PUT",
    body: file,
    headers: {
      "Content-Type": file.type,
    },
  });
}

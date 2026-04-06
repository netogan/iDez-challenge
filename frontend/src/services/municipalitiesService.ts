import type { PaginatedResponse } from "../types/municipality";

const API_URL = import.meta.env.VITE_API_URL;

export async function fetchMunicipalities(
  uf: string,
  page: number = 1,
  pageSize: number = 10
): Promise<PaginatedResponse> {
  const response = await fetch(
    `${API_URL}/api/municipalities/${uf}?page=${page}&pageSize=${pageSize}`
  );

  if (!response.ok) {
    const body = await response.json().catch(() => null);
    const message =
      body?.errors?.[0]?.message || body?.detail || "Erro ao buscar municípios.";
    throw new Error(message);
  }

  return response.json();
}

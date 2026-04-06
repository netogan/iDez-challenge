export interface Municipality {
  name: string;
  ibge_code: string;
}

export interface PaginatedResponse {
  data: Municipality[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

import { useState } from "react";
import { UfInput } from "../components/UfInput";
import { MunicipalityList } from "../components/MunicipalityList";
import { Loading } from "../components/Loading";
import { ErrorMessage } from "../components/ErrorMessage";
import { Pagination } from "../components/Pagination";
import { fetchMunicipalities } from "../services/municipalitiesService";
import type { Municipality } from "../types/municipality";

const PAGE_SIZE = 10;

export function HomePage() {
  const [municipalities, setMunicipalities] = useState<Municipality[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState("");
  const [currentUf, setCurrentUf] = useState("");
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(0);
  const [totalCount, setTotalCount] = useState(0);
  const [hasSearched, setHasSearched] = useState(false);

  async function handleSearch(uf: string, pageNum: number = 1) {
    setIsLoading(true);
    setError("");
    setCurrentUf(uf);

    try {
      const result = await fetchMunicipalities(uf, pageNum, PAGE_SIZE);
      setMunicipalities(result.data);
      setPage(result.page);
      setTotalPages(result.totalPages);
      setTotalCount(result.totalCount);
      setHasSearched(true);
    } catch (err) {
      setMunicipalities([]);
      setHasSearched(false);
      setError(err instanceof Error ? err.message : "Erro inesperado.");
    } finally {
      setIsLoading(false);
    }
  }

  function handlePageChange(newPage: number) {
    handleSearch(currentUf, newPage);
  }

  return (
    <div className="home-page">
      <h1>Consulta de Municípios</h1>
      <p className="subtitle">Informe a UF para listar os municípios</p>

      <UfInput onSearch={(uf) => handleSearch(uf)} isLoading={isLoading} />

      {isLoading && <Loading />}

      {error && <ErrorMessage message={error} />}

      {!isLoading && !error && hasSearched && (
        <>
          <MunicipalityList municipalities={municipalities} />
          <Pagination
            page={page}
            totalPages={totalPages}
            totalCount={totalCount}
            onPageChange={handlePageChange}
          />
        </>
      )}
    </div>
  );
}

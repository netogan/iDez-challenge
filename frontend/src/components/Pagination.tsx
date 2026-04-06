interface Props {
  page: number;
  totalPages: number;
  totalCount: number;
  onPageChange: (page: number) => void;
}

export function Pagination({ page, totalPages, totalCount, onPageChange }: Props) {
  if (totalPages <= 1) return null;

  return (
    <div className="pagination">
      <button disabled={page <= 1} onClick={() => onPageChange(page - 1)}>
        ← Anterior
      </button>
      <span>
        Página {page} de {totalPages} ({totalCount} municípios)
      </span>
      <button disabled={page >= totalPages} onClick={() => onPageChange(page + 1)}>
        Próxima →
      </button>
    </div>
  );
}

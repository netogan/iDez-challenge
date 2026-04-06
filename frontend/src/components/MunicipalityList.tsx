import type { Municipality } from "../types/municipality";

interface Props {
  municipalities: Municipality[];
}

export function MunicipalityList({ municipalities }: Props) {
  if (municipalities.length === 0) {
    return <p className="empty-message">Nenhum município encontrado.</p>;
  }

  return (
    <table className="municipality-table">
      <thead>
        <tr>
          <th>Nome</th>
          <th>Código IBGE</th>
        </tr>
      </thead>
      <tbody>
        {municipalities.map((m) => (
          <tr key={m.ibge_code}>
            <td>{m.name}</td>
            <td>{m.ibge_code}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}

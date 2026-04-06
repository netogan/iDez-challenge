import { useState } from "react";

interface Props {
  onSearch: (uf: string) => void;
  isLoading: boolean;
}

export function UfInput({ onSearch, isLoading }: Props) {
  const [uf, setUf] = useState("");
  const [error, setError] = useState("");

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();

    const value = uf.trim().toUpperCase();

    if (value.length !== 2 || !/^[A-Z]{2}$/.test(value)) {
      setError("UF deve conter exatamente 2 letras.");
      return;
    }

    setError("");
    onSearch(value);
  }

  return (
    <form className="uf-input" onSubmit={handleSubmit}>
      <div className="uf-input__field">
        <input
          type="text"
          value={uf}
          onChange={(e) => setUf(e.target.value.toUpperCase())}
          placeholder="Ex: SP"
          maxLength={2}
          disabled={isLoading}
        />
        <button type="submit" disabled={isLoading}>
          {isLoading ? "Buscando..." : "Buscar"}
        </button>
      </div>
      {error && <span className="uf-input__error">{error}</span>}
    </form>
  );
}

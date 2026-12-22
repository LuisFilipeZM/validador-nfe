"use client";

import { useEffect, useState } from "react";
import AreaUpload from "./AreaUpload";
import Resultado from "./Resultado";
import { API_URL, baixarExemplo, listarExemplos, validarNfe } from "@/lib/api";
import type { ResultadoValidacao } from "@/lib/tipos";

function mensagemErro(e: unknown) {
  if (e instanceof TypeError) return `Não foi possível conectar na API (${API_URL}). Verifique se ela está rodando.`;
  if (e instanceof Error) return e.message;
  return "Erro inesperado";
}

export default function Validador() {
  const [resultado, setResultado] = useState<ResultadoValidacao | null>(null);
  const [carregando, setCarregando] = useState(false);
  const [erro, setErro] = useState<string | null>(null);
  const [exemplos, setExemplos] = useState<string[]>([]);

  useEffect(() => {
    listarExemplos()
      .then(setExemplos)
      .catch((e) => setErro(mensagemErro(e)));
  }, []);

  async function enviar(arquivo: File) {
    setCarregando(true);
    setErro(null);
    try {
      setResultado(await validarNfe(arquivo));
    } catch (e) {
      setResultado(null);
      setErro(mensagemErro(e));
    } finally {
      setCarregando(false);
    }
  }

  async function usarExemplo(nome: string) {
    try {
      await enviar(await baixarExemplo(nome));
    } catch (e) {
      setErro(mensagemErro(e));
    }
  }

  return (
    <div className="space-y-6">
      <section className="space-y-3">
        <AreaUpload onArquivo={enviar} desabilitado={carregando} />

        {exemplos.length > 0 && (
          <div className="flex flex-wrap items-center gap-2 text-sm">
            <span className="text-slate-500">Testar com um exemplo:</span>
            {exemplos.map((nome) => (
              <button
                key={nome}
                type="button"
                disabled={carregando}
                onClick={() => usarExemplo(nome)}
                className="rounded border border-slate-300 bg-white px-2 py-1 font-mono text-xs text-slate-700 hover:bg-slate-100 disabled:opacity-50"
              >
                {nome}
              </button>
            ))}
          </div>
        )}
      </section>

      {carregando && <p className="text-sm text-slate-500">Validando...</p>}

      {erro && <div className="rounded border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">{erro}</div>}

      {resultado && !carregando && <Resultado resultado={resultado} />}
    </div>
  );
}

import type { ResultadoValidacao } from "./tipos";

export const API_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5080";

export async function validarNfe(arquivo: File): Promise<ResultadoValidacao> {
  const form = new FormData();
  form.append("arquivo", arquivo);

  const resp = await fetch(`${API_URL}/api/nfe/validar`, {
    method: "POST",
    body: form,
  });

  if (!resp.ok) {
    const corpo = await resp.json().catch(() => null);
    throw new Error(corpo?.erro ?? `Erro ${resp.status} ao validar o arquivo`);
  }

  return resp.json();
}

export async function listarExemplos(): Promise<string[]> {
  const resp = await fetch(`${API_URL}/api/exemplos`);
  if (!resp.ok) throw new Error("Falha ao carregar exemplos");
  return resp.json();
}

export async function baixarExemplo(nome: string): Promise<File> {
  const resp = await fetch(`${API_URL}/api/exemplos/${encodeURIComponent(nome)}`);
  if (!resp.ok) throw new Error(`Exemplo ${nome} não encontrado`);
  const blob = await resp.blob();
  return new File([blob], nome, { type: "application/xml" });
}

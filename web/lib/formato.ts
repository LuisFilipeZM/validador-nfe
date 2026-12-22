const moeda = new Intl.NumberFormat("pt-BR", { style: "currency", currency: "BRL" });
const numero = new Intl.NumberFormat("pt-BR", { maximumFractionDigits: 4 });

export function brl(v: number | null | undefined) {
  if (v === null || v === undefined) return "-";
  return moeda.format(v);
}

export function num(v: number | null | undefined) {
  if (v === null || v === undefined) return "-";
  return numero.format(v);
}

export function pct(v: number | null | undefined) {
  if (v === null || v === undefined) return "-";
  return `${numero.format(v)}%`;
}

export function documento(doc: string) {
  if (doc.length === 14) return doc.replace(/^(\d{2})(\d{3})(\d{3})(\d{4})(\d{2})$/, "$1.$2.$3/$4-$5");
  if (doc.length === 11) return doc.replace(/^(\d{3})(\d{3})(\d{3})(\d{2})$/, "$1.$2.$3-$4");
  return doc;
}

export function chave(c: string) {
  return c.replace(/(\d{4})(?=\d)/g, "$1 ");
}

export function dataHora(s: string | null | undefined) {
  if (!s) return "-";
  return new Date(s).toLocaleString("pt-BR");
}

export const regimes: Record<number, string> = {
  1: "Simples Nacional",
  2: "Simples Nacional - excesso de sublimite",
  3: "Regime normal",
  4: "MEI",
};

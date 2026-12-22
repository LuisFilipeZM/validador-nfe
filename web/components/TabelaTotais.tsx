import { brl } from "@/lib/formato";
import type { Divergencia, Totais } from "@/lib/tipos";

type Props = {
  declarado: Totais;
  calculado: Totais;
  divergencias: Divergencia[];
};

const linhas: { chave: keyof Totais; tag: string; nome: string }[] = [
  { chave: "baseIcms", tag: "vBC", nome: "Base de cálculo do ICMS" },
  { chave: "icms", tag: "vICMS", nome: "ICMS" },
  { chave: "baseIcmsSt", tag: "vBCST", nome: "Base de cálculo do ICMS ST" },
  { chave: "icmsSt", tag: "vST", nome: "ICMS ST" },
  { chave: "produtos", tag: "vProd", nome: "Produtos" },
  { chave: "frete", tag: "vFrete", nome: "Frete" },
  { chave: "seguro", tag: "vSeg", nome: "Seguro" },
  { chave: "desconto", tag: "vDesc", nome: "Desconto" },
  { chave: "outrasDespesas", tag: "vOutro", nome: "Outras despesas" },
  { chave: "ipi", tag: "vIPI", nome: "IPI" },
  { chave: "valorNota", tag: "vNF", nome: "Valor total da nota" },
];

export default function TabelaTotais({ declarado, calculado, divergencias }: Props) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full text-sm">
        <thead className="border-b border-slate-200 text-left text-xs uppercase text-slate-500">
          <tr>
            <th className="px-3 py-2">Campo</th>
            <th className="px-3 py-2">Tag</th>
            <th className="px-3 py-2 text-right">Declarado na nota</th>
            <th className="px-3 py-2 text-right">Calculado</th>
            <th className="px-3 py-2 text-center">Status</th>
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {linhas.map((l) => {
            const diverge = divergencias.some((d) => d.item === null && d.campo === l.tag);
            return (
              <tr key={l.tag} className={l.tag === "vNF" ? "font-semibold" : ""}>
                <td className="px-3 py-2">{l.nome}</td>
                <td className="px-3 py-2 font-mono text-xs text-slate-500">{l.tag}</td>
                <td className="px-3 py-2 text-right tabular-nums">{brl(declarado[l.chave])}</td>
                <td className={`px-3 py-2 text-right tabular-nums ${diverge ? "text-red-700" : ""}`}>
                  {brl(calculado[l.chave])}
                </td>
                <td className="px-3 py-2 text-center">
                  {diverge ? (
                    <span className="rounded bg-red-100 px-2 py-0.5 text-xs text-red-800">diverge</span>
                  ) : (
                    <span className="rounded bg-emerald-100 px-2 py-0.5 text-xs text-emerald-800">ok</span>
                  )}
                </td>
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}

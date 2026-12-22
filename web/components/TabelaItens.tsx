import { brl, num, pct } from "@/lib/formato";
import type { Divergencia, Item } from "@/lib/tipos";

type Props = {
  itens: Item[];
  divergencias: Divergencia[];
};

function Valor({ valor, div, extra }: { valor: number | null; div?: Divergencia; extra?: string }) {
  if (div) {
    return (
      <td className="bg-red-50 px-3 py-2 text-right tabular-nums text-red-700" title={div.descricao}>
        <div>{brl(valor)}</div>
        <div className="text-xs">calc. {brl(div.calculado)}</div>
      </td>
    );
  }

  return (
    <td className="px-3 py-2 text-right tabular-nums">
      <div>{brl(valor)}</div>
      {extra && <div className="text-xs text-slate-500">{extra}</div>}
    </td>
  );
}

export default function TabelaItens({ itens, divergencias }: Props) {
  const buscar = (item: number, campo: string) => divergencias.find((d) => d.item === item && d.campo === campo);

  return (
    <div className="overflow-x-auto">
      <table className="w-full min-w-[1000px] text-sm">
        <thead className="border-b border-slate-200 text-left text-xs uppercase text-slate-500">
          <tr>
            <th className="px-3 py-2">#</th>
            <th className="px-3 py-2">Produto</th>
            <th className="px-3 py-2">CFOP</th>
            <th className="px-3 py-2">CST</th>
            <th className="px-3 py-2 text-right">Qtd x Unit.</th>
            <th className="px-3 py-2 text-right">Valor</th>
            <th className="px-3 py-2 text-right">BC ICMS</th>
            <th className="px-3 py-2 text-right">ICMS</th>
            <th className="px-3 py-2 text-right">BC ST</th>
            <th className="px-3 py-2 text-right">ICMS ST</th>
            <th className="px-3 py-2 text-right">IPI</th>
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {itens.map((it) => {
            const icms = it.icms;
            const ipi = it.ipi;
            const simples = icms.grupo.startsWith("ICMSSN");

            return (
              <tr key={it.numero} className="align-top">
                <td className="px-3 py-2 text-slate-500">{it.numero}</td>
                <td className="px-3 py-2">
                  <div className="font-medium">{it.descricao}</div>
                  <div className="text-xs text-slate-500">
                    {it.codigo} · NCM {it.ncm}
                    {it.desconto > 0 && ` · desc. ${brl(it.desconto)}`}
                    {it.frete > 0 && ` · frete ${brl(it.frete)}`}
                  </div>
                </td>
                <td className="px-3 py-2">{it.cfop}</td>
                <td className="px-3 py-2">
                  <span className="font-mono">{icms.cst}</span>
                  {icms.reducaoBase !== null && (
                    <div className="text-xs text-slate-500">red. {pct(icms.reducaoBase)}</div>
                  )}
                </td>
                <td className="px-3 py-2 text-right tabular-nums">
                  {num(it.quantidade)} {it.unidade} x {brl(it.valorUnitario)}
                </td>
                <Valor valor={it.valorProduto} div={buscar(it.numero, "vProd")} />
                <Valor valor={icms.baseCalculo} div={buscar(it.numero, "ICMS.vBC")} />
                {simples ? (
                  <Valor
                    valor={icms.valorCreditoSn}
                    div={buscar(it.numero, "ICMS.vCredICMSSN")}
                    extra={icms.aliquotaCreditoSn !== null ? `crédito SN ${pct(icms.aliquotaCreditoSn)}` : undefined}
                  />
                ) : (
                  <Valor
                    valor={icms.valor}
                    div={buscar(it.numero, "ICMS.vICMS")}
                    extra={icms.aliquota !== null ? pct(icms.aliquota) : undefined}
                  />
                )}
                <Valor
                  valor={icms.baseCalculoSt}
                  div={buscar(it.numero, "ICMS.vBCST")}
                  extra={icms.mva !== null ? `MVA ${pct(icms.mva)}` : undefined}
                />
                <Valor
                  valor={icms.valorSt}
                  div={buscar(it.numero, "ICMS.vICMSST")}
                  extra={icms.aliquotaSt !== null ? pct(icms.aliquotaSt) : undefined}
                />
                {ipi && !ipi.tributado ? (
                  <td className="px-3 py-2 text-right text-xs text-slate-500">não trib. ({ipi.cst})</td>
                ) : (
                  <Valor
                    valor={ipi?.valor ?? null}
                    div={buscar(it.numero, "IPI.vIPI") ?? buscar(it.numero, "IPI.vBC")}
                    extra={
                      ipi?.aliquota != null
                        ? pct(ipi.aliquota)
                        : ipi?.valorUnidade != null
                          ? `${brl(ipi.valorUnidade)}/un`
                          : undefined
                    }
                  />
                )}
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}

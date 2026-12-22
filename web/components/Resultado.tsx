import type { ReactNode } from "react";
import TabelaItens from "./TabelaItens";
import TabelaTotais from "./TabelaTotais";
import { brl, chave, dataHora, documento, regimes } from "@/lib/formato";
import type { Divergencia, Participante, ResultadoValidacao } from "@/lib/tipos";

function Selo({ ok, texto }: { ok: boolean; texto: string }) {
  return (
    <span
      className={`rounded-full px-3 py-1 text-sm font-medium ${
        ok ? "bg-emerald-100 text-emerald-800" : "bg-red-100 text-red-800"
      }`}
    >
      {texto}
    </span>
  );
}

function Campo({ rotulo, valor }: { rotulo: string; valor: ReactNode }) {
  return (
    <div>
      <dt className="text-xs uppercase tracking-wide text-slate-500">{rotulo}</dt>
      <dd className="mt-0.5 text-sm">{valor}</dd>
    </div>
  );
}

function Card({ titulo, children }: { titulo: string; children: ReactNode }) {
  return (
    <section className="rounded-lg border border-slate-200 bg-white p-5">
      <h2 className="mb-4 font-semibold">{titulo}</h2>
      {children}
    </section>
  );
}

function DadosParticipante({ p, emitente }: { p: Participante; emitente?: boolean }) {
  return (
    <dl className="grid grid-cols-2 gap-3">
      <div className="col-span-2">
        <Campo rotulo="Razão social" valor={p.nome || "-"} />
      </div>
      <Campo rotulo={p.documento.length === 11 ? "CPF" : "CNPJ"} valor={documento(p.documento)} />
      <Campo rotulo="IE" valor={p.ie ?? "-"} />
      <Campo rotulo="Município" valor={p.municipio ? `${p.municipio}/${p.uf}` : "-"} />
      {emitente && <Campo rotulo="Regime" valor={p.crt ? regimes[p.crt] : "-"} />}
    </dl>
  );
}

function ListaDivergencias({ divergencias }: { divergencias: Divergencia[] }) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full text-sm">
        <thead className="text-left text-xs uppercase text-slate-500">
          <tr>
            <th className="py-2 pr-3">Item</th>
            <th className="py-2 pr-3">Campo</th>
            <th className="py-2 pr-3">Descrição</th>
            <th className="py-2 pr-3 text-right">Declarado</th>
            <th className="py-2 pr-3 text-right">Calculado</th>
            <th className="py-2 text-right">Diferença</th>
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {divergencias.map((d, i) => (
            <tr key={i}>
              <td className="py-2 pr-3">{d.item ?? "Total"}</td>
              <td className="py-2 pr-3 font-mono text-xs">{d.campo}</td>
              <td className="py-2 pr-3">{d.descricao}</td>
              <td className="py-2 pr-3 text-right tabular-nums">{brl(d.declarado)}</td>
              <td className="py-2 pr-3 text-right tabular-nums">{brl(d.calculado)}</td>
              <td className="py-2 text-right tabular-nums text-red-700">{brl(d.diferenca)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default function Resultado({ resultado }: { resultado: ResultadoValidacao }) {
  const { nota, conferencia } = resultado;
  const qtdDivergencias = conferencia?.divergencias.length ?? 0;

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center gap-3">
        <span className="font-mono text-sm text-slate-600">{resultado.arquivo}</span>
        <Selo
          ok={resultado.xsdValido}
          texto={resultado.xsdValido ? "Schema válido" : `Schema inválido (${resultado.errosXsd.length})`}
        />
        {conferencia && (
          <Selo
            ok={conferencia.ok}
            texto={conferencia.ok ? "Impostos conferem" : `${qtdDivergencias} divergência(s) nos valores`}
          />
        )}
      </div>

      {!resultado.xsdValido && (
        <Card titulo="Erros de validação do XSD">
          <ul className="space-y-2 text-sm">
            {resultado.errosXsd.map((e, i) => (
              <li key={i} className="rounded bg-red-50 px-3 py-2 text-red-800">
                <span className="mr-2 font-mono text-xs text-red-500">
                  linha {e.linha}, col {e.coluna}
                </span>
                {e.mensagem}
              </li>
            ))}
          </ul>
        </Card>
      )}

      {resultado.avisos.length > 0 && (
        <div className="rounded border border-amber-200 bg-amber-50 px-4 py-3 text-sm text-amber-800">
          <ul className="list-inside list-disc space-y-1">
            {resultado.avisos.map((a, i) => (
              <li key={i}>{a}</li>
            ))}
          </ul>
        </div>
      )}

      {nota && conferencia && (
        <>
          <Card titulo="Identificação">
            <dl className="grid grid-cols-2 gap-4 md:grid-cols-4">
              <div className="col-span-2 md:col-span-4">
                <Campo rotulo="Chave de acesso" valor={<span className="font-mono">{chave(nota.chave)}</span>} />
              </div>
              <Campo rotulo="Número / Série" valor={`${nota.ide.numero} / ${nota.ide.serie}`} />
              <Campo rotulo="Modelo" valor={nota.ide.modelo === "65" ? "65 (NFC-e)" : "55 (NF-e)"} />
              <Campo rotulo="Emissão" valor={dataHora(nota.ide.dataEmissao)} />
              <Campo rotulo="Tipo" valor={nota.ide.tipoOperacao === 1 ? "Saída" : "Entrada"} />
              <div className="col-span-2">
                <Campo rotulo="Natureza da operação" valor={nota.ide.naturezaOperacao} />
              </div>
              <Campo rotulo="Ambiente" valor={nota.ide.ambiente === 1 ? "Produção" : "Homologação"} />
              <Campo rotulo="Consumidor final" valor={nota.ide.consumidorFinal ? "Sim" : "Não"} />
              {nota.protocolo && (
                <>
                  <Campo rotulo="Protocolo" valor={nota.protocolo.numero} />
                  <div className="col-span-3">
                    <Campo rotulo="Situação" valor={`${nota.protocolo.status} - ${nota.protocolo.motivo}`} />
                  </div>
                </>
              )}
            </dl>
          </Card>

          <div className="grid gap-6 md:grid-cols-2">
            <Card titulo="Emitente">
              <DadosParticipante p={nota.emitente} emitente />
            </Card>
            <Card titulo="Destinatário">
              {nota.destinatario ? <DadosParticipante p={nota.destinatario} /> : <p className="text-sm">-</p>}
            </Card>
          </div>

          <Card titulo={`Itens (${nota.itens.length})`}>
            <TabelaItens itens={nota.itens} divergencias={conferencia.divergencias} />
          </Card>

          <Card titulo="Totais">
            <TabelaTotais declarado={nota.totais} calculado={conferencia.totais} divergencias={conferencia.divergencias} />
          </Card>

          {qtdDivergencias > 0 && (
            <Card titulo="Divergências encontradas">
              <ListaDivergencias divergencias={conferencia.divergencias} />
            </Card>
          )}
        </>
      )}
    </div>
  );
}

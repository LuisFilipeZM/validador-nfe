import Validador from "@/components/Validador";

export default function Home() {
  return (
    <main className="mx-auto w-full max-w-7xl px-4 py-10">
      <header className="mb-8">
        <h1 className="text-2xl font-semibold">Validador de NF-e</h1>
        <p className="mt-1 text-sm text-slate-600">
          Envie o XML de uma NF-e modelo 55 (leiaute 4.00). O arquivo é validado contra o XSD, os dados são extraídos e
          os valores de ICMS, ICMS ST e IPI são recalculados e comparados com o que está na nota.
        </p>
      </header>
      <Validador />
    </main>
  );
}

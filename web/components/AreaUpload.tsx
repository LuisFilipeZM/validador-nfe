"use client";

import { useState } from "react";

type Props = {
  onArquivo: (arquivo: File) => void;
  desabilitado?: boolean;
};

export default function AreaUpload({ onArquivo, desabilitado }: Props) {
  const [arrastando, setArrastando] = useState(false);

  function selecionar(arquivos: FileList | null) {
    const arquivo = arquivos?.[0];
    if (arquivo && !desabilitado) onArquivo(arquivo);
  }

  return (
    <label
      htmlFor="arquivo-xml"
      onDragOver={(e) => {
        e.preventDefault();
        setArrastando(true);
      }}
      onDragLeave={() => setArrastando(false)}
      onDrop={(e) => {
        e.preventDefault();
        setArrastando(false);
        selecionar(e.dataTransfer.files);
      }}
      className={`block cursor-pointer rounded-lg border-2 border-dashed px-6 py-10 text-center transition-colors ${
        arrastando ? "border-blue-500 bg-blue-50" : "border-slate-300 bg-white hover:border-slate-400"
      } ${desabilitado ? "pointer-events-none opacity-60" : ""}`}
    >
      <span className="block font-medium text-slate-700">Arraste o XML da nota aqui</span>
      <span className="mt-1 block text-sm text-slate-500">ou clique para escolher o arquivo (.xml, até 2 MB)</span>
      <input
        id="arquivo-xml"
        type="file"
        accept=".xml,text/xml,application/xml"
        className="hidden"
        onChange={(e) => {
          selecionar(e.target.files);
          e.target.value = "";
        }}
      />
    </label>
  );
}

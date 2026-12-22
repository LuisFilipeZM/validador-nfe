export type ErroXsd = {
  linha: number;
  coluna: number;
  mensagem: string;
};

export type Participante = {
  documento: string;
  nome: string;
  nomeFantasia: string | null;
  ie: string | null;
  municipio: string | null;
  uf: string | null;
  crt: number | null;
};

export type Identificacao = {
  codigoUf: string;
  codigoNumerico: string;
  naturezaOperacao: string;
  modelo: string;
  serie: string;
  numero: string;
  dataEmissao: string;
  tipoOperacao: number;
  tipoEmissao: string;
  digitoVerificador: string;
  ambiente: number;
  finalidade: number;
  consumidorFinal: boolean;
};

export type Icms = {
  grupo: string;
  origem: string;
  cst: string;
  baseCalculo: number | null;
  aliquota: number | null;
  valor: number | null;
  reducaoBase: number | null;
  mva: number | null;
  reducaoBaseSt: number | null;
  baseCalculoSt: number | null;
  aliquotaSt: number | null;
  valorSt: number | null;
  aliquotaCreditoSn: number | null;
  valorCreditoSn: number | null;
  valorDesonerado: number | null;
};

export type Ipi = {
  cst: string;
  enquadramento: string | null;
  tributado: boolean;
  baseCalculo: number | null;
  aliquota: number | null;
  quantidadeUnidades: number | null;
  valorUnidade: number | null;
  valor: number | null;
};

export type Item = {
  numero: number;
  codigo: string;
  descricao: string;
  ncm: string;
  cfop: string;
  unidade: string;
  quantidade: number;
  valorUnitario: number;
  valorProduto: number;
  frete: number;
  seguro: number;
  desconto: number;
  outrasDespesas: number;
  compoeTotal: boolean;
  icms: Icms;
  ipi: Ipi | null;
};

export type Totais = {
  baseIcms: number;
  icms: number;
  icmsDesonerado: number;
  baseIcmsSt: number;
  icmsSt: number;
  produtos: number;
  frete: number;
  seguro: number;
  desconto: number;
  ii: number;
  ipi: number;
  ipiDevolvido: number;
  pis: number;
  cofins: number;
  outrasDespesas: number;
  valorNota: number;
};

export type Protocolo = {
  numero: string;
  status: string;
  motivo: string;
  dataRecebimento: string | null;
};

export type NotaFiscal = {
  chave: string;
  versao: string;
  ide: Identificacao;
  emitente: Participante;
  destinatario: Participante | null;
  itens: Item[];
  totais: Totais;
  protocolo: Protocolo | null;
};

export type ItemCalculado = {
  numero: number;
  valorProduto: number;
  baseIcms: number;
  icms: number;
  baseIcmsSt: number;
  icmsSt: number;
  baseIpi: number;
  ipi: number;
  creditoSimples: number;
};

export type Divergencia = {
  item: number | null;
  campo: string;
  descricao: string;
  declarado: number;
  calculado: number;
  diferenca: number;
};

export type Conferencia = {
  ok: boolean;
  itens: ItemCalculado[];
  totais: Totais;
  divergencias: Divergencia[];
};

export type ResultadoValidacao = {
  arquivo: string;
  xsdValido: boolean;
  errosXsd: ErroXsd[];
  nota: NotaFiscal | null;
  conferencia: Conferencia | null;
  avisos: string[];
};

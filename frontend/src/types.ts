/*  
Interfaces para o front saber como o banco de dados está organizado
Segue o padrão dos models
*/

export interface Pessoa 
{
    idP: number;
    nomeP: string;
    idadeP: number;
}

export interface Transacao 
{
    idT?: number; // Opcional porque na criação é o banco que gera
    descricaoT: string;
    valorT: number;
    tipoT: string;
    pessoaIdT: number;
}

export interface PessoaResumo 
{
    nomePR: string;
    totalReceitasPR: number;
    totalDespesasPR: number;
    saldoPR: number;
}

export interface RelatorioGeral 
{
    pessoasRe: PessoaResumo[]; 
    totalGeralReceitasRG: number;
    totalGeralDespesasRG: number;
    saldoGeralLiquidoRG: number;
}
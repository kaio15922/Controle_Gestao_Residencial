import type { Pessoa, Transacao, RelatorioGeral } from './types';

// URL base da API
const API_URL = 'http://localhost:5114/api';

export const api = {
  // Rotas de Pessoas
  buscarPessoas: async (): Promise<Pessoa[]> => {
    const resposta = await fetch(`${API_URL}/pessoas`);
    return resposta.json();
  },

  cadastrarPessoa: async (pessoa: Omit<Pessoa, 'idP'>) => {
    // Front não manda o ID
    const resposta = await fetch(`${API_URL}/pessoas`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(pessoa),
    });
    return resposta;
  },

  deletarPessoa: async (idPessoa: number) => {
    // Deleta pelo ID
    const resposta = await fetch(`${API_URL}/pessoas/${idPessoa}`, {
      method: 'DELETE',
    });
    return resposta;
  },

  // Rotas de Transações
  cadastrarTransacao: async (transacao: Omit<Transacao, 'idT'>) => {
    // Cria transação e pega possível erro
    const resposta = await fetch(`${API_URL}/transacoes`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(transacao),
    });
    return resposta; 
  },

  buscarTransacoes: async (): Promise<Transacao[]> => {
    // Busca todas as transações
    const resposta = await fetch(`${API_URL}/transacoes`);
    return resposta.json();
  },

  // Rota de Totais
  buscarTotais: async (): Promise<RelatorioGeral> => {
    const resposta = await fetch(`${API_URL}/totais`);
    return resposta.json();
  },
};
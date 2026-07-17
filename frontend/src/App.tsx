import { useEffect, useState } from 'react'
import { api } from './api'
import type { Pessoa, Transacao, RelatorioGeral } from './types'
import './index.css'

export default function App() 
{
  // Gerenciamento de estado das pessoas
  const [pessoas, setPessoas] = useState<Pessoa[]>([])
  const [nome, setNome] = useState('')
  const [idade, setIdade] = useState<number>(0)
  
  // Gerenciamento de estado das transações
  const [descricao, setDescricao] = useState('')
  const [valor, setValor] = useState<number>(0)
  const [tipo, setTipo] = useState('Despesa')
  const [pessoaIdSelecionada, setPessoaIdSelecionada] = useState<number>(0)
  const [transacoes, setTransacoes] = useState<Transacao[]>([])
  
  // Gerenciamento de estado do relatório
  const [relatorio, setRelatorio] = useState<RelatorioGeral | null>(null)

  // Busca as pessoas na API e atualiza a interface
  async function carregarPessoas() 
  {
    const dados = await api.buscarPessoas()
    setPessoas(dados)
  }

  // Busca as transações na API e atualiza a interface
  async function carregarTransacoes() 
  {
    const dados = await api.buscarTransacoes()
    setTransacoes(dados)
  }

  // Busca o relatório financeiro consolidado
  async function carregarRelatorio() 
  {
    const dados = await api.buscarTotais()
    setRelatorio(dados)
  }

  // Executa as buscas iniciais assim que o componente é montado na tela
  useEffect(() => {
    carregarPessoas()
    carregarTransacoes()
  }, [])

  // Valida e processa o cadastro de um novo morador
  async function lidarComCadastro() 
  {
    if (!nome || idade <= 0) return alert("Preencha os campos!")

    await api.cadastrarPessoa({ nomeP: nome, idadeP: idade })
    
    setNome('')
    setIdade(0)
    carregarPessoas()
  }

  // Solicita confirmação e remove um morador e seus vínculos do banco de dados
  async function deletar(id: number) 
  {
    if (confirm("Deseja mesmo deletar? Isso apagará as transações também!")) {
      await api.deletarPessoa(id)
      carregarPessoas()
      carregarTransacoes()
    }
  }

  // Valida e processa o lançamento de uma nova transação financeira
  async function lidarComTransacao() 
  {
    if (!descricao || valor <= 0 || pessoaIdSelecionada === 0) 
    {
      return alert("Preencha todos os campos e selecione uma pessoa!")
    }

    const resposta = await api.cadastrarTransacao({
      descricaoT: descricao,
      valorT: valor,
      tipoT: tipo,
      pessoaIdT: pessoaIdSelecionada
    })

    // Captura e exibe regras de negócio violadas no back-end
    if (!resposta.ok) 
    {
      const mensagemErro = await resposta.text()
      alert("ALERTA: " + mensagemErro)
      return
    }

    alert("Transação salva com sucesso!")
    setDescricao('')
    setValor(0)
    carregarTransacoes()
  }

  // Renderiza a interface gráfica do usuário
  return (
    <div className="container">
      <h1>Gestão Residencial</h1>

      {/* Formulário de cadastro de pessoas */}
      <section className="secao inputs-container">
        <h2>Cadastrar Pessoa</h2>
        <input 
          placeholder="Nome" 
          value={nome} 
          onChange={(e) => setNome(e.target.value)} 
        />
        <input 
          type="number" 
          placeholder="Idade" 
          value={idade} 
          onChange={(e) => setIdade(Number(e.target.value))} 
        />
        <button onClick={lidarComCadastro}>Salvar</button>
      </section>

      {/* Tabela de exibição de moradores */}
      <section className="secao">
        <h2>Pessoas Cadastradas</h2>
        <table className="tabela">
          <thead>
            <tr>
              <th>ID</th>
              <th>Nome</th>
              <th>Idade</th>
              <th>Ações</th>
            </tr>
          </thead>
          <tbody>
            {pessoas.map((p) => (
              <tr key={p.idP}>
                <td>{p.idP}</td>
                <td>{p.nomeP}</td>
                <td>{p.idadeP}</td>
                <td>
                  <button onClick={() => deletar(p.idP!)}>Excluir</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>

      {/* Formulário de lançamento de transações */}
      <section className="secao inputs-container">
        <h2>Lançar Transação</h2>
        <select 
          value={pessoaIdSelecionada} 
          onChange={(e) => setPessoaIdSelecionada(Number(e.target.value))}
        >
          <option value={0}>-- Selecione uma Pessoa --</option>
          {pessoas.map((p) => (
            <option key={p.idP} value={p.idP}>
              {p.nomeP} (ID: {p.idP})
            </option>
          ))}
        </select>

        <input 
          placeholder="Descrição" 
          value={descricao} 
          onChange={(e) => setDescricao(e.target.value)} 
        />
        <input 
          type="number" 
          placeholder="Valor" 
          value={valor} 
          onChange={(e) => setValor(Number(e.target.value))} 
        />
        <select value={tipo} onChange={(e) => setTipo(e.target.value)}>
          <option value="Despesa">Despesa</option>
          <option value="Receita">Receita</option>
        </select>
        <button onClick={lidarComTransacao}>Salvar Transação</button>
      </section>

      {/* Tabela de exibição do histórico de transações */}
      <section className="secao">
        <h2>Histórico de Transações</h2>
        <table className="tabela">
          <thead>
            <tr>
              <th>Descrição</th>
              <th>Valor</th>
              <th>Tipo</th>
              <th>Pessoa (ID)</th>
            </tr>
          </thead>
          <tbody>
            {transacoes.map((t, index) => (
              <tr key={t.idT || index}>
                <td>{t.descricaoT}</td>
                <td>R$ {t.valorT}</td>
                <td>{t.tipoT}</td>
                <td>{t.pessoaIdT}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>

      {/* Área de exibição do relatório financeiro */}
      <section className="secao secao-relatorio">
        <h2>Resumo Financeiro (Totais)</h2>
        <button className="btn-principal" onClick={carregarRelatorio}>
          Gerar / Atualizar Relatório
        </button>

        {relatorio && (
          <div style={{ marginTop: '20px' }}>
            
            <div className="cards-container">
              <div className="card">
                <h3>Total Receitas</h3>
                <p className="valor-verde" style={{ fontSize: '20px' }}>R$ {relatorio.totalGeralReceitasRG}</p>
              </div>
              <div className="card">
                <h3>Total Despesas</h3>
                <p className="valor-vermelho" style={{ fontSize: '20px' }}>R$ {relatorio.totalGeralDespesasRG}</p>
              </div>
              <div className="card">
                <h3>Saldo Líquido</h3>
                <p 
                  className={relatorio.saldoGeralLiquidoRG >= 0 ? 'valor-verde' : 'valor-vermelho'} 
                  style={{ fontSize: '20px', fontWeight: 'bold' }}
                >
                  R$ {relatorio.saldoGeralLiquidoRG}
                </p>
              </div>
            </div>

            <h3>Detalhamento por Morador</h3>
            <table className="tabela">
              <thead>
                <tr>
                  <th>Nome</th>
                  <th>Receitas (R$)</th>
                  <th>Despesas (R$)</th>
                  <th>Saldo (R$)</th>
                </tr>
              </thead>
              <tbody>
                {relatorio.pessoasRe?.map((p, index) => (
                  <tr key={index}>
                    <td>{p.nomePR}</td>
                    <td className="valor-verde">{p.totalReceitasPR}</td>
                    <td className="valor-vermelho">{p.totalDespesasPR}</td>
                    <td>
                      <strong className={p.saldoPR >= 0 ? 'valor-verde' : 'valor-vermelho'}>
                        {p.saldoPR}
                      </strong>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </div>
  )
}
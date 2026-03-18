import React, { useEffect, useState } from 'react';
import { Table, Spinner, Alert, Badge } from 'react-bootstrap';
import api from '../../api/api';
import { GeneralCategoryTotals, CategoryContext } from '../../types';
import { formatCurrency } from '../../utils/format';

/**
 * Página de consulta de totais por categoria.
 *
 * Exibe três cartões com o resumo geral (receitas, despesas e saldo)
 * e uma tabela com os valores discriminados por categoria.
 * A última linha da tabela consolida o total geral.
 *
 * A coluna "Finalidade" mostra o contexto da categoria:
 *  - Despesa  → vermelho
 *  - Receita  → verde
 *  - Ambas    → azul
 *
 * O saldo por categoria é colorido conforme o resultado:
 *  - positivo → verde
 *  - negativo → vermelho
 */
const CategoryTotals: React.FC = () => {
  const [totals, setTotals] = useState<GeneralCategoryTotals | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    fetchTotals();
  }, []);

  const fetchTotals = async () => {
    try {
      const response = await api.get<GeneralCategoryTotals>('category/totals');
      setTotals(response.data);
    } catch {
      setError('Não foi possível carregar os totais por categoria. Verifique se a API está em execução.');
    } finally {
      setLoading(false);
    }
  };

  /**
   * Retorna um badge colorido conforme a finalidade da categoria.
   * Usado para tornar visualmente clara a restrição de uso de cada categoria.
   */
  const getPurposeBadge = (purpose: CategoryContext) => {
    switch (purpose) {
      case CategoryContext.Income:
        return <Badge bg="success">Receita</Badge>;
      case CategoryContext.Expense:
        return <Badge bg="danger">Despesa</Badge>;
      case CategoryContext.Both:
        return <Badge bg="primary">Ambas</Badge>;
    }
  };

  if (loading) {
    return (
      <div className="loading-container">
        <Spinner animation="border" variant="primary" role="status">
          <span className="visually-hidden">Carregando…</span>
        </Spinner>
      </div>
    );
  }

  if (error) {
    return <Alert variant="danger">{error}</Alert>;
  }

  if (!totals) {
    return (
      <div className="empty-state">
        <span className="empty-state-icon">🏷️</span>
        <p>Nenhum dado disponível. Cadastre categorias e transações para ver o resumo.</p>
      </div>
    );
  }

  return (
    <div>
      <div className="page-header">
        <h2>Totais por Categoria</h2>
      </div>

      {/* Tabela de totais por categoria */}
      <h5 className="mb-3 text-muted fw-semibold">Detalhamento por Categoria</h5>
      <Table striped bordered hover responsive>
        <thead>
          <tr>
            <th>Categoria</th>
            <th>Finalidade</th>
            <th>Receitas</th>
            <th>Despesas</th>
            <th>Saldo</th>
          </tr>
        </thead>
        <tbody>
          {totals.categoryTotals.length === 0 ? (
            <tr>
              <td colSpan={5} className="text-center text-muted py-3">
                Nenhuma categoria cadastrada.
              </td>
            </tr>
          ) : (
            <>
              {totals.categoryTotals.map((c) => (
                <tr key={c.categoryId}>
                  <td>{c.description}</td>
                  <td>{getPurposeBadge(c.purpose)}</td>
                  <td className="text-success fw-semibold">{formatCurrency(c.totalIncome)}</td>
                  <td className="text-danger fw-semibold">{formatCurrency(c.totalExpense)}</td>
                  <td className={c.balance >= 0 ? 'balance-positive' : 'balance-negative'}>
                    {formatCurrency(c.balance)}
                  </td>
                </tr>
              ))}

              {/* Linha de consolidação geral */}
              <tr className="table-total-row">
                <td colSpan={2}>TOTAL GERAL</td>
                <td>{formatCurrency(totals.generalTotalIncome)}</td>
                <td>{formatCurrency(totals.generalTotalExpense)}</td>
                <td>{formatCurrency(totals.generalBalance)}</td>
              </tr>
            </>
          )}
        </tbody>
      </Table>
    </div>
  );
};

export default CategoryTotals;

import React, { useEffect, useState } from 'react';
import { Card, Table, Spinner, Row, Col, Alert } from 'react-bootstrap';
import api from '../api/api';
import { GeneralTotals } from '../types';
import { formatCurrency } from '../utils/format';

/**
 * Página principal – Dashboard de Finanças.
 *
 * Exibe três cartões de resumo geral (receitas, despesas e saldo líquido)
 * e uma tabela de totais discriminados por pessoa.
 * A linha final consolida todos os registros no "Total Geral".
 *
 * O saldo usa cores distintas para facilitar a leitura rápida:
 *   azul  → positivo (receitas ≥ despesas)
 *   laranja → negativo (despesas > receitas)
 */
const Dashboard: React.FC = () => {
  const [totals, setTotals] = useState<GeneralTotals | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    fetchTotals();
  }, []);

  const fetchTotals = async () => {
    try {
      const response = await api.get<GeneralTotals>('person/totals');
      setTotals(response.data);
    } catch {
      setError('Não foi possível carregar os dados. Verifique se a API está em execução.');
    } finally {
      setLoading(false);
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

  if (error) return <Alert variant="danger">{error}</Alert>;

  if (!totals) {
    return (
      <div className="empty-state">
        <span className="empty-state-icon">📊</span>
        <p>Nenhum dado disponível. Cadastre pessoas e transações para ver o resumo.</p>
      </div>
    );
  }

  return (
    <div>
      <div className="page-header">
        <h2>Dashboard de Finanças</h2>
      </div>

      {/* Cartões de resumo geral */}
      <Row className="mb-4 g-3">
        <Col md={4}>
          <Card className="text-white bg-success h-100">
            <Card.Header>💹 Total de Receitas</Card.Header>
            <Card.Body>
              <Card.Title>{formatCurrency(totals.generalTotalIncome)}</Card.Title>
            </Card.Body>
          </Card>
        </Col>
        <Col md={4}>
          <Card className="text-white bg-danger h-100">
            <Card.Header>💸 Total de Despesas</Card.Header>
            <Card.Body>
              <Card.Title>{formatCurrency(totals.generalTotalExpense)}</Card.Title>
            </Card.Body>
          </Card>
        </Col>
        <Col md={4}>
          {/*
           * Cor do saldo: azul se ≥ 0, laranja se negativo (variáveis definidas no CSS global).
           */}
          <Card className={`text-white h-100 ${totals.generalBalance >= 0 ? 'bg-primary' : 'bg-warning'}`}>
            <Card.Header>⚖️ Saldo Líquido</Card.Header>
            <Card.Body>
              <Card.Title>{formatCurrency(totals.generalBalance)}</Card.Title>
            </Card.Body>
          </Card>
        </Col>
      </Row>

      {/* Tabela de totais por pessoa */}
      <h5 className="mb-3 text-muted fw-semibold">Totais por Pessoa</h5>
      <Table striped bordered hover responsive>
        <thead>
          <tr>
            <th>Pessoa</th>
            <th>Receitas</th>
            <th>Despesas</th>
            <th>Saldo</th>
          </tr>
        </thead>
        <tbody>
          {totals.personTotals.length === 0 ? (
            <tr>
              <td colSpan={4} className="text-center text-muted py-3">
                Nenhuma pessoa cadastrada.
              </td>
            </tr>
          ) : (
            <>
              {totals.personTotals.map((p) => (
                <tr key={p.personId}>
                  <td>{p.name}</td>
                  <td className="text-success fw-semibold">{formatCurrency(p.totalIncome)}</td>
                  <td className="text-danger fw-semibold">{formatCurrency(p.totalExpense)}</td>
                  <td className={p.balance >= 0 ? 'balance-positive' : 'balance-negative'}>
                    {formatCurrency(p.balance)}
                  </td>
                </tr>
              ))}
              {/* Linha de totais gerais */}
              <tr className="table-total-row">
                <td>TOTAL GERAL</td>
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

export default Dashboard;

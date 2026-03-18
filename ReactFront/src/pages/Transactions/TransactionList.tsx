import React, { useEffect, useState } from 'react';
import { Table, Spinner, Alert, Badge } from 'react-bootstrap';
import { Link } from 'react-router-dom';
import api from '../../api/api';
import { Transaction, TransactionType } from '../../types';
import { formatCurrency } from '../../utils/format';

/**
 * Listagem de todas as transações registradas no sistema.
 *
 * Exibe: descrição, valor formatado em BRL, tipo (badge colorido),
 * categoria e pessoa vinculada.
 *
 * O tipo de transação é destacado visualmente:
 *  - Verde  → Receita
 *  - Vermelho → Despesa
 */
const TransactionList: React.FC = () => {
  const [transactions, setTransactions] = useState<Transaction[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    fetchTransactions();
  }, []);

  const fetchTransactions = async () => {
    try {
      const response = await api.get<Transaction[]>('transaction');
      setTransactions(response.data);
    } catch {
      setError('Não foi possível carregar as transações. Tente novamente.');
    } finally {
      setLoading(false);
    }
  };

  /** Retorna badge colorido conforme o tipo da transação. */
  const getTypeBadge = (type: TransactionType) =>
    type === TransactionType.Income ? (
      <Badge bg="success">Receita</Badge>
    ) : (
      <Badge bg="danger">Despesa</Badge>
    );

  if (loading) {
    return (
      <div className="loading-container">
        <Spinner animation="border" variant="primary" role="status">
          <span className="visually-hidden">Carregando…</span>
        </Spinner>
      </div>
    );
  }

  return (
    <div>
      <div className="page-header">
        <h2>Transações</h2>
        <Link to="/transactions/create" className="btn btn-primary">
          + Nova Transação
        </Link>
      </div>

      {error && (
        <Alert variant="danger" dismissible onClose={() => setError('')}>
          {error}
        </Alert>
      )}

      {transactions.length === 0 ? (
        <div className="empty-state">
          <span className="empty-state-icon">💳</span>
          <p>Nenhuma transação cadastrada. Clique em "Nova Transação" para começar.</p>
        </div>
      ) : (
        <Table striped bordered hover responsive>
          <thead>
            <tr>
              <th>#</th>
              <th>Descrição</th>
              <th>Valor</th>
              <th>Tipo</th>
              <th>Categoria</th>
              <th>Pessoa</th>
            </tr>
          </thead>
          <tbody>
            {transactions.map((t) => (
              <tr key={t.id}>
                <td>{t.id}</td>
                <td>{t.description}</td>
                <td className={t.type === TransactionType.Income ? 'text-success fw-semibold' : 'text-danger fw-semibold'}>
                  {formatCurrency(t.value)}
                </td>
                <td>{getTypeBadge(t.type)}</td>
                <td>{t.categoryDescription}</td>
                <td>{t.personName}</td>
              </tr>
            ))}
          </tbody>
        </Table>
      )}
    </div>
  );
};

export default TransactionList;

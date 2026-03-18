import React, { useEffect, useState } from 'react';
import { Table, Spinner, Alert, Badge } from 'react-bootstrap';
import { Link } from 'react-router-dom';
import api from '../../api/api';
import { Category, CategoryContext } from '../../types';

/**
 * Mapa de configuração visual para cada valor de finalidade de categoria.
 * Centraliza cor e label em um único local, evitando switch/case espalhado.
 */
const PURPOSE_CONFIG: Record<CategoryContext, { label: string; bg: string }> = {
  [CategoryContext.Expense]: { label: 'Despesa',  bg: 'danger'  },
  [CategoryContext.Income]:  { label: 'Receita',  bg: 'success' },
  [CategoryContext.Both]:    { label: 'Ambas',    bg: 'primary' },
};

/**
 * Listagem de categorias cadastradas.
 *
 * A finalidade de cada categoria é exibida como um badge colorido:
 *  - Vermelho → Despesa
 *  - Verde    → Receita
 *  - Azul     → Ambas (pode ser usada para qualquer tipo de transação)
 *
 * Essa distinção visual agiliza a verificação antes de criar transações.
 */
const CategoryList: React.FC = () => {
  const [categories, setCategories] = useState<Category[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    fetchCategories();
  }, []);

  const fetchCategories = async () => {
    try {
      const response = await api.get<Category[]>('category');
      setCategories(response.data);
    } catch {
      setError('Não foi possível carregar as categorias. Tente novamente.');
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

  return (
    <div>
      <div className="page-header">
        <h2>Categorias</h2>
        <Link to="/categories/create" className="btn btn-primary">
          + Nova Categoria
        </Link>
      </div>

      {error && (
        <Alert variant="danger" dismissible onClose={() => setError('')}>
          {error}
        </Alert>
      )}

      {categories.length === 0 ? (
        <div className="empty-state">
          <span className="empty-state-icon">🏷️</span>
          <p>Nenhuma categoria cadastrada. Clique em "Nova Categoria" para começar.</p>
        </div>
      ) : (
        <Table striped bordered hover responsive>
          <thead>
            <tr>
              <th>#</th>
              <th>Descrição</th>
              <th>Finalidade</th>
              <th>Ações</th>
            </tr>
          </thead>
          <tbody>
            {categories.map((cat) => {
              const config = PURPOSE_CONFIG[cat.purpose];
              return (
                <tr key={cat.id}>
                  <td>{cat.id}</td>
                  <td>{cat.description}</td>
                  <td>
                    <Badge bg={config.bg}>{config.label}</Badge>
                  </td>
                  <td>
                    <Link
                      to={`/categories/edit/${cat.id}`}
                      className="btn btn-warning btn-sm"
                    >
                      Editar
                    </Link>
                  </td>
                </tr>
              );
            })}
          </tbody>
        </Table>
      )}
    </div>
  );
};

export default CategoryList;

import React, { useEffect, useState } from 'react';
import { Form, Button, Alert, Spinner } from 'react-bootstrap';
import { useNavigate, useParams } from 'react-router-dom';
import { AxiosError } from 'axios';
import api from '../../api/api';
import { Category, CategoryContext } from '../../types';

/**
 * Formulário de criação e edição de categorias.
 *
 * Campos:
 *  - Descrição: texto livre, máximo 400 caracteres, obrigatório
 *  - Finalidade: define quais tipos de transação podem usar a categoria
 *      • Despesa  → apenas transações do tipo despesa
 *      • Receita  → apenas transações do tipo receita
 *      • Ambas    → qualquer tipo de transação
 *
 * A restrição de finalidade é validada no back-end ao criar transações;
 * aqui ela é informada ao usuário para orientar o cadastro.
 */
const CategoryForm: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const [description, setDescription] = useState('');
  const [purpose, setPurpose] = useState<CategoryContext>(CategoryContext.Expense);
  const [error, setError] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    if (id) {
      fetchCategory(parseInt(id, 10));
    }
  }, [id]);

  const fetchCategory = async (categoryId: number) => {
    try {
      const response = await api.get<Category>(`category/${categoryId}`);
      setDescription(response.data.description);
      setPurpose(response.data.purpose);
    } catch {
      setError('Erro ao carregar os dados da categoria.');
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');

    const trimmedDescription = description.trim();
    if (!trimmedDescription) {
      setError('A descrição é obrigatória.');
      return;
    }

    const categoryData = { description: trimmedDescription, purpose };
    setIsSubmitting(true);

    try {
      if (id) {
        await api.put(`category/${id}`, { id: parseInt(id, 10), ...categoryData });
      } else {
        await api.post('category', categoryData);
      }
      navigate('/categories');
    } catch (err) {
      const axiosError = err as AxiosError<string | { message?: string }>;
      const apiMessage = axiosError.response?.data;
      if (typeof apiMessage === 'string' && apiMessage) {
        setError(apiMessage);
      } else if (typeof apiMessage === 'object' && apiMessage?.message) {
        setError(apiMessage.message);
      } else {
        setError('Erro ao salvar a categoria. Tente novamente.');
      }
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div>
      <div className="page-header">
        <h2>{id ? 'Editar Categoria' : 'Nova Categoria'}</h2>
      </div>

      {error && (
        <Alert variant="danger" dismissible onClose={() => setError('')}>
          {error}
        </Alert>
      )}

      <Form onSubmit={handleSubmit} className="form-container">
        <Form.Group className="mb-3">
          <Form.Label>Descrição</Form.Label>
          <Form.Control
            type="text"
            value={description}
            onChange={(e) => setDescription(e.target.value)}
            maxLength={400}
            placeholder="Ex.: Alimentação, Salário, Aluguel…"
            required
          />
          <Form.Text className="text-muted">Máximo de 400 caracteres.</Form.Text>
        </Form.Group>

        <Form.Group className="mb-4">
          <Form.Label>Finalidade</Form.Label>
          <Form.Select
            value={purpose}
            onChange={(e) => setPurpose(parseInt(e.target.value, 10) as CategoryContext)}
          >
            <option value={CategoryContext.Expense}>Despesa</option>
            <option value={CategoryContext.Income}>Receita</option>
            <option value={CategoryContext.Both}>Ambas</option>
          </Form.Select>
          <Form.Text className="text-muted">
            Define quais tipos de transação podem utilizar esta categoria.
          </Form.Text>
        </Form.Group>

        <Button variant="primary" type="submit" disabled={isSubmitting}>
          {isSubmitting ? (
            <>
              <Spinner animation="border" size="sm" className="me-2" />
              Salvando…
            </>
          ) : (
            'Salvar'
          )}
        </Button>
        <Button
          variant="secondary"
          className="ms-2"
          onClick={() => navigate('/categories')}
          disabled={isSubmitting}
        >
          Cancelar
        </Button>
      </Form>
    </div>
  );
};

export default CategoryForm;

import React, { useEffect, useState } from 'react';
import { Form, Button, Alert, Spinner } from 'react-bootstrap';
import { useNavigate, useParams } from 'react-router-dom';
import { AxiosError } from 'axios';
import api from '../../api/api';
import { Person } from '../../types';
import { calculateAgeFromBirthDate } from '../../utils/format';

/**
 * Formulário de criação e edição de pessoas.
 *
 * Quando a rota contém `:id`, o componente entra em modo de edição:
 * carrega os dados atuais via GET antes de exibir o formulário.
 * Sem `:id`, o formulário inicia em branco para criação.
 *
 * Validações aplicadas:
 *  - Nome: obrigatório, máximo 200 caracteres, não pode ser apenas espaços
 *  - Data de nascimento: obrigatória e não pode ser uma data futura
 */
const PersonForm: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const [name, setName] = useState('');
  const [birthDate, setBirthDate] = useState('');
  const [error, setError] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    if (id) {
      fetchPerson(parseInt(id, 10));
    }
  }, [id]);

  const fetchPerson = async (personId: number) => {
    try {
      const response = await api.get<Person>(`person/${personId}`);
      setName(response.data.name);
      setBirthDate(response.data.birthDate);
    } catch {
      setError('Erro ao carregar os dados da pessoa.');
    }
  };

  const calculatedAge = birthDate ? calculateAgeFromBirthDate(birthDate) : null;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');

    // Validação manual — garante feedback em português antes de chamar a API
    const trimmedName = name.trim();
    if (!trimmedName) {
      setError('O nome é obrigatório.');
      return;
    }
    if (!birthDate) {
      setError('A data de nascimento é obrigatória.');
      return;
    }

    const selectedBirthDate = new Date(`${birthDate}T00:00:00`);
    const today = new Date();
    if (selectedBirthDate > today) {
      setError('A data de nascimento não pode ser no futuro.');
      return;
    }

    const personData = { name: trimmedName, birthDate };
    setIsSubmitting(true);

    try {
      if (id) {
        await api.put(`person/${id}`, { id: parseInt(id, 10), ...personData });
      } else {
        await api.post('person', personData);
      }
      navigate('/people');
    } catch (err) {
      // Tenta exibir a mensagem de erro retornada pela API; caso contrário, mensagem genérica
      const axiosError = err as AxiosError<string | { message?: string }>;
      const apiMessage = axiosError.response?.data;
      if (typeof apiMessage === 'string' && apiMessage) {
        setError(apiMessage);
      } else if (typeof apiMessage === 'object' && apiMessage?.message) {
        setError(apiMessage.message);
      } else {
        setError('Erro ao salvar a pessoa. Tente novamente.');
      }
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div>
      <div className="page-header">
        <h2>{id ? 'Editar Pessoa' : 'Nova Pessoa'}</h2>
      </div>

      {error && (
        <Alert variant="danger" dismissible onClose={() => setError('')}>
          {error}
        </Alert>
      )}

      <Form onSubmit={handleSubmit} className="form-container">
        <Form.Group className="mb-3">
          <Form.Label>Nome</Form.Label>
          <Form.Control
            type="text"
            value={name}
            onChange={(e) => setName(e.target.value)}
            maxLength={200}
            placeholder="Nome completo"
            required
          />
          <Form.Text className="text-muted">Máximo de 200 caracteres.</Form.Text>
        </Form.Group>

        <Form.Group className="mb-4">
          <Form.Label>Data de Nascimento</Form.Label>
          <Form.Control
            type="date"
            value={birthDate}
            onChange={(e) => setBirthDate(e.target.value)}
            required
          />
          {calculatedAge !== null && (
            <>
              <Form.Text className="text-muted d-block">Idade calculada: {calculatedAge} anos.</Form.Text>
              {calculatedAge < 18 && (
                <Form.Text className="text-warning fw-semibold d-block">
                  ⚠️ Menor de idade – apenas transações do tipo despesa serão permitidas.
                </Form.Text>
              )}
            </>
          )}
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
          onClick={() => navigate('/people')}
          disabled={isSubmitting}
        >
          Cancelar
        </Button>
      </Form>
    </div>
  );
};

export default PersonForm;

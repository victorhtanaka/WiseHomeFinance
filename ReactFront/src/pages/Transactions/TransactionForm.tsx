import React, { useEffect, useState } from 'react';
import { Form, Button, Alert, Spinner } from 'react-bootstrap';
import { useNavigate } from 'react-router-dom';
import { AxiosError } from 'axios';
import api from '../../api/api';
import { Person, Category, TransactionType, CategoryContext } from '../../types';
import { calculateAgeFromBirthDate } from '../../utils/format';

/**
 * Formulário de criação de transações.
 *
 * Regras de negócio aplicadas no cliente (validação antecipada):
 *
 *  1. Filtro de categorias por tipo:
 *     Quando o usuário seleciona o tipo (despesa/receita), o dropdown de
 *     categorias exibe apenas as compatíveis com aquele tipo.
 *     Categorias com finalidade "Ambas" aparecem sempre.
 *     Se o tipo mudar, a categoria já selecionada é resetada para forçar
 *     uma nova escolha válida.
 *
 *  2. Restrição de menor de idade:
 *     Pessoas com menos de 18 anos só podem ter transações do tipo despesa.
 *     O formulário bloqueia a tentativa de registrar uma receita para
 *     um menor, exibindo mensagem explicativa antes de chamar a API.
 *
 * Erros retornados pela API também são exibidos diretamente ao usuário.
 */
const TransactionForm: React.FC = () => {
  const navigate = useNavigate();

  // Campos do formulário
  const [description, setDescription] = useState('');
  const [value, setValue] = useState<number | ''>('');
  const [type, setType] = useState<TransactionType>(TransactionType.Expense);
  const [personId, setPersonId] = useState<number | ''>('');
  const [categoryId, setCategoryId] = useState<number | ''>('');

  // Dados carregados da API para os selects
  const [people, setPeople] = useState<Person[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);

  const [error, setError] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    fetchDependencies();
  }, []);

  /** Carrega pessoas e categorias em paralelo para preencher os selects. */
  const fetchDependencies = async () => {
    try {
      const [peopleRes, categoriesRes] = await Promise.all([
        api.get<Person[]>('person'),
        api.get<Category[]>('category'),
      ]);
      setPeople(peopleRes.data);
      setCategories(categoriesRes.data);
    } catch {
      setError('Erro ao carregar dados do formulário. Verifique se a API está em execução.');
    }
  };

  /**
   * Filtra categorias compatíveis com o tipo de transação selecionado.
   *
   * Lógica:
   *  - CategoryContext.Both    → sempre visível
   *  - CategoryContext.Expense → visível somente se tipo = Despesa
   *  - CategoryContext.Income  → visível somente se tipo = Receita
   */
  const availableCategories = categories.filter((c) => {
    if (c.purpose === CategoryContext.Both) return true;
    if (type === TransactionType.Expense) return c.purpose === CategoryContext.Expense;
    if (type === TransactionType.Income) return c.purpose === CategoryContext.Income;
    return false;
  });

  /** Pessoa atualmente selecionada, usada para validar restrição de menor. */
  const selectedPerson = people.find((p) => p.id === Number(personId));
  const isMinor =
    selectedPerson !== undefined &&
    calculateAgeFromBirthDate(selectedPerson.birthDate) < 18;

  const handleTypeChange = (newType: TransactionType) => {
    setType(newType);
    // Reseta categoria ao trocar o tipo para evitar categoria inválida salva
    setCategoryId('');
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');

    // Validações antes de enviar à API
    if (!description.trim()) {
      setError('A descrição é obrigatória.');
      return;
    }
    if (!value || Number(value) <= 0) {
      setError('O valor deve ser maior que zero.');
      return;
    }
    if (!personId) {
      setError('Selecione uma pessoa.');
      return;
    }
    if (!categoryId) {
      setError('Selecione uma categoria.');
      return;
    }

    // Regra de negócio: menor de idade só pode registrar despesas
    if (isMinor && type !== TransactionType.Expense) {
      setError('Menores de 18 anos só podem registrar transações do tipo despesa.');
      return;
    }

    const transactionData = {
      description: description.trim(),
      value: Number(value),
      type: Number(type),
      personId: Number(personId),
      categoryId: Number(categoryId),
    };

    setIsSubmitting(true);
    try {
      await api.post('transaction', transactionData);
      navigate('/transactions');
    } catch (err) {
      // Exibe mensagem de erro retornada pela API quando disponível
      const axiosError = err as AxiosError<string | { message?: string }>;
      const apiMessage = axiosError.response?.data;
      if (typeof apiMessage === 'string' && apiMessage) {
        setError(apiMessage);
      } else if (typeof apiMessage === 'object' && apiMessage?.message) {
        setError(apiMessage.message);
      } else {
        setError('Erro ao salvar a transação. Tente novamente.');
      }
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div>
      <div className="page-header">
        <h2>Nova Transação</h2>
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
            placeholder="Ex.: Compra de supermercado, Pagamento de salário…"
            required
          />
          <Form.Text className="text-muted">Máximo de 400 caracteres.</Form.Text>
        </Form.Group>

        <Form.Group className="mb-3">
          <Form.Label>Valor (R$)</Form.Label>
          <Form.Control
            type="number"
            step="0.01"
            value={value}
            onChange={(e) => setValue(parseFloat(e.target.value) || '')}
            min={0.01}
            placeholder="0,00"
            required
          />
        </Form.Group>

        <Form.Group className="mb-3">
          <Form.Label>Tipo</Form.Label>
          <Form.Select
            value={type}
            onChange={(e) => handleTypeChange(parseInt(e.target.value, 10) as TransactionType)}
          >
            <option value={TransactionType.Expense}>Despesa</option>
            <option value={TransactionType.Income}>Receita</option>
          </Form.Select>
        </Form.Group>

        <Form.Group className="mb-3">
          <Form.Label>Pessoa</Form.Label>
          <Form.Select
            value={personId}
            onChange={(e) => setPersonId(parseInt(e.target.value, 10) || '')}
            required
          >
            <option value="">Selecione uma pessoa</option>
            {people.map((p) => (
              <option key={p.id} value={p.id}>
                {p.name} ({calculateAgeFromBirthDate(p.birthDate)} anos)
              </option>
            ))}
          </Form.Select>
          {/* Aviso exibido quando a pessoa selecionada é menor de idade */}
          {isMinor && (
            <Form.Text className="text-warning fw-semibold">
              ⚠️ Menor de idade – apenas transações do tipo <strong>despesa</strong> são permitidas.
            </Form.Text>
          )}
        </Form.Group>

        <Form.Group className="mb-4">
          <Form.Label>Categoria</Form.Label>
          <Form.Select
            value={categoryId}
            onChange={(e) => setCategoryId(parseInt(e.target.value, 10) || '')}
            required
          >
            <option value="">Selecione uma categoria</option>
            {availableCategories.map((c) => (
              <option key={c.id} value={c.id}>
                {c.description}
              </option>
            ))}
          </Form.Select>
          <Form.Text className="text-muted">
            Exibindo apenas categorias compatíveis com o tipo de transação selecionado.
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
          onClick={() => navigate('/transactions')}
          disabled={isSubmitting}
        >
          Cancelar
        </Button>
      </Form>
    </div>
  );
};

export default TransactionForm;

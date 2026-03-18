import React, { useEffect, useState } from 'react';
import { Table, Button, Spinner, Alert } from 'react-bootstrap';
import { Link } from 'react-router-dom';
import api from '../../api/api';
import { Person } from '../../types';
import ConfirmModal from '../../components/ConfirmModal';
import { calculateAgeFromBirthDate } from '../../utils/format';

/**
 * Listagem de pessoas cadastradas no sistema.
 *
 * Funcionalidades:
 *  - Listar todas as pessoas com nome e idade
 *  - Navegar para criação (botão "Nova Pessoa")
 *  - Navegar para edição (botão "Editar" por linha)
 *  - Excluir pessoa via modal de confirmação
 *
 * Ao excluir, a API remove em cascata todas as transações vinculadas
 * à pessoa (regra de negócio da especificação).
 * Por isso a mensagem de confirmação adverte sobre esse efeito colateral.
 */
const PersonList: React.FC = () => {
  const [people, setPeople] = useState<Person[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Controle do modal de confirmação de exclusão
  const [showConfirm, setShowConfirm] = useState(false);
  const [personToDelete, setPersonToDelete] = useState<Person | null>(null);
  const [deleting, setDeleting] = useState(false);

  useEffect(() => {
    fetchPeople();
  }, []);

  const fetchPeople = async () => {
    try {
      const response = await api.get<Person[]>('person');
      setPeople(response.data);
    } catch {
      setError('Não foi possível carregar as pessoas. Tente novamente.');
    } finally {
      setLoading(false);
    }
  };

  /** Abre o modal solicitando confirmação antes de excluir. */
  const requestDelete = (person: Person) => {
    setPersonToDelete(person);
    setShowConfirm(true);
  };

  /** Executa a exclusão após confirmação no modal. */
  const confirmDelete = async () => {
    if (!personToDelete) return;
    setDeleting(true);
    try {
      await api.delete(`person/${personToDelete.id}`);
      // Remove o registro da lista local sem necessidade de refetch
      setPeople((prev) => prev.filter((p) => p.id !== personToDelete.id));
      setShowConfirm(false);
      setPersonToDelete(null);
    } catch {
      setError('Erro ao excluir a pessoa. Tente novamente.');
      setShowConfirm(false);
    } finally {
      setDeleting(false);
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
        <h2>Pessoas</h2>
        <Link to="/people/create" className="btn btn-primary">
          + Nova Pessoa
        </Link>
      </div>

      {error && (
        <Alert variant="danger" dismissible onClose={() => setError('')}>
          {error}
        </Alert>
      )}

      {people.length === 0 ? (
        <div className="empty-state">
          <span className="empty-state-icon">👤</span>
          <p>Nenhuma pessoa cadastrada. Clique em "Nova Pessoa" para começar.</p>
        </div>
      ) : (
        <Table striped bordered hover responsive>
          <thead>
            <tr>
              <th>#</th>
              <th>Nome</th>
              <th>Idade</th>
              <th>Ações</th>
            </tr>
          </thead>
          <tbody>
            {people.map((person) => {
              const age = calculateAgeFromBirthDate(person.birthDate);

              return (
                <tr key={person.id}>
                  <td>{person.id}</td>
                  <td>{person.name}</td>
                  <td>
                    {age} anos
                    {age < 18 && (
                      <span className="badge bg-warning text-dark ms-2" title="Menor de idade – apenas despesas">
                        Menor
                      </span>
                    )}
                  </td>
                  <td>
                    <Link
                      to={`/people/edit/${person.id}`}
                      className="btn btn-warning btn-sm me-2"
                    >
                      Editar
                    </Link>
                    <Button
                      variant="danger"
                      size="sm"
                      onClick={() => requestDelete(person)}
                    >
                      Excluir
                    </Button>
                  </td>
                </tr>
              );
            })}
          </tbody>
        </Table>
      )}

      {/* Modal de confirmação de exclusão */}
      <ConfirmModal
        show={showConfirm}
        title="Excluir Pessoa"
        message={`Tem certeza que deseja excluir "${personToDelete?.name}"? Todas as transações dessa pessoa também serão excluídas.`}
        confirmText="Excluir"
        isLoading={deleting}
        onConfirm={confirmDelete}
        onCancel={() => { setShowConfirm(false); setPersonToDelete(null); }}
      />
    </div>
  );
};

export default PersonList;

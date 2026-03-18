import React from 'react';
import { BrowserRouter as Router, Routes, Route, NavLink } from 'react-router-dom';
import { Container, Nav, Navbar } from 'react-bootstrap';
import Dashboard from './pages/Dashboard';
import PersonList from './pages/People/PersonList';
import PersonForm from './pages/People/PersonForm';
import CategoryList from './pages/Categories/CategoryList';
import CategoryForm from './pages/Categories/CategoryForm';
import CategoryTotals from './pages/Categories/CategoryTotals';
import TransactionList from './pages/Transactions/TransactionList';
import TransactionForm from './pages/Transactions/TransactionForm';

/**
 * Página exibida quando nenhuma rota corresponde ao caminho acessado.
 */
const NotFound: React.FC = () => (
  <div className="empty-state mt-5">
    <span className="empty-state-icon">🔍</span>
    <h3>Página não encontrada</h3>
    <p>O endereço acessado não existe. Use o menu acima para navegar.</p>
  </div>
);

/**
 * Componente raiz da aplicação.
 *
 * Responsável por:
 *  - Configurar o roteamento (BrowserRouter + Routes)
 *  - Renderizar a barra de navegação global
 *  - Mapear cada caminho URL ao componente de página correspondente
 *
 * O `NavLink` do React Router é usado nos itens de menu: ele adiciona
 * automaticamente a classe CSS `active` ao link da rota atual, permitindo
 * o destaque visual sem lógica manual.
 */
function App() {
  return (
    <Router>
      <Navbar bg="dark" variant="dark" expand="lg">
        <Container>
          <Navbar.Brand as={NavLink} to="/">
            Gastos Residenciais
          </Navbar.Brand>
          <Navbar.Toggle aria-controls="main-nav" />
          <Navbar.Collapse id="main-nav">
            <Nav className="me-auto">
              {/* `end` evita que "/" fique ativo em todas as rotas filhas */}
              <Nav.Link as={NavLink} to="/" end>Dashboard</Nav.Link>
              <Nav.Link as={NavLink} to="/people">Pessoas</Nav.Link>
              <Nav.Link as={NavLink} to="/categories">Categorias</Nav.Link>
              <Nav.Link as={NavLink} to="/transactions">Transações</Nav.Link>
              <Nav.Link as={NavLink} to="/category-totals">Tot. Categorias</Nav.Link>
            </Nav>
          </Navbar.Collapse>
        </Container>
      </Navbar>

      <Container className="mt-4 pb-5">
        <Routes>
          {/* Dashboard – totais gerais e por pessoa */}
          <Route path="/" element={<Dashboard />} />

          {/* Pessoas – CRUD completo */}
          <Route path="/people" element={<PersonList />} />
          <Route path="/people/create" element={<PersonForm />} />
          <Route path="/people/edit/:id" element={<PersonForm />} />

          {/* Categorias – criação, listagem e edição */}
          <Route path="/categories" element={<CategoryList />} />
          <Route path="/categories/create" element={<CategoryForm />} />
          <Route path="/categories/edit/:id" element={<CategoryForm />} />

          {/* Transações – criação e listagem */}
          <Route path="/transactions" element={<TransactionList />} />
          <Route path="/transactions/create" element={<TransactionForm />} />

          {/* Consulta de totais por categoria */}
          <Route path="/category-totals" element={<CategoryTotals />} />

          {/* Rota coringa: exibe 404 para caminhos desconhecidos */}
          <Route path="*" element={<NotFound />} />
        </Routes>
      </Container>
    </Router>
  );
}

export default App;

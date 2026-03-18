import axios from 'axios';

// Cliente HTTP central da aplicação.
// Mantém a URL base da API para evitar repetição nas chamadas.
const api = axios.create({
  // Ajuste a porta caso a API esteja rodando em outro endereço local.
  baseURL: 'https://localhost:7213/api',
});

export default api;
# WiseHomeFinance - Execução local

Este repositório possui dois projetos:

- `ReactFront` (frontend React + Vite)
- `WiseHomeFinanceAPI` (backend ASP.NET Core 8 + SQL Server)

## Pré-requisitos

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/) (com npm)
- SQL Server local (ex.: SQL Server Express)
- (Opcional) ferramenta `dotnet-ef` para aplicar migrações

## 1) Configurar a string de conexão

Arquivo:

- `WiseHomeFinanceAPI/WiseHomeFinance.API/appsettings.json`

Valor atual:

```json
"ConnectionStrings": {
  "Default": "Data Source=localhost\\SQLEXPRESS;Initial Catalog=WiseHomeFinanceDB;Trusted_Connection=True;Integrated Security=true;TrustServerCertificate=True"
}
```

Se sua instância SQL for diferente, ajuste esse valor.

## 2) Restaurar dependências

Na raiz do repositório:

```powershell
cd WiseHomeFinanceAPI
dotnet restore .\WiseHomeFinance.API.sln

cd ..\ReactFront
npm install
```

## 3) Preparar HTTPS local da API

```powershell
dotnet dev-certs https --trust
```

## 4) Criar/atualizar banco de dados (EF Core)

Na pasta `WiseHomeFinanceAPI`:

```powershell
cd WiseHomeFinanceAPI
```

Se não tiver o `dotnet-ef` instalado:

```powershell
dotnet tool install --global dotnet-ef
```

Aplicar migrações:

```powershell
dotnet ef database update --project .\WiseHomeFinance.Infrastructure.Data\WiseHomeFinance.Infrastructure.Data.csproj --startup-project .\WiseHomeFinance.API\WiseHomeFinance.API.csproj
```

## 5) Subir a API

Em um terminal:

```powershell
cd WiseHomeFinanceAPI\WiseHomeFinance.API
dotnet run --launch-profile https
```

Endpoints locais:

- Swagger: `https://localhost:7213/swagger`
- API base: `https://localhost:7213/api`

## 6) Subir o frontend

Em outro terminal:

```powershell
cd ReactFront
npm run dev
```

A aplicação abrirá em algo como:

- `http://localhost:5173`

## Observações importantes

- O frontend já está configurado para consumir `https://localhost:7213/api` em `ReactFront/src/api/api.ts`.
- Se mudar a porta da API, atualize o `baseURL` em `ReactFront/src/api/api.ts`.
- Em ambiente `Development`, a API permite CORS de qualquer origem.

## Execução rápida (resumo)

Terminal 1 (API):

```powershell
cd WiseHomeFinanceAPI\WiseHomeFinance.API
dotnet run --launch-profile https
```

Terminal 2 (Front):

```powershell
cd ReactFront
npm install
npm run dev
```

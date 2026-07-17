# Como Executar o Projeto

Este projeto é dividido em duas partes:

- **Back-end:** ASP.NET Core Web API
- **Front-end:** React + TypeScript (Vite)

## Executando o Back-end (ASP.NET Core)

1. Abra um terminal na pasta do projeto da API.

2. Execute o comando:

   ```bash
   dotnet run
   ```

3. A API será iniciada e estará disponível em:

   ```
   http://localhost:5114
   ```

---

## Executando o Front-end (React + TypeScript)

1. Abra um **novo terminal** e navegue até a pasta do front-end:

   ```bash
   cd frontend
   ```

2. Caso seja a primeira execução, instale as dependências:

   ```bash
   npm install
   ```

3. Inicie o servidor de desenvolvimento:

   ```bash
   npm run dev
   ```

4. Abra no navegador o endereço exibido no terminal (geralmente):

   ```
   http://localhost:5173
   ```

---

## Observações

- O back-end deve estar em execução antes de utilizar o front-end.
- Utilize dois terminais: um para a API e outro para o front-end.
- O Banco de dados padrão do projeto está inicializado, sinta-se livre para alterá-lo

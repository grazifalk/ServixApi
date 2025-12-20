# Servix

O **Servix** é um sistema completo para controle e gestão de ordens de serviço, integrando um banco de dados relacional com uma API RESTful desenvolvida em .NET. O sistema simula um ambiente real com clientes, técnicos, serviços, produtos e ordens, permitindo cadastro, consulta e histórico de alterações com rastreabilidade.

> Este projeto faz parte do meu **Plano de Desenvolvimento Individual (PDI)** com o objetivo de consolidar conhecimentos avançados em **C#**, **.NET**, **Entity Framework** e **SQL Server**.

---

## ✨ Funcionalidades da API

- CRUD completo de **Clientes, Técnicos, Produtos e Serviços**
- Cadastro de **Ordens de Serviço** com vínculo a cliente e técnico
- Log automático de alteração de status da ordem
- Endpoints RESTful documentados via **Swagger**
- Padrão de camadas com **DTOs, Services, Interfaces e Controllers**
- Métodos totalmente **assíncronos** (`async/await`) com boas práticas

---

## 📂 Estrutura do Projeto

```bash
Servix/
├── Servix.Domain/              # Entidades de domínio (ORM)
├── Servix.Application/         # DTOs, Interfaces, Services e Mappings
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   └── Mappings/               # AutoMapperProfile
├── Servix.Infra/               # DbContext e acesso ao banco
├── ServixApi/                  # API com Controllers e Swagger
└── Servix.sln                  # Solução .NET
```

---

## 🧠 Estrutura do Banco de Dados

O banco contém as seguintes tabelas principais:

| Tabela               | Descrição                                           |
|----------------------|-----------------------------------------------------|
| `Clientes`           | Dados dos clientes                                  |
| `Tecnicos`           | Profissionais responsáveis pelo atendimento         |
| `Produtos`           | Produtos utilizados nos serviços                    |
| `Servicos`           | Tipos de serviços realizados                        |
| `Ordens`             | Registro da ordem de serviço com cliente e técnico |
| `LogAlteracaoStatus` | Log automático da troca de status da ordem          |

---

## 🛠 Tecnologias Utilizadas

- **.NET** / C#
- **Entity Framework Core**
- **SQL Server**
- **AutoMapper**
- **Swagger / Swashbuckle**
- **LINQ**
- **Task/Async-Await**
- **Camadas separadas (DDD simplificado)**

---

## 🔍 Exemplos de Regras Aplicadas

- Alterações no status da ordem registram automaticamente um log (`LogAlteracaoStatus`)
- O status da ordem pode ser `"Novo"`, `"Em andamento"`, `"Concluído"` ou `"Cancelado"`
- Todas as operações são assíncronas, melhorando a escalabilidade da API

---

## 🚀 Como Executar Localmente

1. Clone este repositório:
   ```bash
   git clone https://github.com/grazifalk/ServixApi.git
   ```

2. Abra o projeto no Visual Studio.

3. Configure a **string de conexão** no `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=Servix;Trusted_Connection=True;"
   }
   ```

4. Execute o comando para aplicar o `DbContext`:
   ```bash
   Update-Database
   ```

5. Inicie o projeto e acesse o Swagger em:
   ```
   https://localhost:44386/swagger
   ```

---

## 📌 Próximos Passos

- [ ] Associar serviços e produtos às ordens (N:N)
- [ ] Gerar PDF da ordem de serviço
- [ ] Criar dashboard com métricas (técnico com mais atendimentos, tempo médio, etc)
- [ ] Implementar autenticação (JWT ou ASP.NET Identity)
- [ ] Testes unitários e integração

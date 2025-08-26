# 📚 BookStore Project

**Solução:** `BookStore.sln`

Um sistema completo de livraria construído com .NET 8 e Clean Architecture, incluindo APIs para gerenciamento de catálogo de livros e consulta de ISBN.

## 🏗️ Estrutura do Projeto

| Camada/Pasta   | Projeto                                    | Tipo    | Descrição                                                          |
| -------------- | ------------------------------------------ | ------- | ------------------------------------------------------------------ |
| Web            | `Web.BookStore.Api.Catalog`                | WebAPI  | API de Catálogo de Livros; CRUD via Oracle e Entity Framework     |
| Web            | `Web.BookStore.Api.Isbn`                   | WebAPI  | API de consulta ISBN via Google Books API com resilience patterns |
| Web            | `Web.BookStore.Mvc`                        | MVC     | Frontend MVC que consome as APIs                                   |
| Core           | `Core.BookStore.Domain`                    | Library | Entidades de domínio e interfaces. Sem dependências externas      |
| Core           | `Core.BookStore.Application`               | Library | Serviços de aplicação e regras de negócio                         |
| Infrastructure | `Infrastructure.BookStore.Persistence`     | Library | Entity Framework Core + Oracle + Migrations                       |
| Infrastructure | `Infrastructure.BookStore.Integration`     | Library | Integração com APIs externas (Google Books) + HttpClient          |
| Shared         | `Shared.BookStore.Contracts`               | Library | DTOs e contratos compartilhados entre camadas                     |

## 🚀 Tecnologias Utilizadas

- **.NET 8**
- **Entity Framework Core com Oracle**
- **Clean Architecture**
- **Swagger/OpenAPI**
- **HttpClient com patterns de resilience**
- **Princípios SOLID**
- **Repository Pattern**
- **Dependency Injection**

## 📋 Pré-requisitos

- **.NET SDK 8.0+**
- **Oracle Database** (local ou remoto)
- **dotnet-ef tool** instalado globalmente

## � Como Executar (Rápido)

### Opção 1: Script Automático
```powershell
.\start-apis.ps1
```

### Opção 2: Manual
Execute cada comando em terminais separados:

```powershell
# API de ISBN (funciona sem banco - porta 5002)
cd src/Web/Web.BookStore.Api.Isbn
dotnet run --urls http://localhost:5002

# API de Catálogo (precisa Oracle - porta 5001)
cd src/Web/Web.BookStore.Api.Catalog
dotnet run --urls http://localhost:5001
```

## 🌐 Endpoints e Acessos

### APIs Funcionais
- **� ISBN API Swagger:** http://localhost:5002/swagger
- **� Catalog API Swagger:** http://localhost:5001/swagger

### Teste Rápido da ISBN API
```
GET http://localhost:5002/api/isbn/9781234567890
GET http://localhost:5002/api/isbn/health
```

### Principais Endpoints

#### Catalog API (localhost:5001)
- `GET /api/books` - Lista todos os livros
- `GET /api/books/{id}` - Busca livro por ID
- `GET /api/books/isbn/{isbn}` - Busca livro por ISBN
- `GET /api/books/author/{author}` - Livros por autor
- `GET /api/books/category/{category}` - Livros por categoria
- `POST /api/books` - Criar novo livro
- `PUT /api/books/{id}` - Atualizar livro
- `DELETE /api/books/{id}` - Deletar livro (soft delete)

#### ISBN API (localhost:5002)
- `GET /api/isbn/{isbn}` - Consulta informações de livro por ISBN
- `GET /api/isbn/health` - Health check

## 📊 Arquitetura e Princípios SOLID

### Single Responsibility Principle (SRP)
- Cada camada tem uma responsabilidade única
- Domain: apenas entidades e interfaces
- Application: apenas regras de negócio
- Infrastructure: apenas acesso a dados e integrações

### Open/Closed Principle (OCP)
- Interfaces permitem extensão sem modificação
- Novos repositórios podem ser adicionados implementando `IBookRepository`
- Novos serviços de integração via interfaces

### Dependency Inversion Principle (DIP)
- Application depende de abstrações do Domain
- Infraestrutura implementa as interfaces do Domain
- Injeção de dependência configura as implementações

## 🗃️ Banco de Dados

### Entidade Principal: Book
- **Id:** Identificador único (GUID)
- **ISBN:** Código ISBN único
- **Title:** Título do livro
- **Author:** Autor(es)
- **Publisher:** Editora
- **PublicationDate:** Data de publicação
- **Price:** Preço
- **Description:** Descrição
- **Category:** Categoria
- **StockQuantity:** Quantidade em estoque
- **CreatedAt/UpdatedAt:** Timestamps
- **IsActive:** Soft delete flag

### Índices
- Único em ISBN
- Índice em Author
- Índice em Category

## 🔄 Integração Externa

### Google Books API
- Consulta informações de livros via ISBN
- Retry patterns para resilience
- Timeout configurável
- Tratamento de erros robusto

## 🛠️ Desenvolvimento

### Padrões Utilizados
- **Repository Pattern** para acesso a dados
- **Service Layer** para regras de negócio
- **DTO Pattern** para transferência de dados
- **Clean Architecture** para separação de responsabilidades

### Estrutura de DTOs
- `BookDto` - Representação completa do livro
- `CreateBookDto` - Dados para criação
- `UpdateBookDto` - Dados para atualização
- `IsbnDto` - Informações vindas da API externa

## 📝 Notas Importantes

1. **Oracle Database:** A API Catalog requer Oracle configurado para funcionar completamente
2. **API ISBN:** Funciona independentemente do banco, consume Google Books API
3. **CORS:** Configurado para permitir consumo pelo MVC
4. **Logs:** Estruturados para debugging e monitoramento
5. **Soft Delete:** Livros são marcados como inativos ao invés de serem removidos

## 🤝 Contribuição

Este projeto segue os princípios de Clean Code e Clean Architecture. Ao contribuir:

1. Mantenha a separação de responsabilidades
2. Use async/await para operações I/O
3. Implemente testes unitários
4. Documente APIs com Swagger
5. Siga os padrões SOLID

---

**Projeto criado com:** .NET 8 + Clean Architecture + Oracle + Entity Framework Core

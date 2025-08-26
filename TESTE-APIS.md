# 🧪 BookStore APIs - Guia de Testes

## ✅ Status das APIs
- **Catalog API**: https://localhost:5001/swagger _(Oracle Database)_
- **ISBN API**: https://localhost:5002/swagger _(Google Books API)_

---

## 📚 **Testando a Catalog API** (Oracle Database)

### 1. **Listar todos os livros**
```http
GET https://localhost:5001/api/books
Accept: application/json
```

### 2. **Criar um novo livro**
```http
POST https://localhost:5001/api/books
Content-Type: application/json

{
  "isbn": "9780134685991",
  "title": "Effective Java",
  "author": "Joshua Bloch",
  "publisher": "Addison-Wesley",
  "publicationDate": "2018-01-06T00:00:00Z",
  "price": 52.99,
  "description": "The definitive guide to Java programming language best practices",
  "category": "Programming",
  "stockQuantity": 15
}
```

### 3. **Buscar livro por ID** (substitua {id} pelo ID retornado)
```http
GET https://localhost:5001/api/books/{id}
Accept: application/json
```

### 4. **Atualizar um livro** (substitua {id} pelo ID do livro)
```http
PUT https://localhost:5001/api/books/{id}
Content-Type: application/json

{
  "isbn": "9780134685991",
  "title": "Effective Java - 3rd Edition",
  "author": "Joshua Bloch",
  "publisher": "Addison-Wesley Professional",
  "publicationDate": "2018-01-06T00:00:00Z",
  "price": 49.99,
  "description": "The definitive guide to Java programming language best practices - Updated Edition",
  "category": "Programming",
  "stockQuantity": 20
}
```

### 5. **Excluir um livro** (Soft Delete)
```http
DELETE https://localhost:5001/api/books/{id}
```

---

## 🔍 **Testando a ISBN API** (Google Books)

### 1. **Consultar livro por ISBN**
```http
GET https://localhost:5002/api/isbn/9780134685991
Accept: application/json
```

### 2. **Buscar livros por termo**
```http
GET https://localhost:5002/api/isbn/search/clean%20architecture
Accept: application/json
```

### 3. **Outros ISBNs para teste**
```http
GET https://localhost:5002/api/isbn/9780134494166
GET https://localhost:5002/api/isbn/9781617294945
GET https://localhost:5002/api/isbn/9780132350884
```

---

## 💾 **Dados de Exemplo para Testes**

### Livro 1 - Clean Architecture
```json
{
  "isbn": "9780134494166",
  "title": "Clean Architecture: A Craftsman's Guide to Software Structure and Design",
  "author": "Robert C. Martin",
  "publisher": "Prentice Hall",
  "publicationDate": "2017-09-20T00:00:00Z",
  "price": 45.99,
  "description": "Building upon the success of best-sellers The Clean Coder and Clean Code, legendary software craftsman Robert C. Martin shows how to bring greater professionalism and discipline to application architecture.",
  "category": "Software Engineering",
  "stockQuantity": 25
}
```

### Livro 2 - Domain-Driven Design
```json
{
  "isbn": "9780321125217",
  "title": "Domain-Driven Design: Tackling Complexity in the Heart of Software",
  "author": "Eric Evans",
  "publisher": "Addison-Wesley Professional",
  "publicationDate": "2003-08-20T00:00:00Z",
  "price": 58.99,
  "description": "Describes a vision of how to bring together domain experts and software developers to produce software that addresses complex business needs.",
  "category": "Software Engineering",
  "stockQuantity": 12
}
```

### Livro 3 - Microservices Patterns
```json
{
  "isbn": "9781617294549",
  "title": "Microservices Patterns: With examples in Java",
  "author": "Chris Richardson",
  "publisher": "Manning Publications",
  "publicationDate": "2018-10-25T00:00:00Z",
  "price": 54.99,
  "description": "Shows how to build production-ready microservice applications with tested microservice patterns.",
  "category": "Microservices",
  "stockQuantity": 18
}
```

---

## 🔧 **Usando PowerShell para Testes**

### Testar GET (Listar livros)
```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/books" -Method GET -SkipCertificateCheck
```

### Testar POST (Criar livro)
```powershell
$book = @{
    isbn = "9780134685991"
    title = "Effective Java"
    author = "Joshua Bloch"
    publisher = "Addison-Wesley"
    publicationDate = "2018-01-06T00:00:00Z"
    price = 52.99
    description = "The definitive guide to Java programming"
    category = "Programming"
    stockQuantity = 15
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/books" -Method POST -Body $book -ContentType "application/json" -SkipCertificateCheck
```

### Testar ISBN API
```powershell
Invoke-RestMethod -Uri "https://localhost:5002/api/isbn/9780134685991" -Method GET -SkipCertificateCheck
```

---

## ✅ **Verificações de Sucesso**

### ✅ Catalog API funcionando quando:
- GET `/api/books` retorna array JSON (mesmo que vazio)
- POST `/api/books` retorna 201 Created com o livro criado
- PUT `/api/books/{id}` retorna 200 OK com livro atualizado
- DELETE `/api/books/{id}` retorna 204 No Content

### ✅ ISBN API funcionando quando:
- GET `/api/isbn/{isbn}` retorna dados do Google Books
- GET `/api/isbn/search/{term}` retorna lista de livros

### ✅ Oracle Database funcionando quando:
- Livros criados aparecem na listagem
- Updates são persistidos
- Soft delete funciona (livros não aparecem mais)

---

## 🚨 **Troubleshooting**

### Internal Server Error (500)
- Verificar logs da API no terminal
- Confirmar se Oracle está conectado
- Verificar se migration foi aplicada

### Certificate Errors
- Usar `-SkipCertificateCheck` no PowerShell
- Ou configurar certificado de desenvolvimento

### Oracle Connection Issues
- Verificar connection string no appsettings
- Confirmar credenciais da FIAP
- Testar conectividade de rede

---

**🎯 Objetivo**: Ambas as APIs devem responder sem erros 500!

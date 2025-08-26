# 🏗️ BookStore System Architecture

## 📋 System Design Overview

```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                           🌐 PRESENTATION LAYER                                 │
├─────────────────────────────────────────────────────────────────────────────────┤
│  👤 Users  →  🖥️ MVC Frontend  →  📚 Catalog API  →  🔍 ISBN API               │
│                     ↓                    ↓               ↓                      │
│               (HTTPS/REST)         (Oracle CRUD)    (Google Books)              │
└─────────────────────────────────────────────────────────────────────────────────┘
                                      ↓
┌─────────────────────────────────────────────────────────────────────────────────┐
│                           🏗️ APPLICATION LAYER                                  │
├─────────────────────────────────────────────────────────────────────────────────┤
│  📖 BookService  ←→  📄 DTOs/Contracts  ←→  🔗 Integration Services             │
│       ↓                                              ↓                          │
│  (Business Logic)                              (External APIs)                  │
└─────────────────────────────────────────────────────────────────────────────────┘
                                      ↓
┌─────────────────────────────────────────────────────────────────────────────────┐
│                            🎯 DOMAIN LAYER                                      │
├─────────────────────────────────────────────────────────────────────────────────┤
│  📚 Book Entity  ←→  🔌 IBookRepository  ←→  ⚙️ Domain Services                │
│       ↓                     ↓                                                   │
│  (Core Business)     (Contracts Only)                                          │
└─────────────────────────────────────────────────────────────────────────────────┘
                                      ↓
┌─────────────────────────────────────────────────────────────────────────────────┐
│                          🔧 INFRASTRUCTURE LAYER                                │
├─────────────────────────────────────────────────────────────────────────────────┤
│  💾 EF Core + Oracle  ←→  🛡️ Resilience Patterns  ←→  🌐 HTTP Clients         │
│         ↓                         ↓                           ↓                │
│   (Data Access)            (Retry/Circuit Breaker)      (External APIs)        │
└─────────────────────────────────────────────────────────────────────────────────┘
                                      ↓
┌─────────────────────────────────────────────────────────────────────────────────┐
│                           💾 EXTERNAL SYSTEMS                                   │
├─────────────────────────────────────────────────────────────────────────────────┤
│  🗄️ Oracle Database (FIAP)  ←→  📚 Google Books API  ←→  🌍 External Services │
└─────────────────────────────────────────────────────────────────────────────────┘
```

## 🛡️ Resilience Patterns Implementation

```
┌─────────────────────────────────────────────────────────────────────┐
│                        RESILIENCE STRATEGY                          │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  🔄 RETRY PATTERN                    ⚡ CIRCUIT BREAKER             │
│  ├─ Exponential Backoff             ├─ Failure Threshold: 5         │
│  ├─ Max Attempts: 3                 ├─ Break Duration: 30s          │
│  ├─ Jitter Enabled                  └─ Half-Open Testing            │
│  └─ Transient Failure Detection                                     │
│                                                                     │
│  ⏱️ TIMEOUT PATTERN                  🚧 BULKHEAD PATTERN            │
│  ├─ HTTP Calls: 30s                 ├─ Resource Isolation           │
│  ├─ Database: 60s                   ├─ Separate Thread Pools        │
│  └─ Critical Operations: 120s       └─ Failure Containment          │
│                                                                     │
│  📊 MONITORING & OBSERVABILITY      🏥 HEALTH CHECKS                │
│  ├─ Structured Logging              ├─ Database Connectivity        │
│  ├─ Request Correlation             ├─ External API Status          │
│  ├─ Performance Metrics             └─ System Resources             │
│  └─ Error Tracking                                                  │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

## 🎯 Clean Architecture Flow

```
┌──────────────────────────────────────────────────────────────────────┐
│                    DEPENDENCY DIRECTION                              │
│                         ↓ ↓ ↓                                       │
│  WEB → APPLICATION → DOMAIN ← INFRASTRUCTURE                         │
│   ↓        ↓           ↑           ↑                                 │
│ APIs    Services   Entities    Repositories                          │
│                                                                      │
│  📐 DEPENDENCY INVERSION PRINCIPLE                                   │
│  • High-level modules don't depend on low-level modules             │
│  • Both depend on abstractions (interfaces)                         │
│  • Abstractions don't depend on details                             │
│  • Details depend on abstractions                                   │
└──────────────────────────────────────────────────────────────────────┘
```

## 🔧 Technology Stack & Patterns

```
┌─────────────────────┬─────────────────────┬─────────────────────┐
│    CORE TECH        │    PATTERNS         │    INFRASTRUCTURE   │
├─────────────────────┼─────────────────────┼─────────────────────┤
│ .NET 8              │ Clean Architecture  │ Oracle Database     │
│ Entity Framework 9  │ Repository Pattern  │ Google Books API    │
│ ASP.NET Core        │ Service Layer       │ HTTP Clients        │
│ Swagger/OpenAPI     │ DTO Pattern         │ Polly Resilience   │
│ Dependency Injection│ SOLID Principles    │ Structured Logging  │
│ HTTPS/TLS          │ Domain-Driven Design│ Health Checks       │
└─────────────────────┴─────────────────────┴─────────────────────┘
```

## 📊 System Capabilities

### ✅ Functional Features
- **CRUD Operations**: Complete book management
- **ISBN Lookup**: External API integration
- **Search & Filter**: By author, category, ISBN
- **Soft Delete**: Data preservation
- **Data Validation**: Business rules enforcement

### 🛡️ Non-Functional Features
- **High Availability**: Resilience patterns
- **Scalability**: Layered architecture
- **Maintainability**: Clean code principles
- **Testability**: Dependency injection
- **Security**: HTTPS, input validation
- **Observability**: Logging and monitoring

### 🔗 Integration Points
- **Oracle Database**: Primary data store
- **Google Books API**: External book information
- **Swagger UI**: API documentation
- **Health Endpoints**: System monitoring

## 🎯 Architecture Benefits

1. **🔄 Loose Coupling**: Layers communicate through interfaces
2. **🧪 Testability**: Easy unit testing with dependency injection
3. **🔧 Maintainability**: Clear separation of concerns
4. **📈 Scalability**: Independent layer scaling
5. **🛡️ Resilience**: Built-in failure handling
6. **🔄 Extensibility**: New features without breaking existing code
7. **📋 Standards**: Follows industry best practices
8. **🎯 Domain Focus**: Business logic at the center

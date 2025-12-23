# ScratchBankATM: Event Sourcing & CQRS Banking System

A production-ready demo of a modern banking backend using **Event Sourcing**, **CQRS**, and **Domain-Driven Design (DDD)**. It features advanced architecture with full auditability, multiple consistency models, and enterprise-grade scalability.

[![.NET 9](https://img.shields.io/badge/.NET-9.0-purple.svg)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![Event Sourcing](https://img.shields.io/badge/Pattern-Event%20Sourcing-blue.svg)](https://martinfowler.com/eaaDev/EventSourcing.html)
[![CQRS](https://img.shields.io/badge/Pattern-CQRS-green.svg)](https://martinfowler.com/bliki/CQRS.html)

---

## 🏗️ **Architecture & Patterns**

### **Core Patterns Implemented**

#### **Event Sourcing**
- Events as immutable source of truth
- Temporal state reconstruction capabilities
- Complete audit trail with causal ordering
- Stream-based aggregate persistence

#### **CQRS (Command Query Responsibility Segregation)**  
- Separate optimized read and write models
- Multiple projection strategies for different use cases
- Independent scaling of read and write sides

#### **Domain-Driven Design**
- Rich aggregate roots with business logic encapsulation
- Value objects with invariant enforcement  
- Domain events capturing business occurrences
- Ubiquitous language throughout codebase

#### **Clean Architecture**
- Dependency inversion with proper layering
- Framework-independent business logic
- Testable and maintainable design
- Clear separation of concerns

### **Advanced Patterns**

#### **Multiple Query Strategies**
| Strategy | Consistency | Use Case |
|----------|-------------|----------|
| **Projection** | Eventual | User interfaces, dashboards |
| **EventReplay** | Immediate | Auditing, dispute resolution |
| **Snapshot** | Immediate | Financial reconciliation |

#### **Optimistic Concurrency Control**

```sql
CREATE UNIQUE INDEX IX_Events_Stream_Version
ON Events (AggregateType, AggregateId, Version);
```
---

## 📦 **What's Included**

### **Domain Implementation**
- **BankAccount Aggregate** - Rich domain model with business rules
- **Value Objects** - Money, AccountNumber with invariant enforcement
- **Domain Events** - AccountCreated, MoneyDeposited, CashWithdrawn, AccountDeactivated
- **Domain Services** - Account validation and business rule enforcement

### **Event Store Infrastructure**
- **Stream-based event persistence** with SQL Server backend
- **Optimistic concurrency control** via database constraints  
- **Event serialization** with JSON and type metadata
- **Snapshot optimization** with configurable policies

### **Query Infrastructure**
- **Projection store** for optimized read models
- **Event replay engine** for source-of-truth queries
- **Snapshot + incremental replay** for balanced performance

### **Integration Components**
- **CQRS command/query handlers** using Paramore Brighter
- **Integration event publishing** via Azure Service Bus
- **Outbox pattern implementation** for transactional messaging
- **Background projection updates** with eventual consistency
- **RESTful API** with Controllers

---

## 🚀 **Technology Stack**

### **Core Framework**
- **[.NET 9](https://dotnet.microsoft.com/download/dotnet/9.0)** 
- **[Entity Framework Core 9](https://docs.microsoft.com/en-us/ef/core/)**
- **[Paramore Brighter](https://brightercommand.gitbook.io/paramore-brighter-documentation/)**
- **[Azure Service Bus](https://azure.microsoft.com/en-us/services/service-bus/)**
- **[SQL Server](https://www.microsoft.com/en-us/sql-server/)**

---

## ⚙️ **Setup & Installation**

### **Prerequisites**
- **.NET 9 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/9.0)
- **SQL Server** - LocalDB, Express, or full instance
- **Azure Service Bus** - Required for integration events
- **Visual Studio 2022 17.8+** or VS Code with C# extension

### **Database Setup**

#### **1. Clone Repository**
```bash
git clone https://github.com/pregoli/ScratchBankATM
cd ScratchBankATM
```
#### **2. Configure Connection String**
Update appsettings.Development.json in the API project:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ScratchBankATMEventStore;Trusted_Connection=True"
  },
  "AzureServiceBus": {
    "ConnectionString": "your-service-bus-connection-string",
    "Environment": "dev"
  }
}
```

#### **3. Create Database**
```bash
dotnet ef database update --project ScratchBankATM.Infrastructure --startup-project ScratchBankATM.Api
```

#### **4. Verify Setup**
```bash
dotnet build
```

## 🚀 **Running the Application**

### **Solution Structure**
The ScratchBankATM solution contains two main executable projects:

- **ScratchBankATM.Api** - REST API for banking operations
- **ScratchBankATM.Worker** - Background service for processing integration events

### **Option 1: Visual Studio (Recommended)**

#### **Set Multiple Startup Projects**
1. Right-click solution in Visual Studio
2. Select "Set Startup Projects..."
3. Choose "Multiple startup projects"
4. Set both `ScratchBankATM.Api` and `ScratchBankATM.Worker` to **Start**
5. Press **F5** to run both projects

### **Option 2: Command Line**

#### **Terminal 1 - API Server**
```bash
cd ScratchBankATM.Api
dotnet run
```
#### **Terminal 2 - Background Worker**
```bash
cd ScratchBankATM.Worker
dotnet run
```

---



## 🧪 **Testing & Demonstration**

### **HTTP Test Files**

#### **Strategy Comparison Tests**
```http
@baseUrl = https://localhost:7055/api
@contentType = application/json

###############################################
# DIY EVENT SOURCING TESTS scenario
###############################################

### SCENARIO 1: CREATE ACCOUNT & USE QUERY STRATEGIES

### 1.1 Create a Bank Account
# @name createAccount
POST {{baseUrl}}/BankAccounts
Content-Type: {{contentType}}

{
  "accountNumber": "1234567890",
  "ownerName": "John Doe - Event Sourcing Demo",
  "initialBalance": 1000.00
}

### 1.2 Query with Projection Strategy (FAST but Eventually Consistent)
# May return 404 initially - eventual consistency
GET {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/balance?strategy=Projection

### 1.3 Query with EventReplay Strategy (SLOW but Immediately Consistent)
# Always works - rebuilds from events
GET {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/balance?strategy=EventReplay

### 1.4 Query with Snapshot Strategy (BALANCED)
# Fast + Consistent - uses snapshot + recent events
GET {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/balance?strategy=Snapshot

###############################################
### SCENARIO 2: TRANSACTIONS & PROJECTIONS
### Multiple projections from same events
###############################################

### 2.1 Make a Deposit
POST {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/deposit
Content-Type: {{contentType}}

{
  "amount": 250.00,
  "currency": "GBP"
}

### 2.2 Make a Withdrawal
POST {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/withdraw
Content-Type: {{contentType}}

{
  "amount": 100.00,
  "currency": "GBP"
}

### 2.3 Check Balance (should be 1150.00)
GET {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/balance

### 2.4 Check Monthly Cash Flow (NEW PROJECTION!)
# Event Sourcing enables multiple views
GET {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/monthly-cashflow

### 2.5 More Transactions..
POST {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/deposit
Content-Type: {{contentType}}

{
  "amount": 500.00,
  "currency": "GBP"
}

### 2.6 Another Withdrawal
POST {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/withdraw
Content-Type: {{contentType}}

{
  "amount": 75.25,
  "currency": "GBP"
}

### 2.7 Check Updated Cash Flow
# Should show MoneyIn: 750.00, MoneyOut: 175.25
GET {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/monthly-cashflow

###############################################
### SCENARIO 3: AUDIT & HISTORY
### Complete audit trail from Event Sourcing
###############################################

### 3.1 Get Full Transaction History
# All transactions rebuilt from events
GET {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/transactions

### 3.2 Get Audit Log
# ALL events including account creation
GET {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/audit-logs

###############################################
### SCENARIO 4: BUSINESS RULES & DEACTIVATION
### Shows: Domain logic enforcement
###############################################

### 4.1 Try to Overdraw Account (Should Fail)
POST {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/withdraw
Content-Type: {{contentType}}

{
  "amount": 5000.00,
  "currency": "GBP"
}

### 4.2 Deactivate Account
POST {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/deactivate

### 4.3 Try Transaction on Deactivated Account (Should Fail)
POST {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/deposit
Content-Type: {{contentType}}

{
  "amount": 100.00,
  "currency": "GBP"
}

### 4.4 Verify Account is Deactivated
GET {{baseUrl}}/BankAccounts/{{createAccount.response.body.*}}/balance
```
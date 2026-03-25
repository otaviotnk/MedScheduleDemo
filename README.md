# MedSchedule 📅

Um sistema robusto de **agendamento de consultas médicas** construído com arquitetura **Domain-Driven Design (DDD)**, oferecendo gestão avançada de agenda, integração com convênios, bloqueios de horário, confirmação multicanal e fila de espera automática.

## 🎯 Visão Geral

MedSchedule é uma solução enterprise-grade para clínicas e hospitais que necessitam de um sistema confiável para gerenciar consultas médicas, lidar com complexidades de agenda médica e otimizar a utilização de recursos.

### Principais Funcionalidades

- ✅ **Agendamento de Consultas** - Reserva segura de horários com validação de disponibilidade
- 📋 **Gestão de Agenda** - Visualização e controle completo de calendários médicos
- 💳 **Integração com Convênios** - Suporte a múltiplos planos de saúde
- 🚫 **Bloqueios de Horário** - Períodos indisponíveis (férias, pausas, manutenção)
- ✔️ **Confirmação Multicanal** - SMS, Email e notificações push
- ⏳ **Fila de Espera Automática** - Gerenciamento inteligente de cancelamentos
- 🔄 **Gestão de Conflitos** - Resolução automática de duplicações e sobreposições
- ❌ **Cancelamentos** - Políticas configuráveis e notificações

## 🏗️ Arquitetura DDD

O projeto segue os princípios de **Domain-Driven Design**, focando na modelagem do domínio de negócio:

```
MedSchedule/
├── src/
│   ├── MedSchedule.Api/           # Camada de Apresentação (REST API)
│   ├── MedSchedule.Application/   # Camada de Aplicação (Use Cases)
│   ├── MedSchedule.Domain/        # Camada de Domínio (Lógica Core)
│   └── MedSchedule.Infrastructure/ # Camada de Infraestrutura (Persistência)
└── tests/
    └── MedSchedule.Tests/         # Testes automatizados
```

## 💎 O Que Agrega Valor

### 1. **Rich Domain Model**
Entidades e agregados que encapsulam a lógica complexa de domínio, não apenas dados. O modelo de domínio reflete a realidade do negócio médico.

```csharp
// Exemplo: Agregado de Consulta com lógica de negócio
public class Appointment : AggregateRoot
{
    public void Confirm() { /* validações e estado */ }
    public void Cancel() { /* regras de cancelamento */ }
    public bool CanBeRescheduled() { /* lógica de negócio */ }
}
```

### 2. **Value Objects**
Objetos imutáveis que representam conceitos do domínio, garantindo type-safety e validação em tempo de compilação.

```csharp
// Exemplos:
public record MedicalLicense { }
public record TimeSlot { }
public record PatientContact { }
```

### 3. **Anti-Corruption Layer**
Isolamento entre o domínio puro e sistemas externos (convênios, provedores de SMS/Email). Proteção contra mudanças em APIs externas.

```csharp
// Tradução de contratos externos para o domínio
public interface IInsuranceProviderAdapter { }
public interface INotificationGateway { }
```

### 4. **Domain Services**
Operações complexas que envolvem múltiplas entidades/agregados, implementadas como serviços de domínio com lógica de negócio pura.

```csharp
// Exemplos:
public class AppointmentSchedulingService { }
public class WaitingListProcessor { }
public class ConflictResolutionService { }
```

## 🚀 Começando

### Pré-requisitos
- .NET 10+
- Visual Studio 2024+ ou VS Code
- SQL Server (ou banco configurado)

### Instalação

```bash
# Clone o repositório
git clone https://github.com/seu-usuario/MedSchedule.git
cd MedSchedule

# Restaure as dependências
dotnet restore

# Configure o banco de dados
dotnet ef database update

# Execute a API
dotnet run --project src/MedSchedule.Api
```

A API estará disponível em `https://localhost:5001`

## 📚 Estrutura de Pacotes

### MedSchedule.Domain
Contém a lógica de negócio pura:
- Entidades e Agregados
- Value Objects
- Domain Services
- Interfaces (Repositories, Gateways)
- Domain Events

### MedSchedule.Application
Camada de caso de uso:
- Application Services (Use Cases)
- DTOs (Data Transfer Objects)
- Mapeadores (Automapper)
- Handlers de Domain Events

### MedSchedule.Infrastructure
Implementações técnicas:
- Repositories (EF Core)
- Adapters para sistemas externos
- Gateway de notificações
- Configuração de banco de dados

### MedSchedule.Api
Interface com cliente:
- Controllers REST
- Middleware
- Configuration de DI

## 🧪 Testes

```bash
# Execute todos os testes
dotnet test

# Execute com cobertura
dotnet test /p:CollectCoverage=true

# Testes específicos
dotnet test --filter "MethodName=TestAppointmentScheduling"
```

## 🔑 Padrões e Principios

- **DDD** - Domain-Driven Design
- **Clean Architecture** - Separação de responsabilidades
- **SOLID** - S.O.L.I.D principles
- **Repository Pattern** - Abstração de persistência
- **Dependency Injection** - IoC Container
- **Domain Events** - Comunicação entre agregados
- **Value Objects** - Type-safe e imutável

## 📖 Conceitos Chave

### Agregado (Appointment)
Raiz do agregado `Appointment` gerencia toda a lógica de consultas, incluindo:
- Agendamento
- Confirmação
- Cancelamento
- Adiamento
- Resolução de conflitos

### Eventos de Domínio
- `AppointmentScheduled`
- `AppointmentConfirmed`
- `AppointmentCancelled`
- `WaitingListSlotAvailable`

### Serviços de Domínio
- `AppointmentSchedulingService` - Lógica complexa de agendamento
- `WaitingListProcessor` - Processamento automático de fila
- `ConflictResolutionService` - Resolução de conflitos

## 🔐 Camada Anti-Corrupção

Interfaces que isolam o domínio:
- `IInsuranceProviderRepository` - Integração com convênios
- `INotificationGateway` - Envio de SMS/Email
- `ICalendarProvider` - Sincronização de calendários externos

## 📝 Exemplo de Uso

```csharp
// Agendar uma consulta
var request = new ScheduleAppointmentCommand
{
    PatientId = patientId,
    DoctorId = doctorId,
    DesiredDateTime = dateTime,
    InsuranceProvider = "Unimed"
};

var appointment = await appointmentService.ScheduleAsync(request);
```

## 🤝 Contribuindo

Contribuições são bem-vindas! Por favor:

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## 📄 Licença

Este projeto está licenciado sob a MIT License - veja o arquivo [LICENSE](LICENSE) para detalhes.

## 📞 Contato

Para dúvidas ou sugestões sobre o projeto, abra uma issue ou entre em contato.

---

**Desenvolvido com ❤️ usando DDD e .NET 10**

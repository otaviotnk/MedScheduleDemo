# MedSchedule

API de agendamento médico construída com **.NET 10**, **DDD** e **Wolverine** como engine de CQRS e Outbox. O projeto resolve um problema real: clínicas de médio porte não têm sistemas que lidem com conflitos de agenda, convênios e fila de espera num único lugar — sem depender de plataformas de terceiros.

> Developed by [Otavio Rockenbach](https://github.com/otaviotnk)

---

## Por que este projeto existe

A maioria dos projetos de portfólio com DDD aplica os padrões de forma superficial — entidades anêmicas, regras de negócio em services, domain events como decoração. Este projeto inverte isso:

- As **invariantes vivem nos aggregates** — não existe forma de criar um `Appointment` inválido
- **`TimeSlot`** encapsula a regra de sobreposição — nenhum service precisa reimplementar essa lógica
- **`DoctorSchedule`** existe como aggregate separado porque o `Appointment` não tem visibilidade dos outros horários do médico
- **Domain events** são levantados dentro dos aggregates e publicados via **Outbox** — garantia de entrega mesmo se o broker cair

---

## Stack

| Camada | Tecnologia |
|---|---|
| Runtime | .NET 10 |
| CQRS + Outbox | [Wolverine](https://wolverine.netlify.app/) |
| ORM | Entity Framework Core 10 |
| Autenticação | Identity Framework Core 10 |
| Banco de dados | PostgreSQL 16 |
| Documentação | Scalar + OpenAPI |
| Logs | Serilog |
| Testes | xUnit + FluentAssertions + Bogus + NSubstitute |
| Containers | Docker + Docker Compose |

---

## Arquitetura

```
src/
├── MedSchedule.Domain          # Aggregates, Value Objects, Domain Events, interfaces de repositório
├── MedSchedule.Application     # Commands, Queries, Handlers (Wolverine)
├── MedSchedule.Infrastructure  # EF Core, repositórios, configuração do Outbox
└── MedSchedule.Api             # Endpoints (Wolverine.Http), Middleware, Program.cs
```

O Domain não tem nenhuma dependência externa — zero pacotes NuGet, zero referências a EF Core ou qualquer framework. É C# puro, testável sem infraestrutura.

### Bounded Contexts

```
Scheduling     ← Core domain — lógica mais rica, onde o dinheiro está
Identity       ← Supporting domain — pacientes e médicos
Insurance      ← Supporting domain — convênios e cobertura
Waitlist       ← Supporting domain — fila de espera com promoção automática
Notifications  ← Generic subdomain — email/SMS via eventos
```

### Fluxo de agendamento

```
POST /appointments
  → ScheduleAppointmentCommand
    → DoctorSchedule.IsAvailable(timeSlot)     # verifica conflito
    → Appointment.Schedule(...)                 # cria aggregate, valida invariantes
    → DoctorSchedule.ReserveSlot(...)           # reserva atomicamente
    → Outbox (mesmo commit)
      → AppointmentScheduled event
        → Notifications context
        → Waitlist context
```

---

## Decisões arquiteturais

**Wolverine em vez de MediatR**
O Wolverine descobre handlers por convenção — sem interfaces `IRequest<T>` ou decoradores. Mais importante: o suporte nativo a Outbox com PostgreSQL elimina a necessidade de bibliotecas extras como Hangfire ou Quartz para garantir entrega de eventos.

**`DoctorSchedule` como aggregate separado**
O `Appointment` não tem visibilidade dos outros agendamentos do médico. A regra "médico não pode ter dois horários sobrepostos" pertence a quem conhece todos os slots — o `DoctorSchedule`. Colocar essa lógica no `Appointment` seria um erro clássico de modelagem.

**`TimeSlot` como Value Object**
A regra de sobreposição (`OverlapsWith`) vive no Value Object, não num Domain Service. Isso permite testar a lógica de conflito de horário sem nenhum aggregate ou infraestrutura envolvida.

**`BlockedSlots` como JSONB**
A agenda de um médico raramente ultrapassa 20 slots por dia. Uma tabela separada adicionaria complexidade sem benefício real para esse volume. É uma decisão pragmática consciente — não descuido.

**`DomainException` → HTTP 422**
Erros de regra de negócio são esperados e controlados. O middleware `DomainExceptionMiddleware` os converte em `422 Unprocessable Entity` com body no formato Problem Details — sem vazar stack traces, sem tratar como bug o que é fluxo normal.

**Identity em DbContext/Schema Separado**
A infraestrutura de autenticação (ASP.NET Core Identity, usuários, roles e refresh tokens) foi isolada num `IdentityDbContext` autônomo, utilizando um schema próprio (`identity`). Isso blinda o núcleo da aplicação corporativa contra um acoplamento indesejado às tabelas de gerenciamento de usuários do framework, mantendo o banco principal e o `MedScheduleDbContext` focados apenas no domínio. Isso também pavimenta o caminho para a extração do Identity para um serviço independente (SSO) no futuro, se necessário.

---

## Como rodar

**Pré-requisitos:** .NET 10 SDK, Docker Desktop

```bash
# 1. Clone o repositório
git clone https://github.com/otaviotnk/medschedule
cd medschedule

# 2. Sobe o banco
docker-compose up -d

# 3. Aplica as migrations
dotnet ef database update \
  --project src/MedSchedule.Infrastructure \
  --startup-project src/MedSchedule.Api

# 4. Roda a API
dotnet run --project src/MedSchedule.Api
```

Acessa a documentação interativa em `http://localhost:5000/scalar`.

---

## Testes

```bash
dotnet test
```

```
MedSchedule.Tests (26 testes)
├── AppointmentTests   (12) ✓
├── DoctorScheduleTests (5) ✓
└── TimeSlotTests       (9) ✓
```

Os testes cobrem o Domain diretamente — sem mocks de infraestrutura, sem banco em memória. Se as regras de negócio quebram, os testes quebram.

---

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/api/auth/register` | Cria uma nova conta |
| `POST` | `/api/auth/login` | Autentica um usuário e retorna o JWT |
| `POST` | `/api/auth/refresh` | Atualiza o access token expirado |
| `POST` | `/appointments` | Agenda uma consulta |
| `GET` | `/appointments/{id}` | Busca uma consulta |
| `POST` | `/appointments/{id}/confirm` | Confirma uma consulta |
| `POST` | `/appointments/{id}/cancel` | Cancela com motivo |
| `POST` | `/appointments/{id}/reschedule` | Reagenda para novo horário |

---

## Regras de negócio implementadas

- Consulta não pode ser agendada no passado
- Consulta deve ter no mínimo 15 minutos e no máximo 8 horas
- Médico não pode ter dois agendamentos sobrepostos
- Cancelamento com menos de 24h de antecedência é marcado como tardio
- Não é possível cancelar uma consulta já concluída ou com no-show
- Reagendamento para o mesmo horário é rejeitado
- No-show só pode ser registrado após o horário da consulta
- Motivo de cancelamento é validado contra lista fechada de valores
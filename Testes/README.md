# Frellas1

Projeto ASP.NET Core para gerenciamento de eventos e freelancers (API). Sistema completo para conectar empresas a freelancers disponíveis para eventos.

## Como rodar

- Requisitos: .NET SDK (versão compatível), SQL Server, IDE (VS / VS Code).
- No diretório do projeto:
  - dotnet restore
  - dotnet build
  - dotnet run
- A API expõe endpoints em `/api/*` (ver documentação Swagger).
- Connection string configurada em `appsettings.json`.

## Endpoints principais

### Eventos

- POST /api/evento - Cria evento
- GET /api/evento - Lista todos eventos
- GET /api/evento/{id} - Busca evento por id
- PATCH /api/evento/{id} - Atualiza evento
- DELETE /api/evento/{id} - Remove evento
- GET /api/evento/empresa/{id} - Lista eventos de uma empresa

### Freelancers

- POST /api/freelancer - Cadastra freelancer
- GET /api/freelancer/{id} - Busca freelancer
- PATCH /api/freelancer/{id} - Atualiza freelancer
- DELETE /api/freelancer/{id} - Remove freelancer

### Empresas

- POST /api/empresa - Cadastra empresa
- GET /api/empresa/{id} - Busca empresa
- PATCH /api/empresa/{id} - Atualiza empresa
- DELETE /api/empresa/{id} - Remove empresa

### Login

- POST /api/login - Autentica usuário

## Estrutura do projeto

- Controllers/ - Camada de apresentação (API)
- Services/ - Lógica de negócio
- Models/ - Entidades do domínio
- DTOs/ - Objetos de transferência de dados
- Data/ - Contexto do banco de dados
- AutoMappers/ - Configuração do AutoMapper

## Diagrama de classes completo (Mermaid)

> O GitHub rende Mermaid automaticamente. Diagrama baseado em todas as classes reais do projeto.

```mermaid
classDiagram
    direction TB

    %% Controllers
    class EventoController {
        -IEventoService _eventoService
        +CreateEvento(CreateEventoRequest)
        +GetEventoById(int)
        +GetAllEventos()
        +UpdateEvento(int, UpdateEventoRequest)
        +DeleteEvento(int)
        +GetEventosByEmpresaId(int)
    }

    class FreelancerController {
        -IFreelancerService _freelancerService
        +CreateFreelancer(CreateFreelancerRequest)
        +GetFreelancerById(int)
        +GetAllFreelancers()
        +UpdateFreelancer(int, UpdateFreelancerRequest)
        +DeleteFreelancer(int)
    }

    class EmpresaController {
        -IEmpresaService _empresaService
        +CreateEmpresa(CreateEmpresaRequest)
        +GetEmpresaById(int)
        +GetAllEmpresas()
        +UpdateEmpresa(int, UpdateEmpresaRequest)
        +DeleteEmpresa(int)
    }

    class LoginController {
        -ILoginService _loginService
        +Login(LoginRequest)
    }

    class Freelancer_DisponibilidadeController {
        -IFreelancer_DisponibilidadeServices _service
        +CreateDisponibilidade(CreateDisponibilidadeRequest)
        +GetDisponibilidadesByFreelancerId(int)
    }

    class Evento_FreelancerController {
        -IEvento_FreelancerService _service
        +VincularFreelancerEvento(VincularRequest)
        +GetFreelancersByEventoId(int)
    }

    class Evento_FuncaoController {
        -IEvento_FuncaoService _service
        +VincularFuncaoEvento(VincularFuncaoRequest)
        +GetFuncoesByEventoId(int)
    }

    class Freelancer_FuncaoController {
        -IFreelancer_FuncaoService _service
        +VincularFuncaoFreelancer(VincularFuncaoRequest)
        +GetFuncoesByFreelancerId(int)
    }

    class FuncaoController {
        -IFuncaoServices _service
        +CreateFuncao(CreateFuncaoRequest)
        +GetAllFuncoes()
    }

    %% Services Interfaces
    class IEventoService {
        <<interface>>
        +CreateEventoAsync(CreateEventoRequest)
        +GetEventoByIdAsync(int)
        +GetEventosByEmpresaIdAsync(int)
        +GetAllEventosAsync()
        +UpdateEventoAsync(int, UpdateEventoRequest)
        +DeleteEventoAsync(int)
    }

    class IFreelancerService {
        <<interface>>
        +CreateFreelancerAsync(CreateFreelancerRequest)
        +GetFreelancerByIdAsync(int)
        +GetAllFreelancersAsync()
        +UpdateFreelancerAsync(int, UpdateFreelancerRequest)
        +DeleteFreelancerAsync(int)
    }

    class IEmpresaService {
        <<interface>>
        +CreateEmpresaAsync(CreateEmpresaRequest)
        +GetEmpresaByIdAsync(int)
        +GetAllEmpresasAsync()
        +UpdateEmpresaAsync(int, UpdateEmpresaRequest)
        +DeleteEmpresaAsync(int)
    }

    class ILoginService {
        <<interface>>
        +AuthenticateAsync(LoginRequest)
    }

    class IPasswordHashService {
        <<interface>>
        +HashPassword(string)
        +VerifyPassword(string, string)
    }

    class IFreelancer_DisponibilidadeServices {
        <<interface>>
        +CreateDisponibilidadeAsync(CreateDisponibilidadeRequest)
        +GetDisponibilidadesByFreelancerIdAsync(int)
    }

    class IEvento_FreelancerService {
        <<interface>>
        +VincularFreelancerEventoAsync(VincularRequest)
        +GetFreelancersByEventoIdAsync(int)
    }

    class IEvento_FuncaoService {
        <<interface>>
        +VincularFuncaoEventoAsync(VincularFuncaoRequest)
        +GetFuncoesByEventoIdAsync(int)
    }

    class IFreelancer_FuncaoService {
        <<interface>>
        +VincularFuncaoFreelancerAsync(VincularFuncaoRequest)
        +GetFuncoesByFreelancerIdAsync(int)
    }

    class IFuncaoServices {
        <<interface>>
        +CreateFuncaoAsync(CreateFuncaoRequest)
        +GetAllFuncoesAsync()
    }

    %% Services Implementation
    class EventoService {
        -AppDBContext _context
        +CreateEventoAsync(CreateEventoRequest)
        +GetEventoByIdAsync(int)
        +GetEventosByEmpresaIdAsync(int)
        +GetAllEventosAsync()
        +UpdateEventoAsync(int, UpdateEventoRequest)
        +DeleteEventoAsync(int)
    }

    class FreelancerService {
        -AppDBContext _context
        -IPasswordHashService _passwordHashService
    }

    class EmpresaService {
        -AppDBContext _context
        -IPasswordHashService _passwordHashService
    }

    class LoginService {
        -AppDBContext _context
        -IPasswordHashService _passwordHashService
    }

    class PasswordHashService {
        +HashPassword(string)
        +VerifyPassword(string, string)
    }

    class Freelancer_DisponibilidadeServices {
        -AppDBContext _context
    }

    class Evento_FreelancerService {
        -AppDBContext _context
    }

    class Evento_FuncaoService {
        -AppDBContext _context
    }

    class Freelancer_FuncaoService {
        -AppDBContext _context
    }

    class FuncaoServices {
        -AppDBContext _context
    }

    %% Data Layer
    class AppDBContext {
        +DbSet~Evento~ Eventos
        +DbSet~Empresa~ Empresas
        +DbSet~Freelancer~ Freelancers
        +DbSet~Funcao~ Funcoes
        +DbSet~Freelancer_Disponibilidade~ Freelancer_Disponibilidades
        +DbSet~Evento_Freelancer~ Evento_Freelancers
        +DbSet~Evento_Funcao~ Evento_Funcoes
        +DbSet~Freelancer_Funcao~ Freelancer_Funcoes
        +OnModelCreating(ModelBuilder)
    }

    %% Models
    class Evento {
        +int id_evento
        +int id_empresa
        +string nome_evento
        +string descricao_evento
        +string responsavel_nome
        +string responsavel_tel
        +string responsavel_email
        +decimal valor_total
        +DateTime data_evento
        +TimeSpan hora_inicio
        +TimeSpan hora_fim
        +int status
        +string cidade
        +string estado
        +decimal valor
        +Empresa empresa
        +ICollection~Evento_Freelancer~ evento_Freelancers
        +ICollection~Evento_Funcao~ evento_Funcoes
    }

    class Empresa {
        +int id_empresa
        +string nome_fantasia
        +string razao_social
        +string cnpj
        +string email
        +string senha
        +string telefone
        +string endereco
        +string cidade
        +string estado
        +string cep
        +ICollection~Evento~ eventos
    }

    class Freelancer {
        +int id_freelancer
        +string nome
        +string cpf
        +string email
        +string senha
        +string telefone
        +DateTime data_nascimento
        +string endereco
        +string cidade
        +string estado
        +string cep
        +string? foto_perfil
        +ICollection~Freelancer_Disponibilidade~ disponibilidades
        +ICollection~Evento_Freelancer~ evento_Freelancers
        +ICollection~Freelancer_Funcao~ freelancer_Funcoes
    }

    class Funcao {
        +int id_funcao
        +string nome_funcao
        +string descricao
        +ICollection~Evento_Funcao~ evento_Funcoes
        +ICollection~Freelancer_Funcao~ freelancer_Funcoes
    }

    class Freelancer_Disponibilidade {
        +int id_disponibilidade
        +int id_freelancer
        +DateTime data_disponivel
        +TimeSpan hora_inicio
        +TimeSpan hora_fim
        +Freelancer freelancer
    }

    class Evento_Freelancer {
        +int id_evento_freelancer
        +int id_evento
        +int id_freelancer
        +int status_confirmacao
        +decimal valor_pago
        +Evento evento
        +Freelancer freelancer
    }

    class Evento_Funcao {
        +int id_evento_funcao
        +int id_evento
        +int id_funcao
        +int quantidade_necessaria
        +Evento evento
        +Funcao funcao
    }

    class Freelancer_Funcao {
        +int id_freelancer_funcao
        +int id_freelancer
        +int id_funcao
        +int nivel_experiencia
        +Freelancer freelancer
        +Funcao funcao
    }

    %% Relationships - Controllers to Services
    EventoController --> IEventoService
    FreelancerController --> IFreelancerService
    EmpresaController --> IEmpresaService
    LoginController --> ILoginService
    Freelancer_DisponibilidadeController --> IFreelancer_DisponibilidadeServices
    Evento_FreelancerController --> IEvento_FreelancerService
    Evento_FuncaoController --> IEvento_FuncaoService
    Freelancer_FuncaoController --> IFreelancer_FuncaoService
    FuncaoController --> IFuncaoServices

    %% Services Implementation
    EventoService ..|> IEventoService
    FreelancerService ..|> IFreelancerService
    EmpresaService ..|> IEmpresaService
    LoginService ..|> ILoginService
    PasswordHashService ..|> IPasswordHashService
    Freelancer_DisponibilidadeServices ..|> IFreelancer_DisponibilidadeServices
    Evento_FreelancerService ..|> IEvento_FreelancerService
    Evento_FuncaoService ..|> IEvento_FuncaoService
    Freelancer_FuncaoService ..|> IFreelancer_FuncaoService
    FuncaoServices ..|> IFuncaoServices

    %% Services to Context
    EventoService --> AppDBContext
    FreelancerService --> AppDBContext
    EmpresaService --> AppDBContext
    LoginService --> AppDBContext
    Freelancer_DisponibilidadeServices --> AppDBContext
    Evento_FreelancerService --> AppDBContext
    Evento_FuncaoService --> AppDBContext
    Freelancer_FuncaoService --> AppDBContext
    FuncaoServices --> AppDBContext

    %% Services Dependencies
    FreelancerService --> IPasswordHashService
    EmpresaService --> IPasswordHashService
    LoginService --> IPasswordHashService

    %% Context to Models
    AppDBContext --> Evento
    AppDBContext --> Empresa
    AppDBContext --> Freelancer
    AppDBContext --> Funcao
    AppDBContext --> Freelancer_Disponibilidade
    AppDBContext --> Evento_Freelancer
    AppDBContext --> Evento_Funcao
    AppDBContext --> Freelancer_Funcao

    %% Model Relationships
    Evento --> Empresa
    Evento --> Evento_Freelancer
    Evento --> Evento_Funcao
    Freelancer --> Freelancer_Disponibilidade
    Freelancer --> Evento_Freelancer
    Freelancer --> Freelancer_Funcao
    Funcao --> Evento_Funcao
    Funcao --> Freelancer_Funcao
    Evento_Freelancer --> Evento
    Evento_Freelancer --> Freelancer
    Evento_Funcao --> Evento
    Evento_Funcao --> Funcao
    Freelancer_Funcao --> Freelancer
    Freelancer_Funcao --> Funcao
    Freelancer_Disponibilidade --> Freelancer
```

## Notas técnicas

- **Padrão arquitetural**: Controller → Service → DbContext (Clean Architecture simplificado).
- **ORM**: Entity Framework Core via `AppDBContext`.
- **Segurança**: Senhas hasheadas com `IPasswordHashService`.
- **DTOs**: Separação clara entre entrada (Request), saída (Response) e entidade (Model).
- **AutoMapper**: Mapeamento automático entre DTOs e Models.
- **CORS**: Configurado para frontend (`http://127.0.0.1:5500`).
- **Swagger**: Documentação automática da API disponível em `/swagger`.

## Funcionalidades principais

1. **Gestão de Eventos**: CRUD completo de eventos por empresas
2. **Gestão de Freelancers**: Cadastro e perfil de freelancers
3. **Gestão de Empresas**: Cadastro e perfil de empresas
4. **Disponibilidades**: Freelancers informam quando estão disponíveis
5. **Funções**: Catálogo de funções/habilidades
6. **Vinculações**:
   - Freelancers a Eventos (com status e valor)
   - Funções a Eventos (com quantidade necessária)
   - Funções a Freelancers (com nível de experiência)
7. **Autenticação**: Login para Freelancers e Empresas

## Próximos passos sugeridos

- Implementar JWT para autenticação segura
- Adicionar validação com FluentValidation nos DTOs
- Implementar paginação e filtros nas listagens
- Adicionar upload real de fotos de perfil
- Criar sistema de notificações
- Implementar avaliações/reviews
- Adicionar testes unitários e de integração
- Configurar CI/CD

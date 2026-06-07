# AppMonitoring

Aplicativo Windows Forms (.NET 6.0) para monitoramento de bancos MySQL e APIs, com execução de backups agendados e suporte a serviço Windows.

## Funcionalidades 

### Gerenciamento de Configurações (CRUD)
- Cadastro de múltiplas configurações de banco MySQL + API
- Cada configuração possui: Nome, Connection String, URL da API, Caminho de Backup individual
- Editor modal com validação de nome obrigatório
- Pasta global de backup — se o campo individual estiver vazio, usa a pasta global
- Opção de limpar caminhos individuais e usar apenas a pasta global

### Verificação de Conexões
- Teste de conexão MySQL individual (botão "Testar BD" na grid)
- Teste de API HTTP individual (botão "Testar API" na grid)
- "Verificar Tudo" — testa todas as conexões em lote com status visual (OK/Falha)
- Status coloridos na grid: verde (OK), vermelho (Falha), laranja (processando)
- Execução automática no startup do app

### Backup de Bancos MySQL
- Backup individual por botão na grid
- "Backup Tudo" — backup de todas as configurações em lote
- Usa **MySqlBackup.NET** para exportar:
  - Estrutura das tabelas
  - Dados (INSERT)
  - Views
  - Comando DROP TABLE
- Nome do arquivo: `{Nome}_{dd_MM_yyyy_HHmmss}.sql`
- Cria diretório de destino automaticamente se não existir

### Agendamento de Backups
- Agendamento por **intervalo de minutos** (1 a 1440 minutos = 24h)
- Ativar/desativar o agendamento
- Executa tanto no modo UI (Windows Forms) quanto no modo serviço Windows
- Verificação a cada 30 segundos
- Persiste a última execução no SQLite

### Notificações no Tray
- Popup customizado (KryptonForm) no canto inferior direito da tela
- Cores por tipo:
  - **Verde**: sucesso (backup concluído, verificação OK)
  - **Laranja**: aviso (falhas de conexão)
  - **Vermelho**: erro (falhas no scheduler)
- Efeito fade-in/fade-out
- Clique na notificação abre o app
- Botão "X" para fechar
- Opção de notificar ou não sucessos (configurável)

### Bandeja do Sistema (System Tray)
- Ícone customizado gerado programaticamente (círculo azul com "M" + check verde)
- Duplo clique no ícone abre o app
- Menu: "Abrir AppMonitoring" e "Sair"
- Minimizar para bandeja ao fechar/minimizar (configurável)
- Minimiza automaticamente no startup se configurado

### Serviço Windows
- Instalar/desinstalar pelo botão "Serviço" na interface
- Também via linha de comando: `--install`, `--uninstall`, `--service`
- Nome do serviço: `AppMonitorSvc`
- Inicia automaticamente com o Windows (start=auto)
- Executa backups agendados em background mesmo sem interface gráfica
- Detecção automática de serviço instalado (menu dinâmico)

### Configurações do App (Settings)
- Pasta global de backup
- Notificar sucesso no tray (sim/não)
- Abrir o app em tela cheia
- Minimizar para bandeja ao fechar/minimizar
- Iniciar o app junto com o Windows (via registro em `HKCU\...\Run`)
- Todas as configurações salvas no SQLite

### Banco de Dados SQLite
- Criação automática do banco `config.db` na pasta do executável
- Tabelas: `Configurations` (configurações) e `Settings` (chave/valor)
- Migração automática dos dados legados do `Properties.Settings`
- Persistência de schedule, preferências de janela e configurações diversas

### Ícone do Aplicativo
- Gerado programaticamente (sem arquivo de recurso)
- Fundo azul gradiente com letra "M" branca
- Sinal de check verde no canto indicando monitoramento ativo

## Arquitetura

### Tecnologias
- **.NET 6.0** (Windows Forms)
- **Krypton Toolkit** — Componentes visuais modernos
- **Microsoft.Data.Sqlite** — Banco de dados local
- **MySql.Data** + **MySqlBackup.NET** — Conexão e backup MySQL
- **Microsoft.Extensions.Hosting** — Serviço Windows com BackgroundService

### Estrutura do Projeto

```
AppMonitoring/
├── FrmMain.cs              — Formulário principal
├── FrmMain.Designer.cs     — Layout do formulário principal
├── FrmSettings.cs          — Configurações do app
├── FrmSettings.Designer.cs
├── FrmScheduler.cs         — Agendamento de backups
├── FrmScheduler.Designer.cs
├── FrmConfigEditor.cs      — Editor de configurações (CRUD)
├── FrmConfigEditor.Designer.cs
├── Notify.cs               — Notificação popup customizada
├── Notify.Designer.cs
├── Program.cs              — Entry point (UI/Serviço/Install)
├── AppMonitoring.csproj
├── Data/
│   └── ConfigRepository.cs — Repositório SQLite (CRUD + Settings)
├── Models/
│   ├── ConfigEntry.cs      — Modelo de configuração
│   └── ScheduleConfig.cs   — Modelo de agendamento
├── Services/
│   ├── BackupSchedulerService.cs  — BackgroundService do agendamento
│   └── WindowsServiceHost.cs     — Instalação/gerenciamento do serviço
└── Properties/
    └── Settings.Designer.cs  — Settings legados (migrados para SQLite)
```

## Como Executar

### Modo Interface Gráfica
```bash
AppMonitoring.exe
```

### Modo Serviço Windows
```bash
# Instalar (requer Admin)
AppMonitoring.exe --install

# Desinstalar (requer Admin)
AppMonitoring.exe --uninstall

# Executar como serviço (chamado pelo Windows)
AppMonitoring.exe --service
```

### Build
```bash
dotnet build
```

> **Nota:** Se o serviço Windows estiver rodando, pare-o antes do build pois ele bloqueia o .exe.

## Requisitos
- Windows 10/11
- .NET 6.0 Runtime
- MySQL (para conexão e backup)
- Privilégios de administrador (apenas para instalar/remover o serviço Windows)

## Pacotes NuGet
- `Krypton.Toolkit` 80.23.11.318
- `Microsoft.Data.Sqlite` 8.0.0
- `MySql.Data` 8.3.0
- `MySqlBackup.NET` 2.3.8
- `Microsoft.Extensions.Hosting` 7.0.1
- `Microsoft.Extensions.Hosting.WindowsServices` 7.0.1
- `System.ServiceProcess.ServiceController` 7.0.1

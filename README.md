# ApiDBMonitoring

Aplicativo Windows Forms (.NET 6.0) para monitoramento de bancos MySQL e APIs, com execução de backups agendados e suporte a serviço Windows.

## Funcionalidades

### Gerenciamento de Configurações (CRUD)
- Cadastro de múltiplas configurações de banco MySQL + API
- Cada configuração possui: Nome, Connection String, URL da API, Caminho de Backup individual
- Editor modal com validação de nome obrigatório
- Pasta global de backup — se o campo individual estiver vazio, usa a pasta global
- Opção de limpar caminhos individuais e usar apenas a pasta global

### Interface com Cards
- Layout moderno com **cards** (2 por linha, barra de rolagem)
- Cada card exibe: nome (header azul), connection string, URL da API, caminho de backup
- Status BD e API com cores: cinza (pendente), laranja (processando), verde (OK), vermelho (Falha)
- Botões no card: **Testar BD**, **Testar API**, **Backup**, **Editar**, **Excluir**
- Cards com borda cinza — destaque azul ao selecionar

### Verificação de Conexões
- Teste de conexão MySQL individual (botão no card)
- Teste de API HTTP individual (botão no card)
- **Verificar Tudo** — testa todas as conexões em lote com status visual
- Execução automática no startup do app

### Backup de Bancos MySQL
- Backup individual por botão no card
- **Backup Tudo** — backup de todas as configurações em lote
- Diagnóstico detalhado: informa quais configs estão sem Connection String ou sem caminho
- Usa **MySqlBackup.NET** para exportar:
  - Estrutura das tabelas + DROP TABLE
  - Dados (INSERT)
  - Views
- Nome do arquivo: `{Nome}_{dd_MM_yyyy_HHmmss}.sql`
- Cria diretório de destino automaticamente se não existir

### Agendamento Separado (Análise e Backup)
- **Análise (BD + API)** — intervalo independente em minutos (1 a 1440)
- **Backup** — intervalo independente em minutos (1 a 1440)
- Ativar/desativar cada um separadamente
- Executa tanto no modo UI quanto no modo serviço Windows
- Verificação a cada 30 segundos
- Persiste a última execução no SQLite

### Notificações Visuais (Tray Popup)
- Popup customizado no canto inferior direito da tela
- Cores por tipo:
  - **Verde**: sucesso (backup concluído, verificação OK)
  - **Laranja**: aviso (falhas de conexão BD/API)
  - **Vermelho**: erro (falhas no scheduler)
- Efeito fade-in/fade-out
- Clique na notificação abre o app
- Botão "X" para fechar (não fecha sozinho)
- Opção de notificar ou não sucessos (configurável)

### Bandeja do Sistema (System Tray)
- Ícone customizado (cilindro de banco de dados + selo OK verde)
- Duplo clique no ícone abre o app
- Menu: "Abrir ApiDBMonitoring" e "Sair"
- Minimizar para bandeja ao fechar/minimizar (configurável, **desativado por padrão**)

### Serviço Windows
- Instalar/desinstalar pelo botão "Serviço" na interface
- Também via linha de comando: `--install`, `--uninstall`, `--service`
- Nome do serviço: `ApiDBMonitorSvc`
- Inicia automaticamente com o Windows (`start=auto`)
- Executa análises e backups agendados em background
- Menu dinâmico conforme serviço instalado/não instalado

### Configurações do App (Settings)
- Pasta global de backup
- Notificar sucesso no tray (sim/não)
- Abrir o app em tela cheia
- Minimizar para bandeja ao fechar/minimizar
- Iniciar o app junto com o Windows (via registro `HKCU\...\Run`)
- Todas as configurações salvas no SQLite

### Banco de Dados SQLite
- Criação automática do banco `config.db` na pasta do executável
- Tabelas: `Configurations` (configurações) e `Settings` (chave/valor)
- **Inicia vazio** — cadastre as configurações manualmente pelo botão "Novo"
- Persistência de schedules, preferências de janela e configurações diversas

### Ícone do Aplicativo
- Gerado programaticamente (sem arquivo de recurso)
- Fundo azul escuro arredondado com cilindro de banco de dados em azul claro
- Selo "OK" verde no canto indicando monitoramento ativo

## Arquitetura

### Tecnologias
- **.NET 6.0** (Windows Forms)
- **Krypton Toolkit** — Componentes visuais modernos
- **Microsoft.Data.Sqlite** — Banco de dados local
- **MySql.Data** + **MySqlBackup.NET** — Conexão e backup MySQL
- **Microsoft.Extensions.Hosting** — Serviço Windows com BackgroundService

### Estrutura do Projeto

```
ApiDBMonitoring/
├── FrmMain.cs              — Formulário principal (cards)
├── FrmMain.Designer.cs     — Layout do formulário principal
├── FrmSettings.cs          — Configurações do app
├── FrmSettings.Designer.cs
├── FrmScheduler.cs         — Agendamento (Análise + Backup)
├── FrmScheduler.Designer.cs
├── FrmConfigEditor.cs      — Editor de configurações (CRUD)
├── FrmConfigEditor.Designer.cs
├── Notify.cs               — Notificação popup customizada
├── Notify.Designer.cs
├── Program.cs              — Entry point (UI / Serviço / Install)
├── ApiDBMonitoring.csproj
├── Data/
│   └── ConfigRepository.cs — Repositório SQLite (CRUD + Settings)
├── Models/
│   ├── ConfigEntry.cs      — Modelo de configuração
│   └── ScheduleConfig.cs   — Modelo de agendamento
├── Services/
│   ├── BackupSchedulerService.cs  — BackgroundService (análise + backup)
│   └── WindowsServiceHost.cs     — Instalação/gerenciamento do serviço
└── Properties/
    └── Settings.Designer.cs  — Settings legados (não mais usados)
```

## Como Executar

### Modo Interface Gráfica
```bash
ApiDBMonitoring.exe
```

### Modo Serviço Windows
```bash
# Instalar (requer Admin)
ApiDBMonitoring.exe --install

# Desinstalar (requer Admin)
ApiDBMonitoring.exe --uninstall

# Executar como serviço (chamado pelo Windows)
ApiDBMonitoring.exe --service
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

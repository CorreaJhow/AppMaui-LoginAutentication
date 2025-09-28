# AppMaui-LoginAutentication

## 🇧🇷 

### Sobre
Este é um **projeto didático**, criado a partir de um curso online, que estou fazendo como parte dos meus estudos, pois tenho muito interesse em desenvolver apps mobile no futuro.  
O propósito é entender e praticar como funciona um sistema de validação de login usando **.NET MAUI**.

### O que é
O app demonstra um sistema simples de autenticação de usuário.  
Possui telas de login, validação básica de dados e uma tela protegida acessível somente se o usuário estiver autenticado.

### Estrutura do projeto
Aqui estão os arquivos/pastas principais:

| Arquivo/Pasta | Função |
|---------------|--------|
| `Login.xaml` / `Login.xaml.cs` | Tela de login, onde o usuário insere credenciais. |
| `Protegida.xaml` / `Protegida.xaml.cs` | Tela que só deve ser acessada após login bem-sucedido. |
| `MainPage.xaml` / `MainPage.xaml.cs` | Página principal (ou página inicial) do app. |
| `DadosUsuario.cs` | Modelo / classe para armazenar informações do usuário autenticado. |
| `AppShell.xaml` | Definições de navegação / estrutura de paginação. |
| `MauiProgram.cs` | Configurações de inicialização do app MAUI. |
| `.csproj`, `.sln` | Arquivos de solução e projeto .NET. |

### Tecnologias
- .NET MAUI  
- C#  
- XAML  

### Como executar
1. Tenha instalado o ambiente **.NET MAUI** (SDK, ferramentas compatíveis com seu sistema operacional).  
2. Clone este repositório: git clone https://github.com/CorreaJhow/AppMaui-LoginAutentication.git
3. Abra a solução no Visual Studio com suporte a MAUI (Windows, Mac ou ambiente configurado).
4. Compile e execute no emulador ou dispositivo real.
5. Na tela de login, insira algum nome de usuário e senha (não há integração com backend real neste projeto didático) e vá para a página protegida.

---

## 🇬🇧 English (Simple)

### About
This is a **teaching project**, built from an online course, that I’m doing as part of my studies because I'm very interested in building mobile apps in the future.  
The aim is to learn and practice how a login validation system works using **.NET MAUI**.

### What it is
The app shows a simple user authentication system.  
It has login screens, basic data validation, and a protected screen that is only accessible if the user is authenticated.

### Project structure
Here are the main files/folders:

| File/Folder | Purpose |
|-------------|---------|
| `Login.xaml` / `Login.xaml.cs` | Login screen, where user enters credentials. |
| `Protegida.xaml` / `Protegida.xaml.cs` | Protected screen only accessible after successful login. |
| `MainPage.xaml` / `MainPage.xaml.cs` | Main or home page of the app. |
| `DadosUsuario.cs` | Model / class to store authenticated user info. |
| `AppShell.xaml` | Defines navigation or app shell structure. |
| `MauiProgram.cs` | App startup / initialization settings. |
| `.csproj`, `.sln` | .NET project and solution files. |

### Technologies
- .NET MAUI  
- C#  
- XAML  

### How to run
1. Have **.NET MAUI** environment installed (SDK, tools compatible with your OS).  
2. Clone this repository:  git clone https://github.com/CorreaJhow/AppMaui-LoginAutentication.git
3. Open the solution in Visual Studio with MAUI support (Windows, macOS or other supported setup).
4. Build and run on an emulator or real device.
5. On the login screen, enter some username and password (there is no real backend in this teaching project) and navigate to the protected page.

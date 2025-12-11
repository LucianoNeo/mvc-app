# MvcApp (exemplo .NET Framework 4.7.1)

Aplicação de exemplo ASP.NET MVC com 3 rotas/páginas:

- `/` -> Home/Index
- `/store` -> Products/Index (rota personalizada)
- `/contato` -> Contact/Index (rota personalizada)

Como abrir e executar (Visual Studio):

- Abra a solução `MvcApp.sln` no Visual Studio (2017 ou superior).
- Restaure os pacotes NuGet:
	- Pelo Visual Studio: clique com o botão direito na solução -> `Restore NuGet Packages`.
	- Ou, usando `nuget.exe` no PowerShell:
+
```powershell
nuget restore "c:\Users\Neo\Documents\Testes\mvc-app\MvcApp.sln"
```
+
- Compile (`Build` -> `Build Solution`) e execute (F5). O Visual Studio iniciará o IIS Express por padrão.

Como executar sem Visual Studio (opções):

- Usando um servidor IIS local: crie um aplicativo apontando para a pasta `MvcApp` e garanta que o Application Pool use .NET CLR v4.0.
- Não use `dotnet run` — este projeto é targeting .NET Framework 4.7.1 (não é .NET Core).

Arquivos importantes:

- `Global.asax` — registra rotas em `App_Start/RouteConfig.cs`.
- `App_Start/RouteConfig.cs` — define as 3 rotas (padrão, `/store`, `/contato`).
- `Controllers\` — controllers de exemplo (`HomeController`, `ProductsController`, `ContactController`).
- `Views\` — views e `_Layout.cshtml`.

Packages / dependências:

- O projeto usa `packages.config` com pacotes NuGet clássicos (MVC 5.x, Razor 3.x). O Visual Studio restaurará a pasta `packages` automaticamente.

Notas e próximas opções:

- Se preferir, posso converter o `.csproj` para o formato SDK-style e migrar para `PackageReference`.
- Posso também adicionar um `.gitignore` recomendado para projetos Visual Studio.

Problemas conhecidos:

- Se faltar o `nuget.exe`, baixe-o de https://www.nuget.org/ e coloque-o no `PATH` ou use o gerenciador de pacotes do Visual Studio.

Contato:

Se quiser que eu faça a conversão para `PackageReference` ou adicione `.gitignore`, responda com a opção desejada.

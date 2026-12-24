# Windows Cleaner

Primeira etapa da suíte Windows Cleaner, em C# / .NET 10 / WPF.

## O que já funciona nesta etapa
- Interface escura com navegação.
- Dashboard com espaço livre na unidade do Windows.
- Cleaner: análise de arquivos com mais de 1 dia na pasta temporária do usuário e exclusão somente após confirmação.
- System Monitor: lista até 100 processos e memória aproximada.
- Settings: informações locais do aplicativo.

## Requisitos de desenvolvimento
- Windows 10/11 x64
- .NET 10 SDK
- Visual Studio 2022 com workload de desenvolvimento desktop .NET, ou CLI dotnet

## Publicar como executável único
No diretório da solução:
```powershell
dotnet publish src/WindowsCleaner.App/WindowsCleaner.App.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```
O executável publicado ficará em `src/WindowsCleaner.App/bin/Release/net10.0-windows/win-x64/publish/`.

## Segurança
A limpeza é limitada aos arquivos diretamente dentro da pasta temporária do usuário, com mais de 1 dia. Pastas internas não são percorridas. Arquivos bloqueados são ignorados.

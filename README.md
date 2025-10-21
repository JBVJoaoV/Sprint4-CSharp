# XP Smart Advisor - API (ASP.NET Core)

## Requisitos
- .NET 7 SDK (ou .NET 6)
- SQLite (não obrigatório, o arquivo será criado automaticamente)
- (Opcional) Docker

## Rodando localmente
1. Abra o terminal na pasta do projeto.
2. Restaurar e executar:
   ```bash
   dotnet restore
   dotnet run
   ```
3. A API iniciará em `https://localhost:5001` (ou a porta que o Kestrel usar).
4. Swagger disponível em `https://localhost:5001/swagger`.

## Endpoints principais
- `GET /api/users` - listar usuários
- `POST /api/users` - criar usuário (JSON: name, email, profile)
- `GET /api/investments` - listar investimentos
- `GET /api/investments/by-risk?risk=Low|Medium|High` - filtro por risco
- `GET /api/investments/search?term=acao` - pesquisa por termo (LINQ)
- `POST /api/recommendations/{userId}` - gerar recomendação para usuário (usa perfil e external API)
- `GET /api/recommendations/user/{userId}` - ver recomendações do usuário

## Publicação em Cloud
- Para Azure App Service:
  - `dotnet publish -c Release`
  - Deployar conteúdo da pasta `bin/Release/net7.0/publish` para o App Service.
- Em Docker:
  - `docker build -t xpsmartadvisor:latest .`
  - `docker run -p 8080:80 xpsmartadvisor:latest`

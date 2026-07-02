Usar URL: https://spiffy-code-gen-flow.base44.app para criar entidades,maps , repositorys e Controllers


🚀 1. CRIAR MIGRATION
dotnet ef migrations add NomeDaMigration --project GCRACHAS.Data --startup-project GCRACHAS.Api

Exemplo:

dotnet ef migrations add CreateInitialTables --project GCRACHAS.Data --startup-project GCRACHAS.Api
🚀 2. ATUALIZAR BANCO (APLICAR MIGRATION)
dotnet ef database update --project GCRACHAS.Data --startup-project GCRACHAS.Api
🚀 3. ATUALIZAR MIGRATION (ALTERAÇÃO)

👉 Você não “edita migration aplicada”. O correto é:

dotnet ef migrations add AlteracaoTabelaX --project GCRACHAS.Data --startup-project GCRACHAS.Api

Depois:

dotnet ef database update --project GCRACHAS.Data --startup-project GCRACHAS.Api
🚀 4. REMOVER ÚLTIMA MIGRATION (AINDA NÃO APLICADA)
dotnet ef migrations remove --project GCRACHAS.Data --startup-project GCRACHAS.Api
🚀 5. VOLTAR BANCO PARA ZERO (REMOVER TODAS MIGRATIONS APLICADAS)
dotnet ef database update 0 --project GCRACHAS.Data --startup-project GCRACHAS.Api

👉 Isso:

desfaz todas migrations
limpa o banco (estrutura volta ao zero)
🚀 6. APAGAR BANCO INTEIRO (FORÇADO)
dotnet ef database drop --force --project GCRACHAS.Data --startup-project GCRACHAS.Api
🚀 7. RECRIAR TUDO DO ZERO (FLUXO COMPLETO LIMPO)
1. Apaga banco
dotnet ef database drop --force --project GCRACHAS.Data --startup-project GCRACHAS.Api
2. Remove migrations (uma por vez ou manualmente apagar pasta Migrations)
dotnet ef migrations remove --project GCRACHAS.Data --startup-project GCRACHAS.Api

(repetir até limpar tudo)

3. Criar nova migration inicial
dotnet ef migrations add InitialCreate --project GCRACHAS.Data --startup-project GCRACHAS.Api
4. Aplicar no banco
dotnet ef database update --project GCRACHAS.Data --startup-project GCRACHAS.Api

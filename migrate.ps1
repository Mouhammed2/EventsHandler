Write-Host "=== Migration PostgreSQL ===" -ForegroundColor Green

# 1. Ajouter le PATH pour dotnet-ef
$env:Path += ";C:\Users\ahmed\.dotnet\tools"

# 2. Démarrer PostgreSQL
Write-Host "Démarrage de PostgreSQL..." -ForegroundColor Yellow
docker-compose -f docker-compose.dev.yml up -d

# 3. Attendre que PostgreSQL soit prêt
Write-Host "Attente de PostgreSQL..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

# 4. Tester la connexion
Write-Host "Test de connexion..." -ForegroundColor Yellow
docker exec -it eventhandler-db-dev psql -U eventuser -d EventhandlerDb -c "SELECT 'PostgreSQL est prêt!' as Status;"

# 5. Nettoyer les anciennes migrations
if (Test-Path "Migrations") {
    Write-Host "Suppression des anciennes migrations..." -ForegroundColor Yellow
    Remove-Item -Recurse -Force Migrations -ErrorAction SilentlyContinue
}

# 6. Créer la migration
Write-Host "Création de la migration..." -ForegroundColor Yellow
dotnet ef migrations add InitialCreate

# 7. Appliquer la migration
Write-Host "Application de la migration..." -ForegroundColor Yellow
dotnet ef database update

# 8. Vérifier
Write-Host "Vérification..." -ForegroundColor Yellow
docker exec -it eventhandler-db-dev psql -U eventuser -d EventhandlerDb -c "\dt"

Write-Host "Migration terminée avec succès!" -ForegroundColor Green
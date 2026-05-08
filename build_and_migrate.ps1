Set-Location "c:\Users\Osamah\Desktop\new\PharmacySystem.Web"
dotnet build
if ($LASTEXITCODE -eq 0) {
    dotnet ef migrations add AddInteractiveFeatures --project "c:\Users\Osamah\Desktop\new\PharmacySystem.Infrastructure" --startup-project "c:\Users\Osamah\Desktop\new\PharmacySystem.Web" --context PharmacyDbContext
    dotnet ef database update --project "c:\Users\Osamah\Desktop\new\PharmacySystem.Infrastructure" --startup-project "c:\Users\Osamah\Desktop\new\PharmacySystem.Web" --context PharmacyDbContext
}

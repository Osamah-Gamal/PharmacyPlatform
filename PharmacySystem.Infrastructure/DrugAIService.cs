using System.Text.RegularExpressions;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;

namespace PharmacySystem.Infrastructure.Services;

public class DrugAIService : IDrugAIService
{
    private readonly IUnitOfWork _unitOfWork;

    public DrugAIService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    private static bool ContainsKeywordAsWholeWord(string text, string keyword)
    {
        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(keyword)) return false;

        var pattern = $@"(?<!\p{{L}}){Regex.Escape(keyword.Trim())}(?!\p{{L}})";
        return Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    public async Task<bool> IsDrugForbiddenAsync(string? tradeName, string? tradeNameAr, string? scientificName, string? scientificNameAr, List<string>? ingredients = null)
    {
        var forbidden = await _unitOfWork.ForbiddenIngredients.GetAllAsync();
        var prohibited = await _unitOfWork.ProhibitedDrugs.GetAllAsync();

        // Collect all distinct, non-empty names/ingredients to check
        var namesToCheck = new List<string?> { tradeName, tradeNameAr, scientificName, scientificNameAr };
        if (ingredients != null) namesToCheck.AddRange(ingredients);

        var finalNames = namesToCheck
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Select(n => n!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (!finalNames.Any()) return false;

        // 1. Check against Prohibited Drugs (Full Matches)
        foreach (var p in prohibited)
        {
            foreach (var n in finalNames)
            {
                if (n.Equals(p.NameAr, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrEmpty(p.ScientificNameAr) && n.Equals(p.ScientificNameAr, StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }
            }
        }

        // 2. Check against Forbidden Ingredients using whole-word matching to avoid false positives
        foreach (var fi in forbidden)
        {
            foreach (var n in finalNames)
            {
                if (!string.IsNullOrEmpty(fi.IngredientName) && ContainsKeywordAsWholeWord(n, fi.IngredientName))
                    return true;

                if (!string.IsNullOrEmpty(fi.IngredientNameAr) && ContainsKeywordAsWholeWord(n, fi.IngredientNameAr))
                    return true;

                if (!string.IsNullOrEmpty(fi.ScientificNameAr) && ContainsKeywordAsWholeWord(n, fi.ScientificNameAr))
                    return true;
            }
        }

        return false;
    }

    public async Task<IEnumerable<ForbiddenIngredient>> GetForbiddenIngredientsAsync()
    {
        return await _unitOfWork.ForbiddenIngredients.GetAllAsync();
    }
}



using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;

namespace PharmacySystem.Web.Controllers;

[Authorize(Roles = "Admin")]
public class ProhibitedDrugsController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWebHostEnvironment _env;

    public ProhibitedDrugsController(IUnitOfWork unitOfWork, IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var list = await _unitOfWork.ProhibitedDrugs.GetAllAsync();
        return View(list.OrderBy(d => d.NameAr).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Logs()
    {
        var logs = (await _unitOfWork.ProhibitedDrugLogs.GetAllAsync())
            .OrderByDescending(x => x.AttemptDate)
            .ToList();

        var userIds = logs.Where(l => !string.IsNullOrEmpty(l.AttemptedByUserId))
                          .Select(l => l.AttemptedByUserId)
                          .Distinct()
                          .ToList();

        var userNames = new Dictionary<string, string>();
        foreach (var userId in userIds)
        {
            var profile = await _unitOfWork.UserProfiles.GetByIdAsync(userId);
            if (profile != null && !string.IsNullOrWhiteSpace(profile.FullNameAr))
            {
                userNames[userId] = profile.FullNameAr;
            }
        }
        ViewBag.AttemptedByUserNames = userNames;

        return View("~/Views/Settings/ProhibitedLogs.cshtml", logs);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveLog(int id)
    {
        var log = await _unitOfWork.ProhibitedDrugLogs.GetByIdAsync(id);
        if (log != null && (log.ActionTaken == "Pending" || log.ActionTaken == "Blocked"))
        {
            log.ActionTaken = "Allowed";
            log.ReviewedAt = DateTime.Now;
            log.ReviewedByUserId = User.Identity?.Name;
            _unitOfWork.ProhibitedDrugLogs.Update(log);

            var drugs = await _unitOfWork.Drugs.GetAllAsync();
            var existingDrug = drugs.FirstOrDefault(d =>
                string.Equals(d.TradeNameAr, log.AttemptedDrugNameAr, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(d.ScientificNameAr, log.ScientificNameAr, StringComparison.OrdinalIgnoreCase) ||
                string.Equals($"{d.TradeNameAr} ({d.ScientificNameAr})", log.AttemptedDrugNameAr, StringComparison.OrdinalIgnoreCase));

            if (existingDrug != null)
            {
                existingDrug.IsForbidden = false;
                existingDrug.IsActive = true;
                _unitOfWork.Drugs.Update(existingDrug);
            }

            await _unitOfWork.CompleteAsync();
        }
        return RedirectToAction(nameof(Logs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BlockLog(int id)
    {
        var log = await _unitOfWork.ProhibitedDrugLogs.GetByIdAsync(id);
        if (log != null && log.ActionTaken == "Pending")
        {
            log.ActionTaken = "Blocked";
            log.ReviewedAt = DateTime.Now;
            log.ReviewedByUserId = User.Identity?.Name;
            _unitOfWork.ProhibitedDrugLogs.Update(log);

            var drugs = await _unitOfWork.Drugs.GetAllAsync();
            var existingDrug = drugs.FirstOrDefault(d =>
                string.Equals(d.TradeNameAr, log.AttemptedDrugNameAr, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(d.ScientificNameAr, log.ScientificNameAr, StringComparison.OrdinalIgnoreCase) ||
                string.Equals($"{d.TradeNameAr} ({d.ScientificNameAr})", log.AttemptedDrugNameAr, StringComparison.OrdinalIgnoreCase));

            if (existingDrug != null)
            {
                existingDrug.IsForbidden = true;
                existingDrug.IsActive = false;
                _unitOfWork.Drugs.Update(existingDrug);
            }

            await _unitOfWork.CompleteAsync();
        }
        return RedirectToAction(nameof(Logs));
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProhibitedDrug drug)
    {
        if (ModelState.IsValid)
        {
            drug.CreatedAt = DateTime.Now;
            await _unitOfWork.ProhibitedDrugs.AddAsync(drug);
            await _unitOfWork.CompleteAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(drug);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var drug = await _unitOfWork.ProhibitedDrugs.GetByIdAsync(id);
        if (drug == null) return NotFound();
        return View(drug);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProhibitedDrug drug)
    {
        if (ModelState.IsValid)
        {
            _unitOfWork.ProhibitedDrugs.Update(drug);
            await _unitOfWork.CompleteAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(drug);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var drug = await _unitOfWork.ProhibitedDrugs.GetByIdAsync(id);
        if (drug != null && drug.Status == ProhibitedDrugStatus.Pending)
        {
            drug.Status = ProhibitedDrugStatus.Approved;
            drug.ReviewedAt = DateTime.Now;
            drug.ReviewedBy = User.Identity?.Name;
            _unitOfWork.ProhibitedDrugs.Update(drug);
            
            // Find and update the actual drug if exists
            var actualDrug = await _unitOfWork.Drugs.GetAllAsync();
            var drugToUpdate = actualDrug.FirstOrDefault(d => d.TradeNameAr == drug.NameAr || d.ScientificNameAr == drug.ScientificNameAr);
            if (drugToUpdate != null)
            {
                drugToUpdate.IsForbidden = true;
                _unitOfWork.Drugs.Update(drugToUpdate);
            }
            
            await _unitOfWork.CompleteAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var drug = await _unitOfWork.ProhibitedDrugs.GetByIdAsync(id);
        if (drug != null && drug.Status == ProhibitedDrugStatus.Pending)
        {
            drug.Status = ProhibitedDrugStatus.Rejected;
            drug.ReviewedAt = DateTime.Now;
            drug.ReviewedBy = User.Identity?.Name;
            _unitOfWork.ProhibitedDrugs.Update(drug);
            await _unitOfWork.CompleteAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult DownloadTemplate()
    {
        using (var workbook = new ClosedXML.Excel.XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("Prohibited Drugs Template");
            
            // Headers
            worksheet.Cell(1, 1).Value = "Name (English)";
            worksheet.Cell(1, 2).Value = "Name (Arabic)";
            worksheet.Cell(1, 3).Value = "Scientific Name";
            worksheet.Cell(1, 4).Value = "Reason (English)";
            worksheet.Cell(1, 5).Value = "Reason (Arabic)";
            worksheet.Cell(1, 6).Value = "Is Global (Yes/No)";

            // Style headers
            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightBlue;

            // Sample Data
            worksheet.Cell(2, 1).Value = "Tramadol";
            worksheet.Cell(2, 2).Value = "ترامادول";
            worksheet.Cell(2, 3).Value = "Tramadol Hydrochloride";
            worksheet.Cell(2, 4).Value = "Highly addictive controlled substance";
            worksheet.Cell(2, 5).Value = "مادة مخدرة خاضعة للرقابة وشديدة الإدمان";
            worksheet.Cell(2, 6).Value = "Yes";

            worksheet.Columns().AdjustToContents();

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                var content = stream.ToArray();
                return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ProhibitedDrugsTemplate.xlsx");
            }
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportBulkExcel(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            TempData["ErrorMessage"] = "Please select a valid Excel file.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var workbook = new ClosedXML.Excel.XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheet(1);
                    var rows = worksheet.RowsUsed().Skip(1); // Skip header

                    int addedCount = 0;
                    var existingProhibited = await _unitOfWork.ProhibitedDrugs.GetAllAsync();

                    foreach (var row in rows)
                    {
                        var name = row.Cell(1).GetValue<string>()?.Trim();
                        var nameAr = row.Cell(2).GetValue<string>()?.Trim();
                        var scientificName = row.Cell(3).GetValue<string>()?.Trim();
                        var reason = row.Cell(4).GetValue<string>()?.Trim();
                        var reasonAr = row.Cell(5).GetValue<string>()?.Trim();
                        var isGlobalStr = row.Cell(6).GetValue<string>()?.Trim();

                        if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(nameAr)) continue;

                        bool isGlobal = string.Equals(isGlobalStr, "Yes", StringComparison.OrdinalIgnoreCase);

                        // Basic duplication check
                        if (existingProhibited.Any(p => 
                            (string.Equals(p.NameAr, name, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(name)) ||
                            (string.Equals(p.NameAr, nameAr) && !string.IsNullOrEmpty(nameAr))))
                        {
                            continue;
                        }

                        var prohibited = new ProhibitedDrug
                        {
                            NameAr = nameAr ?? name ?? "غير معروف",
                            ScientificNameAr = scientificName,
                            ReasonAr = reasonAr ?? reason,
                            IsGlobal = isGlobal,
                            Status = ProhibitedDrugStatus.Approved, // Auto-approve bulk imports by Admin
                            CreatedAt = DateTime.Now,
                            CreatedBy = User.Identity?.Name
                        };

                        await _unitOfWork.ProhibitedDrugs.AddAsync(prohibited);
                        addedCount++;
                    }

                    await _unitOfWork.CompleteAsync();
                    TempData["SuccessMessage"] = $"Successfully imported {addedCount} prohibited drugs.";
                }
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Error processing Excel file: " + ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}












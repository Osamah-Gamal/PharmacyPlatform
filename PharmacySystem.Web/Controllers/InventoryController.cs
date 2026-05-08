using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;

namespace PharmacySystem.Web.Controllers;

[Authorize]
public class InventoryController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public InventoryController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // View inventory for a specific pharmacy
    public async Task<IActionResult> Pharmacy(int id)
    {
        var pharmacy = await _unitOfWork.Pharmacies.GetByIdAsync(id);
        if (pharmacy == null) return NotFound();

        var inventory = await _unitOfWork.Inventories.GetByPharmacyIdAsync(id);
        ViewBag.Pharmacy = pharmacy;
        return View(inventory);
    }

    [HttpGet]
    public async Task<IActionResult> AddStock(int pharmacyId)
    {
        ViewBag.PharmacyId = pharmacyId;
        ViewBag.Drugs = await _unitOfWork.Drugs.GetAllAsync();
        return View(new PharmacyInventory { PharmacyId = pharmacyId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddStock(PharmacyInventory item)
    {
        if (ModelState.IsValid)
        {
            item.ReceivedDate = DateTime.Now;
            item.Status = item.Quantity > item.ReorderLevel ? StockStatus.InStock : StockStatus.LowStock;
            if (item.Quantity <= 0) item.Status = StockStatus.OutOfStock;
            
            await _unitOfWork.Inventories.AddAsync(item);
            
            // Log Transaction
            var transaction = new InventoryTransaction
            {
                InventoryId = item.Id,
                TransactionType = "InitialStock",
                QuantityBefore = 0,
                QuantityChange = item.Quantity,
                QuantityAfter = item.Quantity,
                TransactionDate = DateTime.Now,
                PerformedBy = User.Identity?.Name ?? "System",
                UnitPrice = item.PurchasePrice
            };
            await _unitOfWork.InventoryTransactions.AddAsync(transaction);
            
            await _unitOfWork.CompleteAsync();
            return RedirectToAction(nameof(Pharmacy), new { id = item.PharmacyId });
        }
        ViewBag.Drugs = await _unitOfWork.Drugs.GetAllAsync();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int id, int adjustment, string type = "Adjustment")
    {
        var item = await _unitOfWork.Inventories.GetByIdAsync(id);
        if (item == null) return NotFound();

        int oldQty = item.Quantity;
        item.Quantity += adjustment;
        
        await _unitOfWork.Inventories.UpdateQuantityAsync(id, item.Quantity);
        
        var transaction = new InventoryTransaction
        {
            InventoryId = id,
            TransactionType = type,
            QuantityBefore = oldQty,
            QuantityChange = adjustment,
            QuantityAfter = item.Quantity,
            TransactionDate = DateTime.Now,
            PerformedBy = User.Identity?.Name ?? "System"
        };
        await _unitOfWork.InventoryTransactions.AddAsync(transaction);
        
        await _unitOfWork.CompleteAsync();
        return RedirectToAction(nameof(Pharmacy), new { id = item.PharmacyId });
    }

    public async Task<IActionResult> ExpiringSoon(int days = 30)
    {
        var items = await _unitOfWork.Inventories.GetExpiringSoonAsync(days);
        return View(items);
    }
}

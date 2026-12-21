using FpvBattle.Application.Features.SupportChat;
using FpvBattle.Application.Persistence;
using FpvBattle.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FpvBattle.Web.Controllers.Admin.SupportChat;

public class SupportChatSettingsController : AdminControllerBase
{
    private readonly SupportChatSettingsProvider _settings;
    private readonly IApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public SupportChatSettingsController(
        SupportChatSettingsProvider settings,
        IApplicationDbContext db,
        UserManager<ApplicationUser> userManager)
    {
        _settings = settings;
        _db = db;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var settings = await _settings.GetAsync(ct);

        var updatedBy = settings.UpdatedByUserId is null
            ? null
            : await _db.Users
                .Where(user => user.Id == settings.UpdatedByUserId)
                .Select(user => user.Email)
                .FirstOrDefaultAsync(ct);

        return View(SupportChatSettingsViewModel.From(settings, updatedBy));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SupportChatSettingsViewModel form, CancellationToken ct)
    {
        if (!SupportChatModels.All.Contains(form.Model))
            ModelState.AddModelError(nameof(form.Model), "Pick one of the listed models");

        if (!ModelState.IsValid)
            return View(form);

        await _settings.UpdateAsync(form.ApplyTo, _userManager.GetUserId(User)!, ct);

        TempData["Success"] = "Support chat settings saved";
        return RedirectToAction(nameof(Index));
    }
}

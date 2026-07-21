using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingManagement.Web.Models;
using ParkingManagement.Web.Models.ViewModels;

namespace ParkingManagement.Web.Controllers;

[Authorize(Policy = "AdminOnly")]
[Route("nguoi-dung")]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(ListQuery query)
    {
        var q = _userManager.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(u => u.FullName.ToLower().Contains(s) || (u.Email ?? "").ToLower().Contains(s));
        }

        q = query.SortDir == "desc" ? q.OrderByDescending(u => u.FullName) : q.OrderBy(u => u.FullName);

        var total = await q.CountAsync();
        var items = await q.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync();

        var vm = new UserListVm
        {
            Query = query,
            Result = new PagedResult<ApplicationUser>
            {
                Items = items,
                PageNumber = query.Page,
                PageSize = query.PageSize,
                TotalItems = total
            }
        };

        foreach (var u in items)
        {
            vm.UserRoles[u.Id] = await _userManager.GetRolesAsync(u);
        }

        return View(vm);
    }

    [HttpGet("them-moi")]
    public IActionResult Create() => View();

    [HttpPost("them-moi")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string fullName, string email, string password, string position, string role)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
        {
            TempData["Error"] = "Vui lòng nhập đầy đủ thông tin bắt buộc.";
            return RedirectToAction(nameof(Create));
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            Position = position,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            if (RoleNames.All.Contains(role))
            {
                await _userManager.AddToRoleAsync(user, role);
            }
            TempData["Success"] = "Tạo tài khoản nhân sự thành công.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Error"] = string.Join(", ", result.Errors.Select(e => e.Description));
        return RedirectToAction(nameof(Create));
    }

    [HttpGet("sua/{id}")]
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();
        var roles = await _userManager.GetRolesAsync(user);
        ViewBag.CurrentRole = roles.FirstOrDefault() ?? RoleNames.Staff;
        return View(user);
    }

    [HttpPost("sua/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, string fullName, string position, bool isActive, string role)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        user.FullName = fullName;
        user.Position = position;
        user.IsActive = isActive;
        await _userManager.UpdateAsync(user);

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (RoleNames.All.Contains(role) && !currentRoles.Contains(role))
        {
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, role);
        }

        TempData["Success"] = "Cập nhật tài khoản thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("dat-lai-mat-khau/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(string id, string newPassword)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? "Đặt lại mật khẩu thành công."
            : string.Join(", ", result.Errors.Select(e => e.Description));

        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpPost("xoa/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        if (id == _userManager.GetUserId(User))
        {
            TempData["Error"] = "Không thể tự xóa tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        await _userManager.DeleteAsync(user);
        TempData["Success"] = "Đã xóa tài khoản.";
        return RedirectToAction(nameof(Index));
    }
}

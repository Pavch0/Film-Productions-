using FilmFlow.Core.Constants;
using FilmFlow.Core.Entities;
using FilmFlow.Web.Models;
using FilmFlow.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FilmFlow.Web.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;

    private static readonly Dictionary<string, string> Messages = new()
    {
        ["PasswordTooShort"] = "Паролата трябва да е поне 8 знака.",
        ["PasswordRequiresDigit"] = "Паролата трябва да съдържа цифра.",
        ["PasswordRequiresLower"] = "Паролата трябва да съдържа малка буква.",
        ["PasswordRequiresUpper"] = "Паролата трябва да съдържа главна буква.",
        ["PasswordRequiresNonAlphanumeric"] = "Паролата трябва да съдържа специален символ.",
        ["DuplicateUserName"] = "Вече съществува потребител с този имейл.",
        ["DuplicateEmail"] = "Вече съществува потребител с този имейл."
    };

    public AuthController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn)
    {
        _users = users;
        _signIn = signIn;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserModel>> Register(RegisterModel model, [FromServices] AppDbContext db)
    {
        // Администратор не може да се регистрира сам
        if (model.Role != AppRoles.Producer && model.Role != AppRoles.CrewMember)
        {
            ModelState.AddModelError(nameof(model.Role), "Невалидна роля.");
            return ValidationProblem(ModelState);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            EmailConfirmed = true,
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim()
        };

        // При грешка преди CommitAsync транзакцията се отменя автоматично.
        await using var transaction = await db.Database.BeginTransactionAsync();
        var result = await _users.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                var key = error.Code.StartsWith("Password") ? nameof(model.Password) : nameof(model.Email);
                ModelState.AddModelError(key, Messages.GetValueOrDefault(error.Code, error.Description));
            }
            return ValidationProblem(ModelState);
        }

        var assigned = await _users.AddToRoleAsync(user, model.Role);
        if (!assigned.Succeeded)
            return Problem(title: "Ролята не беше зададена. Регистрацията е отменена.");

        await transaction.CommitAsync();
        await _signIn.SignInAsync(user, isPersistent: false);
        return await ToModelAsync(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserModel>> Login(LoginModel model)
    {
        var result = await _signIn.PasswordSignInAsync(
            model.Email.Trim(), model.Password, isPersistent: false, lockoutOnFailure: true);

        if (result.IsLockedOut)
            return StatusCode(StatusCodes.Status423Locked,
                new ProblemDetails { Title = "Акаунтът е временно заключен. Опитайте по-късно.", Status = 423 });

        if (!result.Succeeded)
            return Unauthorized(new ProblemDetails { Title = "Невалиден имейл или парола.", Status = 401 });

        var user = await _users.FindByEmailAsync(model.Email.Trim());
        return await ToModelAsync(user!);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserModel>> Me()
    {
        var user = await _users.GetUserAsync(User);
        if (user is null) return Unauthorized();
        return await ToModelAsync(user);
    }

    private async Task<UserModel> ToModelAsync(ApplicationUser user)
    {
        var roles = await _users.GetRolesAsync(user);
        return new UserModel
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = roles.ToArray()
        };
    }
}

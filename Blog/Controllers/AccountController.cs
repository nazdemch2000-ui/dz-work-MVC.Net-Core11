using Blog.Models;
using Blog.Services;
using Blog.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace Blog.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IEmailSender _emailSender;

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
        }

        [Route("login")]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [Route("login")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result =
                    await _signInManager.PasswordSignInAsync(model.Email!, model.Password!, model.RememberMe, false);
                if (result.Succeeded)
                {
                    // перевіряємо, чи належить URL-адресі додатку
                    if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    {
                        return Redirect(model.ReturnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Неправильний логін та (або) пароль");
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // видаляємо автентифікаційні куки
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
        [Route("register")]
[HttpGet]
public async Task<IActionResult> Register([FromServices] IMembership membership, string? code)
{
    if (!User.Identity.IsAuthenticated || code != null)
    {
    if (await membership.ExistsMembershipByCodeAsync(code))
    {
        if (await membership.EnableCodeMembershipByCodeAsync(code))
        {
            return View(new RegisterUserViewModel { Code = code });
        }
    }
    }
    return RedirectToAction("Index", "Home");
}

[Route("register")]
[HttpPost]
[AutoValidateAntiforgeryToken]
public async Task<IActionResult> Register([FromServices] IMembership membership, RegisterUserViewModel model)
{
    if (ModelState.IsValid)
    {
        var userCheck = await _userManager.FindByEmailAsync(model.Email);
        if (userCheck != null)
        {
            ModelState.AddModelError("Email", "Така email адреса вже є!");
            return View(model);
        }
        User user = new User { Email = model.Email, UserName = model.Email, Name = model.Name, PhoneNumber = model.Phone };
        // додаємо користувача
        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            //Установки ролі. Сама роль знаходиться у таблиці AspNetRoles
            //якщо таблиця порожня, отримаємо помилку. Обов'язково заповнюємо ролі!
            await _userManager.AddToRoleAsync(user, "Editor");
            //використовуємо запрошення
            await membership.DisableMembershipCodeAsync(model.Code);
            //установка куки
            await _signInManager.SignInAsync(user, true);
            return RedirectToAction("Index", "Home");
        }
        else
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
    }
    return View(model);
}
        [Authorize]
        [Route("settings")]
        [HttpGet]
        public async Task<IActionResult> Settings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            User? currentUser = userId == null ? null : await _userManager.FindByIdAsync(userId);
            if (currentUser == null)
            {
                // Застаріла cookie (напр. база пересоздана) — користувача немає в БД.
                // Розлогінюємо і відправляємо на сторінку входу.
                await _signInManager.SignOutAsync();
                return RedirectToAction("Login");
            }
            return View(currentUser);
        }

        [Route("change-password")]
        [HttpGet]
        public async Task<IActionResult> ChangePassword(string id)
        {
            User user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            ChangePasswordViewModel model = new ChangePasswordViewModel { Id = user.Id, Email = user.Email };
            return View(model);
        }

        [Route("change-password")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                User user = await _userManager.FindByIdAsync(model.Id);
                if (user != null)
                {
                    IdentityResult result =
                        await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Settings");
                    }
                    else
                    {
                        foreach (var error in result.Errors)
                        {
                            if (error.Description.Equals("Incorrect password."))
                            {
                                ModelState.AddModelError(string.Empty, "Введено неправильний поточний пароль.");
                                continue;
                            }
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Користувача не знайдено");
                }
            }
            return View(model);
        }

        [Route("forgot-password")]
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [Route("forgot-password")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email!);
            // Не розкриваємо, чи існує такий користувач — у будь-якому випадку
            // показуємо сторінку підтвердження.
            if (user != null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                // Токен робимо безпечним для передачі в URL
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                var callbackUrl = Url.Action(
                    "ResetPassword",
                    "Account",
                    new { email = user.Email, token = encodedToken },
                    protocol: Request.Scheme)!;

                var html = $@"
                    <h2>Відновлення пароля</h2>
                    <p>Ви надіслали запит на зміну пароля для акаунту <b>{user.Email}</b>.</p>
                    <p>Щоб задати новий пароль, натисніть на посилання нижче:</p>
                    <p><a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>Створити новий пароль</a></p>
                    <p>Якщо ви не робили цей запит, просто проігноруйте цей лист.</p>";

                await _emailSender.SendEmailAsync(user.Email!, "Відновлення пароля — Blog", html);
            }

            return RedirectToAction("ForgotPasswordConfirmation");
        }

        [Route("forgot-password-confirmation")]
        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [Route("reset-password")]
        [HttpGet]
        public IActionResult ResetPassword(string? email, string? token)
        {
            if (email == null || token == null)
            {
                return BadRequest("Некоректне посилання для відновлення пароля.");
            }

            var model = new ResetPasswordViewModel { Email = email, Token = token };
            return View(model);
        }

        [Route("reset-password")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email!);
            if (user == null)
            {
                // Не розкриваємо, що користувача немає
                return RedirectToAction("ResetPasswordConfirmation");
            }

            string decodedToken;
            try
            {
                decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token!));
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Некоректний або застарілий токен відновлення.");
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, decodedToken, model.Password!);
            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        [Route("reset-password-confirmation")]
        [HttpGet]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

    }
}

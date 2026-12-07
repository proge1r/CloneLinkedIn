using CloneLinkedIn.Data;
using CloneLinkedIn.Models;
using CloneLinkedIn.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CloneLinkedIn.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "An account with this email already exists.");
                return View(model);
            }

            var slugBase = model.Email.Split('@')[0].ToLower().Replace(".", "-");
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true,
                FirstName = "LinkedIn",
                LastName = "Member",
                Headline = "--",
                Location = "Odesa, Odesa Oblast, Ukraine",
                AvatarUrl = "https://ui-avatars.com/api/?name=LinkedIn+Member&background=CBD5E1&color=334155&size=256",
                ProfileSlug = $"{slugBase}-{Guid.NewGuid().ToString("N")[..8]}"
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }

            await _signInManager.SignInAsync(user, isPersistent: model.RememberMe);
            return RedirectToAction(nameof(OnboardingName));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> OnboardingName()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var model = new OnboardingNameViewModel
            {
                FirstName = user.FirstName == "LinkedIn" ? string.Empty : user.FirstName,
                LastName = user.LastName == "Member" ? string.Empty : user.LastName
            };
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnboardingName(OnboardingNameViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            user.FirstName = model.FirstName.Trim();
            user.LastName = model.LastName.Trim();
            user.AvatarUrl = $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(user.FirstName + " " + user.LastName)}&background=CBD5E1&color=334155&size=256";
            await _userManager.UpdateAsync(user);

            return RedirectToAction(nameof(OnboardingRegion));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> OnboardingRegion()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var model = new OnboardingRegionViewModel
            {
                FirstName = user.FirstName,
                Location = string.IsNullOrWhiteSpace(user.Location) ? "Odesa, Odesa Oblast, Ukraine" : user.Location
            };
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnboardingRegion(OnboardingRegionViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            model.FirstName = user.FirstName;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            user.Location = model.Location.Trim();
            await _userManager.UpdateAsync(user);

            return RedirectToAction(nameof(OnboardingExperience));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> OnboardingExperience()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var model = new OnboardingExperienceViewModel
            {
                IsStudent = user.IsStudent,
                JobTitle = user.IsStudent ? string.Empty : (user.Headline == "--" ? string.Empty : user.Headline),
                SchoolOrUniversity = user.UniversityOrCompany,
                Specialty = user.Specialty,
                StartYear = user.StartYear ?? 2024,
                IsOver16 = true
            };
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnboardingExperience(OnboardingExperienceViewModel model)
        {
            if (model.IsStudent)
            {
                if (string.IsNullOrWhiteSpace(model.SchoolOrUniversity))
                {
                    ModelState.AddModelError("SchoolOrUniversity", "Please enter your school, college, or university.");
                }
                if (string.IsNullOrWhiteSpace(model.Specialty))
                {
                    ModelState.AddModelError("Specialty", "Please enter your field of study.");
                }
                if (!model.IsOver16)
                {
                    ModelState.AddModelError("IsOver16", "You must confirm that you are over 16 years old.");
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(model.JobTitle))
                {
                    ModelState.AddModelError("JobTitle", "Please enter your most recent job title.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            user.IsStudent = model.IsStudent;
            if (model.IsStudent)
            {
                user.UniversityOrCompany = model.SchoolOrUniversity?.Trim();
                user.Specialty = model.Specialty?.Trim();
                user.StartYear = model.StartYear;
                user.Headline = $"Student at {user.UniversityOrCompany}";
            }
            else
            {
                user.Headline = model.JobTitle!.Trim();
                user.UniversityOrCompany = null;
                user.Specialty = null;
            }

            await _userManager.UpdateAsync(user);
            return RedirectToAction(nameof(OnboardingPreferences));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> OnboardingPreferences()
        {
            var companies = await _context.Companies.Take(6).ToListAsync();
            var model = new OnboardingPreferencesViewModel
            {
                AvailableCompanies = companies
            };
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnboardingPreferences(OnboardingPreferencesViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            user.IsOpenToWork = model.IsOpenToWork;
            await _userManager.UpdateAsync(user);

            if (model.SelectedCompanyIds != null && model.SelectedCompanyIds.Any())
            {
                foreach (var companyId in model.SelectedCompanyIds.Distinct())
                {
                    var alreadyFollowing = await _context.CompanyFollows
                        .AnyAsync(cf => cf.UserId == user.Id && cf.CompanyId == companyId);
                    if (!alreadyFollowing)
                    {
                        _context.CompanyFollows.Add(new CompanyFollow
                        {
                            UserId = user.Id,
                            CompanyId = companyId
                        });
                    }
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(OnboardingAvatar));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> OnboardingAvatar()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var model = new OnboardingAvatarViewModel
            {
                FullName = $"{user.FirstName} {user.LastName}",
                Headline = user.Headline,
                CurrentAvatarUrl = user.AvatarUrl
            };
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnboardingAvatar(OnboardingAvatarViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            if (model.AvatarFile != null && model.AvatarFile.Length > 0)
            {
                var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads", "avatars");
                Directory.CreateDirectory(uploadsDir);

                var extension = Path.GetExtension(model.AvatarFile.FileName);
                var fileName = $"{user.Id}_{Guid.NewGuid():N}{extension}";
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.AvatarFile.CopyToAsync(stream);
                }

                user.AvatarUrl = $"/uploads/avatars/{fileName}";
                await _userManager.UpdateAsync(user);
            }

            return RedirectToAction("Index", "Feed");
        }

        [HttpGet]
        public async Task<IActionResult> LoginAccountSwitcher()
        {
            var users = await _context.Users
                .Where(u => u.Email != "team@linkedin.com")
                .OrderBy(u => u.CreatedAt)
                .Take(4)
                .ToListAsync();

            var items = new List<AccountSwitcherItemViewModel>();
            foreach (var u in users)
            {
                var unread = await _context.Notifications.CountAsync(n => n.UserId == u.Id && !n.IsRead);
                items.Add(new AccountSwitcherItemViewModel
                {
                    Email = u.Email ?? string.Empty,
                    MaskedEmail = MaskEmail(u.Email ?? string.Empty),
                    FullName = $"{u.FirstName} {u.LastName}",
                    AvatarUrl = u.AvatarUrl,
                    UnreadCount = unread
                });
            }

            return View(new AccountSwitcherViewModel { SavedAccounts = items });
        }

        [HttpGet]
        public async Task<IActionResult> QuickLogin(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return RedirectToAction(nameof(Login));
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            await _signInManager.SignInAsync(user, isPersistent: true);
            return RedirectToAction("Index", "Feed");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Feed");
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user == null)
            {
                ModelState.AddModelError("Email", "We could not find an account with that email address.");
                return View(model);
            }

            var code = Random.Shared.Next(100000, 999999).ToString();
            TempData["ResetEmail"] = user.Email;
            TempData["ResetCode"] = code;

            return RedirectToAction(nameof(VerifyResetCode));
        }

        [HttpGet]
        public IActionResult VerifyResetCode()
        {
            var email = TempData["ResetEmail"]?.ToString();
            var code = TempData["ResetCode"]?.ToString();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(code))
            {
                return RedirectToAction(nameof(ForgotPassword));
            }

            TempData.Keep("ResetEmail");
            TempData.Keep("ResetCode");

            return View(new VerifyCodeViewModel
            {
                Email = email,
                MaskedEmail = MaskEmail(email),
                DemoCode = code
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult VerifyResetCode(VerifyCodeViewModel model)
        {
            var expectedCode = TempData["ResetCode"]?.ToString();
            var email = TempData["ResetEmail"]?.ToString() ?? model.Email;

            if (string.IsNullOrEmpty(expectedCode))
            {
                return RedirectToAction(nameof(ForgotPassword));
            }

            var normalizedInput = (model.Code ?? string.Empty).Replace(" ", "").Trim();
            if (normalizedInput != expectedCode)
            {
                TempData.Keep("ResetEmail");
                TempData.Keep("ResetCode");
                model.Email = email;
                model.MaskedEmail = MaskEmail(email);
                model.DemoCode = expectedCode;
                ModelState.AddModelError("Code", "The verification code is incorrect.");
                return View(model);
            }

            TempData["VerifiedResetEmail"] = email;
            return RedirectToAction(nameof(ResetPassword));
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            var email = TempData["VerifiedResetEmail"]?.ToString();
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction(nameof(ForgotPassword));
            }

            TempData.Keep("VerifiedResetEmail");
            return View(new ResetPasswordViewModel { Email = email });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            var email = TempData["VerifiedResetEmail"]?.ToString() ?? model.Email;
            if (!ModelState.IsValid)
            {
                TempData.Keep("VerifiedResetEmail");
                model.Email = email;
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return RedirectToAction(nameof(ForgotPassword));
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                TempData.Keep("VerifiedResetEmail");
                return View(model);
            }

            await _signInManager.SignInAsync(user, isPersistent: true);
            return RedirectToAction(nameof(ResetPasswordSuccess));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ResetPasswordSuccess()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.AvatarUrl = user?.AvatarUrl ?? "https://ui-avatars.com/api/?name=User&background=0A66C2&color=fff";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        private static string MaskEmail(string email)
        {
            var parts = email.Split('@');
            if (parts.Length != 2 || parts[0].Length == 0)
            {
                return email;
            }
            return $"{parts[0][0]}*****@{parts[1]}";
        }
    }
}
using System.ComponentModel.DataAnnotations;
using CloneLinkedIn.Models;
using Microsoft.AspNetCore.Http;

namespace CloneLinkedIn.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a password.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; } = true;
    }

    public class OnboardingNameViewModel
    {
        [Required(ErrorMessage = "Please enter your first name.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your last name.")]
        public string LastName { get; set; } = string.Empty;
    }

    public class OnboardingRegionViewModel
    {
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your location.")]
        public string Location { get; set; } = "Odesa, Odesa Oblast, Ukraine";
    }

    public class OnboardingExperienceViewModel
    {
        public bool IsStudent { get; set; }

        public string? JobTitle { get; set; }

        public string? SchoolOrUniversity { get; set; }

        public string? Specialty { get; set; }

        public int? StartYear { get; set; } = 2024;

        public bool IsOver16 { get; set; } = true;
    }

    public class OnboardingPreferencesViewModel
    {
        public string DesiredRoles { get; set; } = "Backend Developer, Senior Frontend Developer, Web Developer";

        public string DesiredLocations { get; set; } = "Ukraine";

        public bool IsOpenToRemote { get; set; } = true;

        public bool IsOpenToWork { get; set; } = true;

        public List<int> SelectedCompanyIds { get; set; } = new List<int>();

        public List<Company> AvailableCompanies { get; set; } = new List<Company>();
    }

    public class OnboardingAvatarViewModel
    {
        public string FullName { get; set; } = string.Empty;

        public string Headline { get; set; } = string.Empty;

        public string CurrentAvatarUrl { get; set; } = string.Empty;

        public IFormFile? AvatarFile { get; set; }
    }

    public class AccountSwitcherItemViewModel
    {
        public string Email { get; set; } = string.Empty;
        public string MaskedEmail { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public int UnreadCount { get; set; }
    }

    public class AccountSwitcherViewModel
    {
        public List<AccountSwitcherItemViewModel> SavedAccounts { get; set; } = new List<AccountSwitcherItemViewModel>();
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Please enter your email or phone.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your password.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; } = true;
    }

    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Please enter your email or phone.")]
        public string Email { get; set; } = string.Empty;
    }

    public class VerifyCodeViewModel
    {
        public string Email { get; set; } = string.Empty;
        public string MaskedEmail { get; set; } = string.Empty;
        public string DemoCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the 6-digit code.")]
        public string Code { get; set; } = string.Empty;
    }

    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a new password.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your new password.")]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;

        public bool RequireSignInAllDevices { get; set; } = true;
    }
}
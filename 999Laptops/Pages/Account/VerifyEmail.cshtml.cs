using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using LaptopEcommerceAndMore.Data;
using LaptopEcommerceAndMore.Interfaces;

namespace LaptopEcommerceAndMore.Pages.Account
{
    public class VerifyEmailModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public VerifyEmailModel(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [BindProperty(SupportsGet = true)]
        public string Email { get; set; }

        [BindProperty]
        public string OtpCode { get; set; }

        public bool ShowResend { get; set; }
        public string StatusMessage { get; set; }

        public async Task OnGetAsync()
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);

            var mailFlag = TempData["MailStatus"]?.ToString();

            if (mailFlag == "Success")
            {
                StatusMessage = "Verification code has been sent successfully!";
            }
            else if (mailFlag == "Failed")
            {
                StatusMessage = "Failed to send email. Please check your address or try resending the code.";
            }

            ShowResend = (user != null && user.CodeExpiry < DateTime.Now) || (mailFlag == "Failed");
        }

        public async Task<IActionResult> OnPostResendAsync()
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);
            if (user != null)
            {
                string newOtp = Random.Shared.Next(100000, 999999).ToString();
                user.EmailConfirmationCode = newOtp;
                user.CodeExpiry = DateTime.Now.AddMinutes(10);
                await _context.SaveChangesAsync();

                try
                {
                    await _emailService.SendEmailAsync(user.Email, "New Verification Code", $"Your new verification code is: {newOtp}");
                    TempData["MailStatus"] = "Success";
                }
                catch
                {
                    TempData["MailStatus"] = "Failed";
                }
            }
            return RedirectToPage(new { email = Email });
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(OtpCode))
            {
                ModelState.AddModelError(string.Empty, "Please enter your 6-digit verification code.");
                return Page();
            }

            OtpCode = OtpCode.Trim();
            if (OtpCode.Length != 6)
            {
                ModelState.AddModelError(string.Empty, "The verification code must be exactly 6 digits.");
                return Page();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Account information could not be found.");
                return Page();
            }

            if (string.Equals(user.EmailConfirmationCode?.Trim(), OtpCode))
            {
                if (user.CodeExpiry > DateTime.Now)
                {
                    user.IsEmailConfirmed = true;
                    user.Role = "Customer";
                    user.EmailConfirmationCode = null;
                    user.CodeExpiry = null;

                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Your email has been successfully verified! You can now log in.";
                    return RedirectToPage("Login");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "The verification code has expired. Please request a new one.");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "The verification code you entered is incorrect.");
            }

            return Page();
        }
    }
}
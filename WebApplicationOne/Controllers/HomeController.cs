using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using WebApplicationOne.Models;
using WebApplicationOne.Data;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MailKit;



namespace WebApplicationOne.Controllers;

public class HomeController : Controller
{
     private readonly AppDbContext _context;
     private readonly IConfiguration _config;
     private readonly IPasswordHasher<CustomerModel> _passwordHasher;
     private readonly ITimeLimitedDataProtector _resetTokenProtector;
     private readonly ILogger<HomeController> _logger;
     private readonly IWebHostEnvironment _environment;

        public HomeController(
            AppDbContext context,
            IConfiguration config,
            IPasswordHasher<CustomerModel> passwordHasher,
            IDataProtectionProvider dataProtectionProvider,
            ILogger<HomeController> logger,
            IWebHostEnvironment environment)
        {
            _context = context;
            _config = config;
            _passwordHasher = passwordHasher;
            _resetTokenProtector = dataProtectionProvider
                .CreateProtector("WebApplicationOne.PasswordReset.v1")
                .ToTimeLimitedDataProtector();
            _logger = logger;
            _environment = environment;
        }



[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> SendBlastEmail(string senderFirstName, string senderLastName, string messageText)
{
    var currentUser = await _context.Customers
        .FirstOrDefaultAsync(c => c.FirstName == senderFirstName && c.LastName == senderLastName);

    if (string.IsNullOrWhiteSpace(messageText))
    {
        TempData["EmailStatus"] = "Please enter a message before clicking Submit.";
        return View("MainScreen", currentUser);
    }

    var senderEmail = _config["EmailSettings:SenderEmail"];
    var appPassword = _config["EmailSettings:AppPassword"];
    var smtpServer = _config["EmailSettings:SmtpServer"] ?? "smtp.gmail.com";
    var port = int.Parse(_config["EmailSettings:Port"] ?? "587");

    var userEmails = await _context.Customers
        .Where(c => !string.IsNullOrWhiteSpace(c.Email))
        .Select(c => c.Email)
        .ToListAsync();

    string fullEmailBody = $"{messageText.Trim()}\n\nSent from {senderFirstName} {senderLastName}";

    using var client = new SmtpClient();
    // The local environment cannot reach the certificate authority's revocation service.
    client.CheckCertificateRevocation = false;
    await client.ConnectAsync(smtpServer, port, SecureSocketOptions.StartTls);
    await client.AuthenticateAsync(senderEmail, appPassword);

    int sentCount = 0;
    foreach (var recipientEmail in userEmails)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("A&M MarketPlace", senderEmail));
        message.To.Add(MailboxAddress.Parse(recipientEmail));
        message.Subject = $"Message from {senderFirstName} {senderLastName}";
        message.Body = new TextPart("plain")
        {
            Text = fullEmailBody
        };

        await client.SendAsync(new SendRequest(message));
        sentCount++;
    }

    await client.DisconnectAsync(true);

    TempData["EmailStatus"] = $"Message sent to {sentCount} user(s)!";
    return View("MainScreen", currentUser);
}








    public IActionResult Login()
    {
        return View();
    }

   [HttpPost]
   [ValidateAntiForgeryToken]
   public async Task<IActionResult> LoginAttempt(string Username, string Password, CancellationToken cancellationToken)
   {
       var existingCustomer = await _context.Customers
           .FirstOrDefaultAsync(c => c.UserName == Username, cancellationToken);

       if (existingCustomer is not null)
       {
           var storedPassword = existingCustomer.Password ?? string.Empty;
           PasswordVerificationResult verificationResult;

           if (string.Equals(storedPassword, Password, StringComparison.Ordinal))
           {
               existingCustomer.Password = _passwordHasher.HashPassword(existingCustomer, Password);
               await _context.SaveChangesAsync(cancellationToken);
               verificationResult = PasswordVerificationResult.Success;
           }
           else
           {
               try
               {
                   verificationResult = _passwordHasher.VerifyHashedPassword(
                       existingCustomer,
                       storedPassword,
                       Password);
               }
               catch (FormatException exception)
               {
                   _logger.LogWarning(
                       exception,
                       "Stored password hash for customer {CustomerId} is malformed.",
                       existingCustomer.CustomerId);
                   verificationResult = PasswordVerificationResult.Failed;
               }

               if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
               {
                   existingCustomer.Password = _passwordHasher.HashPassword(existingCustomer, Password);
                   await _context.SaveChangesAsync(cancellationToken);
               }
           }

           if (verificationResult != PasswordVerificationResult.Failed)
           {
               return RedirectToAction("MainScreen", new { id = existingCustomer.CustomerId });
           }
       }

       TempData["LoginError"] = "Invalid username or password.";
       return RedirectToAction("Login");
   }

    public IActionResult Create()
    {
        return View();
    }

    
 [HttpPost]
 [ValidateAntiForgeryToken]

        public async Task<IActionResult> Accountcreation(CustomerModel customer, CancellationToken cancellationToken)
        {
            customer.UserName = customer.UserName?.Trim();
            if (string.IsNullOrWhiteSpace(customer.UserName))
            {
                ModelState.AddModelError(nameof(customer.UserName), "Please enter a username.");
                return View("Create", customer);
            }

            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(customer.Password))
            {
                return View("Create", customer);
            }

            var usernameTaken = await _context.Customers.AnyAsync(
                existingCustomer => existingCustomer.UserName == customer.UserName,
                cancellationToken);
            if (usernameTaken)
            {
                ModelState.AddModelError(
                    nameof(customer.UserName),
                    "Username is taken. Please choose a new one.");
                ModelState.SetModelValue(
                    nameof(customer.UserName),
                    new Microsoft.AspNetCore.Mvc.ModelBinding.ValueProviderResult(string.Empty));
                ModelState.SetModelValue(
                    nameof(customer.Password),
                    new Microsoft.AspNetCore.Mvc.ModelBinding.ValueProviderResult(string.Empty));
                customer.UserName = string.Empty;
                customer.Password = string.Empty;
                return View("Create", customer);
            }

            customer.Password = _passwordHasher.HashPassword(customer, customer.Password);
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync(cancellationToken);

            TempData["AccountCreated"] = "Account Created";
            return RedirectToAction("Login");
        }

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var normalizedEmail = model.Email.Trim();
        var customer = await _context.Customers.FirstOrDefaultAsync(
            c => c.Email != null && c.Email.ToLower() == normalizedEmail.ToLower(),
            cancellationToken);

        if (customer is not null)
        {
            var publicBaseUrl = _config["App:PublicBaseUrl"];
            if (string.IsNullOrWhiteSpace(publicBaseUrl) && _environment.IsDevelopment())
            {
                publicBaseUrl = $"{Request.Scheme}://{Request.Host}";
            }

            if (!Uri.TryCreate(publicBaseUrl, UriKind.Absolute, out var baseUri)
                || (!_environment.IsDevelopment() && baseUri.Scheme != Uri.UriSchemeHttps))
            {
                _logger.LogError("Password reset email could not be sent because App:PublicBaseUrl is missing or invalid.");
            }
            else
            {
                var tokenPayload = new PasswordResetTokenPayload(
                    customer.CustomerId,
                    NormalizeEmail(customer.Email!),
                    GetPasswordFingerprint(customer.Password));
                var token = _resetTokenProtector.Protect(
                    JsonSerializer.Serialize(tokenPayload),
                    TimeSpan.FromHours(1));
                var resetPath = Url.Action(nameof(ResetPassword), "Home", new { token });

                if (!string.IsNullOrEmpty(resetPath))
                {
                    var resetLink = new Uri(baseUri, resetPath.TrimStart('/')).AbsoluteUri;
                    await SendPasswordResetEmailAsync(customer.Email!, resetLink, cancellationToken);
                }
            }
        }

        model.Message = "If an account exists for that email, a password reset link will be sent shortly.";
        ModelState.Clear();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ResetPassword(string token, CancellationToken cancellationToken)
    {
        if (await FindCustomerForResetAsync(token, cancellationToken) is null)
        {
            TempData["ForgotPasswordError"] = "That reset link is invalid or expired. Request a new one.";
            return RedirectToAction(nameof(ForgotPassword));
        }

        return View(new ResetPasswordViewModel { Token = token });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var customer = await FindCustomerForResetAsync(model.Token, cancellationToken);
        if (customer is null)
        {
            ModelState.AddModelError(string.Empty, "That reset link is invalid or expired. Request a new one.");
            return View(model);
        }

        customer.Password = _passwordHasher.HashPassword(customer, model.Password);
        await _context.SaveChangesAsync(cancellationToken);
        TempData["PasswordReset"] = "Your password has been reset. You can now sign in.";
        return RedirectToAction(nameof(Login));
    }
    
 public IActionResult Privacy()
    {
        return View();
    }

 private async Task<CustomerModel?> FindCustomerForResetAsync(
     string token,
     CancellationToken cancellationToken)
 {
     PasswordResetTokenPayload? payload;
     try
     {
         payload = JsonSerializer.Deserialize<PasswordResetTokenPayload>(
             _resetTokenProtector.Unprotect(token));
     }
     catch (CryptographicException)
     {
         return null;
     }
     catch (JsonException)
     {
         return null;
     }

     if (payload is null)
     {
         return null;
     }

     var customer = await _context.Customers.FindAsync(
         [payload.CustomerId],
         cancellationToken);
     if (customer is null
         || !string.Equals(
             NormalizeEmail(customer.Email ?? string.Empty),
             payload.Email,
             StringComparison.Ordinal)
         || !CryptographicOperations.FixedTimeEquals(
             Encoding.UTF8.GetBytes(GetPasswordFingerprint(customer.Password)),
             Encoding.UTF8.GetBytes(payload.PasswordFingerprint)))
     {
         return null;
     }

     return customer;
 }

 private async Task SendPasswordResetEmailAsync(
     string recipientEmail,
     string resetLink,
     CancellationToken cancellationToken)
 {
     var senderEmail = _config["EmailSettings:SenderEmail"];
     var appPassword = _config["EmailSettings:AppPassword"];
     if (string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(appPassword))
     {
         _logger.LogError("Password reset email could not be sent because SMTP credentials are not configured.");
         return;
     }

     var smtpServer = _config["EmailSettings:SmtpServer"] ?? "smtp.gmail.com";
     if (!int.TryParse(_config["EmailSettings:Port"], out var port))
     {
         port = 587;
     }

     var message = new MimeMessage();
     message.From.Add(new MailboxAddress("A&M MarketPlace", senderEmail));
     message.To.Add(MailboxAddress.Parse(recipientEmail));
     message.Subject = "Reset your password";
     message.Body = new TextPart("plain")
     {
         Text = $"Use the following link to reset your password. This link expires in one hour and can only be used once:\n\n{resetLink}"
     };

     try
     {
         using var client = new SmtpClient();
         if (_environment.IsDevelopment())
         {
             // Development may not have network access to certificate revocation services.
             client.CheckCertificateRevocation = false;
         }

         await client.ConnectAsync(smtpServer, port, SecureSocketOptions.StartTls, cancellationToken);
         await client.AuthenticateAsync(senderEmail, appPassword, cancellationToken);
         await client.SendAsync(message, cancellationToken);
         await client.DisconnectAsync(true, cancellationToken);
     }
     catch (Exception exception) when (
         exception is MailKit.Security.AuthenticationException
             or MailKit.Security.SslHandshakeException
             or SmtpCommandException
             or SmtpProtocolException
             or IOException)
     {
         _logger.LogError(exception, "Password reset email delivery failed.");
     }
 }

 private static string NormalizeEmail(string email) => email.Trim().ToUpperInvariant();

 private static string GetPasswordFingerprint(string? password) =>
     Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password ?? string.Empty)));

 private sealed record PasswordResetTokenPayload(
     int CustomerId,
     string Email,
     string PasswordFingerprint);

 [HttpGet]
public IActionResult MainScreen(int id)
{
    var customer = _context.Customers.FirstOrDefault(c => c.CustomerId == id);
    if (customer == null)
    {
        return RedirectToAction("Login"); // Send back to login if not found
    }

    return View(customer);
}

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

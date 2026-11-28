using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;
using Otel.Web.Data;

namespace Otel.Web.Services;

public class CustomerRegisterModel
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Nationality { get; set; } = "TR";
    public string? IdentityNumber { get; set; }
    public string Password { get; set; } = "";
    public string ConfirmPassword { get; set; } = "";
    public bool AcceptTerms { get; set; } = true;
}

/// <summary>
/// Otel personel/yönetim oturumundan (AuthService) %100 izole çalışan Müşteri Üyelik ve Müşteri Paneli oturum servisi.
/// </summary>
public class CustomerAuthService(IDbContextFactory<AppDb> dbFactory, ProtectedSessionStorage storage)
{
    private const string StorageKey = "customer_account_id";

    public CustomerAccount? Customer { get; private set; }
    public Guest? Guest => Customer?.Guest;
    public bool Initialized { get; private set; }
    public bool IsAuthenticated => Customer != null;
    public event Action? Changed;

    public async Task InitAsync()
    {
        if (Initialized) return;
        try
        {
            var r = await storage.GetAsync<int>(StorageKey);
            if (r.Success && r.Value > 0)
            {
                await using var db = await dbFactory.CreateDbContextAsync();
                Customer = await db.CustomerAccounts
                    .AsNoTracking()
                    .Include(c => c.Guest)
                    .ThenInclude(g => g!.Documents)
                    .FirstOrDefaultAsync(c => c.Id == r.Value && c.IsActive);
            }
        }
        catch
        {
            // İlk render sırasında JS hazır olmayabilir
        }
        Initialized = true;
    }

    public async Task ReloadAsync()
    {
        if (Customer == null) return;
        await using var db = await dbFactory.CreateDbContextAsync();
        Customer = await db.CustomerAccounts
            .AsNoTracking()
            .Include(c => c.Guest)
            .ThenInclude(g => g!.Documents)
            .FirstOrDefaultAsync(c => c.Id == Customer.Id && c.IsActive);
        Changed?.Invoke();
    }

    public async Task<(bool Ok, string? Error)> LoginAsync(string emailOrPhone, string password)
    {
        var input = (emailOrPhone ?? "").Trim();
        if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(password))
            return (false, "Lütfen e-posta adresinizi (veya telefonunuzu) ve şifrenizi girin.");

        await using var db = await dbFactory.CreateDbContextAsync();
        var lower = input.ToLowerInvariant();
        var acc = await db.CustomerAccounts
            .Include(c => c.Guest)
            .ThenInclude(g => g!.Documents)
            .FirstOrDefaultAsync(c => c.IsActive && (c.Email.ToLower() == lower || c.Phone == input));

        if (acc == null || !PasswordHasher.Verify(password, acc.PasswordHash))
            return (false, "E-posta/telefon veya şifre hatalı. Lütfen kontrol edip tekrar deneyin.");

        acc.LastLoginAt = DateTime.Now;
        db.AuditLogs.Add(new AuditLog
        {
            Username = acc.Email,
            Action = "CustomerLogin",
            Entity = "CustomerAccount",
            EntityId = acc.Id.ToString(),
            Details = $"Müşteri paneline giriş yapıldı ({acc.FullName})"
        });
        await db.SaveChangesAsync();

        Customer = acc;
        try { await storage.SetAsync(StorageKey, acc.Id); } catch { }
        Changed?.Invoke();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> RegisterAsync(CustomerRegisterModel m)
    {
        var fn = (m.FirstName ?? "").Trim();
        var ln = (m.LastName ?? "").Trim();
        var email = (m.Email ?? "").Trim().ToLowerInvariant();
        var phone = (m.Phone ?? "").Trim();
        var nat = string.IsNullOrWhiteSpace(m.Nationality) ? "TR" : m.Nationality.Trim().ToUpperInvariant();
        var idNo = string.IsNullOrWhiteSpace(m.IdentityNumber) ? null : m.IdentityNumber.Trim();

        if (string.IsNullOrWhiteSpace(fn) || string.IsNullOrWhiteSpace(ln))
            return (false, "Lütfen adınızı ve soyadınızı girin.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || !email.Contains('.'))
            return (false, "Lütfen geçerli bir e-posta adresi girin.");
        if (string.IsNullOrWhiteSpace(m.Password) || m.Password.Length < 4)
            return (false, "Şifreniz en az 4 karakter olmalıdır.");
        if (!string.IsNullOrEmpty(m.ConfirmPassword) && m.Password != m.ConfirmPassword)
            return (false, "Girdiğiniz şifreler birbiriyle eşleşmiyor.");

        await using var db = await dbFactory.CreateDbContextAsync();

        if (await db.CustomerAccounts.AnyAsync(c => c.Email.ToLower() == email))
            return (false, "Bu e-posta adresi ile kayıtlı bir müşteri hesabı zaten mevcut. Lütfen giriş yapın.");

        // Daha önce otelde konaklamış veya rezervasyon yapmış bir Guest kaydı varsa bağla, yoksa yeni oluştur
        var guest = await db.Guests
            .Include(g => g.Documents)
            .FirstOrDefaultAsync(g => g.Email != null && g.Email.ToLower() == email);

        if (guest == null)
        {
            guest = new Guest
            {
                FirstName = fn,
                LastName = ln,
                Email = email,
                Phone = phone,
                Nationality = nat,
                LoyaltyPoints = 100 // Yeni üyelik hoş geldin puanı
            };
            if (!string.IsNullOrEmpty(idNo))
            {
                guest.Documents.Add(new GuestDocument
                {
                    DocType = nat == "TR" ? "TC" : "Passport",
                    DocNumber = idNo,
                    IssueCountry = nat
                });
            }
            db.Guests.Add(guest);
            await db.SaveChangesAsync();
        }
        else
        {
            guest.FirstName = fn;
            guest.LastName = ln;
            guest.Phone = phone;
            guest.Nationality = nat;
            guest.LoyaltyPoints += 100;
            if (!string.IsNullOrEmpty(idNo) && !guest.Documents.Any(d => d.DocNumber == idNo))
            {
                guest.Documents.Add(new GuestDocument
                {
                    DocType = nat == "TR" ? "TC" : "Passport",
                    DocNumber = idNo,
                    IssueCountry = nat
                });
            }
            await db.SaveChangesAsync();
        }

        var acc = new CustomerAccount
        {
            GuestId = guest.Id,
            Email = email,
            PasswordHash = PasswordHasher.Hash(m.Password),
            FirstName = fn,
            LastName = ln,
            Phone = phone,
            IdentityNumber = idNo,
            Nationality = nat,
            IsActive = true,
            CreatedAt = DateTime.Now,
            LastLoginAt = DateTime.Now
        };

        db.CustomerAccounts.Add(acc);
        db.AuditLogs.Add(new AuditLog
        {
            Username = email,
            Action = "CustomerRegister",
            Entity = "CustomerAccount",
            Details = $"Yeni müşteri kaydı oluşturuldu: {fn} {ln}"
        });
        await db.SaveChangesAsync();

        acc.Guest = guest;
        Customer = acc;
        try { await storage.SetAsync(StorageKey, acc.Id); } catch { }
        Changed?.Invoke();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdateProfileAsync(string firstName, string lastName, string phone, string nationality, string? identityNumber, DateTime? birthDate)
    {
        if (Customer == null) return (false, "Oturum bulunamadı.");
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            return (false, "Ad ve soyad boş bırakılamaz.");

        await using var db = await dbFactory.CreateDbContextAsync();
        var acc = await db.CustomerAccounts
            .Include(c => c.Guest)
            .ThenInclude(g => g!.Documents)
            .FirstOrDefaultAsync(c => c.Id == Customer.Id);

        if (acc == null) return (false, "Hesap bulunamadı.");

        acc.FirstName = firstName.Trim();
        acc.LastName = lastName.Trim();
        acc.Phone = phone.Trim();
        acc.Nationality = string.IsNullOrWhiteSpace(nationality) ? "TR" : nationality.Trim().ToUpperInvariant();
        acc.IdentityNumber = string.IsNullOrWhiteSpace(identityNumber) ? null : identityNumber.Trim();

        if (acc.Guest != null)
        {
            acc.Guest.FirstName = acc.FirstName;
            acc.Guest.LastName = acc.LastName;
            acc.Guest.Phone = acc.Phone;
            acc.Guest.Nationality = acc.Nationality;
            acc.Guest.BirthDate = birthDate;

            if (!string.IsNullOrEmpty(acc.IdentityNumber))
            {
                var doc = acc.Guest.Documents.FirstOrDefault();
                if (doc != null)
                {
                    doc.DocType = acc.Nationality == "TR" ? "TC" : "Passport";
                    doc.DocNumber = acc.IdentityNumber;
                    doc.IssueCountry = acc.Nationality;
                }
                else
                {
                    acc.Guest.Documents.Add(new GuestDocument
                    {
                        DocType = acc.Nationality == "TR" ? "TC" : "Passport",
                        DocNumber = acc.IdentityNumber,
                        IssueCountry = acc.Nationality
                    });
                }
            }
        }

        await db.SaveChangesAsync();
        Customer = acc;
        Changed?.Invoke();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ChangePasswordAsync(string currentPassword, string newPassword)
    {
        if (Customer == null) return (false, "Oturum bulunamadı.");
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            return (false, "Yeni şifreniz en az 6 karakter olmalıdır.");

        await using var db = await dbFactory.CreateDbContextAsync();
        var acc = await db.CustomerAccounts.FirstOrDefaultAsync(c => c.Id == Customer.Id);
        if (acc == null) return (false, "Hesap bulunamadı.");

        if (!PasswordHasher.Verify(currentPassword, acc.PasswordHash))
            return (false, "Mevcut şifrenizi hatalı girdiniz.");

        acc.PasswordHash = PasswordHasher.Hash(newPassword);
        await db.SaveChangesAsync();
        return (true, null);
    }

    public async Task AddLoyaltyPointsAsync(int points)
    {
        if (Customer == null || points <= 0) return;
        await using var db = await dbFactory.CreateDbContextAsync();
        var g = await db.Guests.FirstOrDefaultAsync(x => x.Id == Customer.GuestId);
        if (g != null)
        {
            g.LoyaltyPoints += points;
            if (g.LoyaltyPoints >= 1500) g.IsVip = true;
            await db.SaveChangesAsync();
        }
        await ReloadAsync();
    }

    public async Task<(bool Ok, string? Error)> RedeemLoyaltyPointsAsync(int cost, string rewardTitle)
    {
        if (Customer == null) return (false, "Oturum bulunamadı.");
        await using var db = await dbFactory.CreateDbContextAsync();
        var g = await db.Guests.FirstOrDefaultAsync(x => x.Id == Customer.GuestId);
        if (g == null) return (false, "Misafir kaydı bulunamadı.");
        if (g.LoyaltyPoints < cost)
            return (false, $"Yetersiz sadakat puanı! Bu ödül için {cost} puan gerekiyor (Mevcut: {g.LoyaltyPoints} puan).");

        g.LoyaltyPoints -= cost;
        db.GuestNotes.Add(new GuestNote
        {
            GuestId = g.Id,
            Text = $"[Sadakat Ödülü Kullanıldı - {cost} Puan] {rewardTitle}",
            CreatedAt = DateTime.Now
        });
        await db.SaveChangesAsync();
        await ReloadAsync();
        return (true, null);
    }

    public async Task LogoutAsync()
    {
        Customer = null;
        try { await storage.DeleteAsync(StorageKey); } catch { }
        Changed?.Invoke();
    }

    public string GetMembershipTier(bool tr = true)
    {
        var pts = Guest?.LoyaltyPoints ?? 0;
        var vip = Guest?.IsVip ?? false;
        if (vip || pts >= 1500) return tr ? "👑 VIP Platinum Üye" : "👑 VIP Platinum Member";
        if (pts >= 500) return tr ? "⭐ Gold Sadakat Üyesi" : "⭐ Gold Loyalty Member";
        return tr ? "💎 Standart Üye" : "💎 Standard Member";
    }
}


using Modrsina.Domain.enums;
using System.ComponentModel.DataAnnotations;

namespace Modrsina.Domain.Entities
{
    public class UserBase
    {
        [Key]
        public int Id { get; private set; }
        public Guid PublicId { get; private set; }
        public string FirstName { get; private set; } = null!;
        public string LastName { get; private set; } = null!;
        public string PhoneNumber { get; private set; } = null!;

        public Roles Role { get; private set; }

        public string Email { get; private set; } = null!;
        public string Country { get; private set; } = null!;
        public string HashPassword { get; private set; } = null!;

        public string? RefToken { get; private set; }
        public DateTime? RefTokenExpiresAt { get; private set; }
        public bool RememberMe { get; private set; }
        public bool IsBlock { get; private set; }
        public DateTime RegisterIn {  get; private set; }
        public DateTime? LastActivity { get; private set; }
        public Affiliate? Affiliate { get; private set; }
        public bool IsDeleted { get; private set; }
        public bool MustChangePassword { get; private set; }

        protected UserBase()
        {
        }

        protected UserBase(
            string firstName,
            string lastName,
            string phoneNumber,
            Roles role,
            string email,
            string country,
            string hashPassword)
        {
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            Role = role;
            Email = email;
            Country = country;
            HashPassword = hashPassword;

            IsBlock = false;
            RememberMe = false;
            LastActivity = null;
            RefToken = null;
            PublicId = Guid.NewGuid();
            RegisterIn = DateTime.UtcNow;
            IsDeleted = false;
            MustChangePassword = false;
        }
        public void UpdateRefreshToken(
            string? refToken,
            DateTime? expiresAt)
        {
            RefToken = refToken;
            RefTokenExpiresAt = expiresAt;
        }
        public static UserBase CreateAdmin(
            string firstName,
            string lastName,
            string phoneNumber,
            string email,
            string country,
            string hashPassword)
        {
            return new UserBase(
                firstName,
                lastName,
                phoneNumber,
                Roles.Admin,
                email,
                country,
                hashPassword);
        }

        public void ToggleDeleteUser()
        {
            IsDeleted = !IsDeleted;
        }
        public void UpdateName(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required.");

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
        }

        public void UpdatePhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Phone number is required.");

            PhoneNumber = phoneNumber.Trim();
        }

        public void UpdateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            Email = email.Trim().ToLowerInvariant();
        }

        public void UpdateCountry(string country)
        {
            if (string.IsNullOrWhiteSpace(country))
                throw new ArgumentException("Country is required.");

            Country = country.Trim();
        }

        public void ChangePassword(string hashPassword)
        {
            if (string.IsNullOrWhiteSpace(hashPassword))
                throw new ArgumentException("Password hash is required.");

            HashPassword = hashPassword;
            MustChangePassword = false;
        }

        public void RequirePasswordChange()
        {
            MustChangePassword = true;
        }

        public void ClearPasswordChangeRequirement()
        {
            MustChangePassword = false;
        }

        public void UpdateRefreshToken(string? refToken)
        {
            RefToken = refToken;
        }

        public void SetRememberMe(bool rememberMe)
        {
            RememberMe = rememberMe;
        }

        public void Block()
        {
            IsBlock = true;
        }

        public void Unblock()
        {
            IsBlock = false;
        }

        public void RecordActivity()
        {
            LastActivity = DateTime.UtcNow;
        }
    }
}

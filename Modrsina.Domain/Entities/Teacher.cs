using Modrsina.Domain.enums;

namespace Modrsina.Domain.Entities
{
    public class Teacher : UserBase
    {
        public string? Img { get; private set; }
        public bool IsStop { get; private set; }
        public decimal Wallet {  get; private set; }
        public bool IsFirstLogin {  get; private set; }
        public ICollection<TeacherLevels> TeacherLevels { get; private set; }
            = new List<TeacherLevels>();
        protected Teacher()
        {
        }

        public Teacher(
            string firstName,
            string lastName,
            string phoneNumber,
            string email,
            string country,
            string hashPassword,
            string? img = null)
            : base(
                firstName,
                lastName,
                phoneNumber,
                Roles.Teacher,
                email,
                country,
                hashPassword)
        {
            Img = img;
            IsStop = false;
            Wallet = 0;
            IsFirstLogin = true;
        }
        public static Teacher Create(
    string firstName,
    string lastName,
    string phoneNumber,
    string email,
    string hashPassword,
    string country,
    string? img = null)
        {
            return new Teacher(
                firstName,
                lastName,
                phoneNumber,
                email,
                country,
                hashPassword,
                img);
        }
        public void IncreaseWallet(decimal balance)
        {
            if (balance > 0)
            {
                Wallet += balance;
            }
        }

        public void IncreaseWalletPres(decimal percentage)
        {
            if (percentage > 0)
            {
                Wallet += Wallet * percentage / 100;
            }
        }

        public void DecreaseWallet(decimal balance)
        {
            if (balance > 0 && Wallet >= balance)
            {
                Wallet -= balance;
            }
        }
        public void DecreaseWalletPres(decimal percentage)
        {
            if (percentage > 0)
            {
                Wallet -= Wallet * percentage / 100; ;
            }
        }
        public void SetFirstLoginFalse()
        {
            IsFirstLogin = false;
        }

        public void UpdateImage(string? img)
        {
            Img = img;
        }

        public void Stop()
        {
            IsStop = true;
        }

        public void Activate()
        {
            IsStop = false;
        }
    }
}

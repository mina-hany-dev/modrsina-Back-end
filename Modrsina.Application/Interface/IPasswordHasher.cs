using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Interface
{
    public interface IPasswordHasher
    {
        string HashPassword(string password);
        bool CheckPassword(string password, string hashPassword);
    }
}

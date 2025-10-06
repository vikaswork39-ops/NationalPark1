using NationalPark1.Models;

namespace NationalPark1.Repository.IRepository
{
    public interface IUserRepository
    {
        bool IsUniqueUser(string username);
        User Authenticate(string username,string Password);
        User Register(string username,string password);
    }
}

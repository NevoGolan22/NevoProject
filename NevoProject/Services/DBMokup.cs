using NevoProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NevoProject.Services
{
    public class DBMokup
    {
        // static - so users who signed up are kept after logout (every ViewModel creates its own DBMokup)
        private static List<AppUser> _users = new List<AppUser>();
        public DBMokup()
        {
            if (_users.Count > 0)
                return;

            _users.Add(new AppUser { UserEmail = "admin@mail.com", UserPassword = "123456", IsAdmin = true });
            _users.Add(new AppUser { UserEmail = "user1@mail.com", UserPassword = "123456" });
            _users.Add(new AppUser { UserEmail = "user2@mail.com", UserPassword = "123456" });
        }
        public bool IsExist(string uEmail, string uPass)
        {
            return _users.Any(u => u.UserEmail == uEmail && u.UserPassword == uPass);
        }
        public AppUser? GetUser(string userEmail)
        {
            return _users.FirstOrDefault(u => u.UserEmail == userEmail);
        }
        public void Insert(AppUser user)
        {
            _users.Add(user);
        }
    }
}

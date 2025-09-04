using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagementSystem.Services
{
    public static class AdminService
    {
        private static List<AdminUser> _admins = new List<AdminUser>();

        public static IEnumerable<AdminUser> GetAllAdmins()
        {
            return _admins;
        }

        public static void RegisterAdmin(AdminUser admin)
        {
            _admins.Add(admin);
        }

        public static AdminUser ValidateLogin(string username, string password)
        {
            return _admins.FirstOrDefault(a =>
                a.username == username && a.password == password);
        }
    }
}

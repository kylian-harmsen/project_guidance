using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using project_guidance.Data;
using project_guidance.Pages;
using project_guidance.Model;

namespace project_guidance.Services
{
    internal static class SessionManager
    {
        public static User CurrentUser { get; set; }

        public static bool IsAdmin
        {
            get
            {
                return CurrentUser != null &&
                       CurrentUser.Role == "Admin";
            }
        }
    }
}

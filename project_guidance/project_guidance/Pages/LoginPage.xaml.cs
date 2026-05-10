using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using project_guidance.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using project_guidance.Data;
using project_guidance.Model;
using project_guidance.Services;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace project_guidance.Pages
{
    public sealed partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            using (var context = new AppDbContext())
            {
                User user = context.Users
                    .FirstOrDefault(u => u.Username == username);

                if (user != null &&
                    BCrypt.Net.BCrypt.Verify(password, user.Password))
                {
                    SessionManager.CurrentUser = user;
                    Frame.Navigate(typeof(HomePage));
                }
                else
                {
                    ErrorText.Text = "Invalid username or password";
                }
            }
        }
    }
}
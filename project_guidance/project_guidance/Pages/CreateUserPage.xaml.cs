using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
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

namespace project_guidance.Pages
{
    public sealed partial class CreateUserPage : Page
    {
        public CreateUserPage()
        {
            InitializeComponent();

            if (!SessionManager.IsAdmin)
            {
                Frame.Navigate(typeof(OverviewPage));
            }
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext())
            {
                User user = new User
                {
                    Username = UsernameTextBox.Text,
                    Email = EmailTextBox.Text,
                    Password = BCrypt.Net.BCrypt.HashPassword(PasswordBox.Password),
                    Birthdate = BirthdatePicker.Date.DateTime,
                    Role = ((ComboBoxItem)RoleComboBox.SelectedItem)
                        .Content.ToString()
                };

                context.Users.Add(user);

                context.SaveChanges();
            }

            Frame.Navigate(typeof(UserOverviewPage));
        }
    }
}
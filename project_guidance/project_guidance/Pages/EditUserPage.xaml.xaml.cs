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
    public sealed partial class EditUserPage : Page
    {
        private User currentUser;

        public EditUserPage()
        {
            InitializeComponent();

            if (!SessionManager.IsAdmin)
            {
                Frame.Navigate(typeof(OverviewPage));
            }
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            int userId = (int)e.Parameter;

            using (var context = new AppDbContext())
            {
                currentUser = context.Users
                    .FirstOrDefault(u => u.Id == userId);

                if (currentUser != null)
                {
                    UsernameTextBox.Text = currentUser.Username;
                    EmailTextBox.Text = currentUser.Email;

                    BirthdatePicker.Date = currentUser.Birthdate;

                    if (currentUser.Role == "Admin")
                    {
                        RoleComboBox.SelectedIndex = 1;
                    }
                    else
                    {
                        RoleComboBox.SelectedIndex = 0;
                    }
                }
            }
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext())
            {
                User user = context.Users
                    .FirstOrDefault(u => u.Id == currentUser.Id);

                if (user != null)
                {
                    user.Username = UsernameTextBox.Text;
                    user.Email = EmailTextBox.Text;

                    if (!string.IsNullOrWhiteSpace(PasswordBox.Password))
                    {
                        user.Password = BCrypt.Net.BCrypt
                            .HashPassword(PasswordBox.Password);
                    }

                    user.Role = ((ComboBoxItem)RoleComboBox.SelectedItem)
                        .Content.ToString();

                    context.SaveChanges();
                }
            }

            Frame.Navigate(typeof(UserOverviewPage));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext())
            {
                User user = context.Users
                    .FirstOrDefault(u => u.Id == currentUser.Id);

                if (user != null)
                {
                    context.Users.Remove(user);

                    context.SaveChanges();
                }
            }

            Frame.Navigate(typeof(UserOverviewPage));
        }
    }
}

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using project_guidance.Data;
using project_guidance.Model;
using project_guidance.Services;
using System.Linq;

namespace project_guidance.Pages
{
    public sealed partial class UserOverviewPage : Page
    {
        public UserOverviewPage()
        {
            InitializeComponent();

            if (!SessionManager.IsAdmin)
            {
                Frame.Navigate(typeof(OverviewPage));
                return;
            }

            LoadUsers();
        }

        private void LoadUsers()
        {
            using (var context = new AppDbContext())
            {
                UserListView.ItemsSource = context.Users.ToList();
            }
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(CreateUserPage));
        }

        private void UserListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            User clickedUser = (User)e.ClickedItem;

            Frame.Navigate(typeof(EditUserPage), clickedUser.Id);
        }

        
    }
}

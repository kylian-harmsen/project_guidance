using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using project_guidance.Data;
using project_guidance.Model;
using System.Linq;

namespace project_guidance.Pages
{
    public sealed partial class EditPage : Page
    {
        private Item currentItem;

        public EditPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            int itemId = (int)e.Parameter;

            using (var context = new AppDbContext())
            {
                currentItem = context.Items.FirstOrDefault(i => i.Id == itemId);

                if (currentItem != null)
                {
                    NameTextBox.Text = currentItem.Name;
                    PriceTextBox.Text = currentItem.Price.ToString();
                    QuantityTextBox.Text = currentItem.Quantity.ToString();
                }
            }
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext())
            {
                Item item = context.Items.FirstOrDefault(i => i.Id == currentItem.Id);

                if (item != null)
                {
                    item.Name = NameTextBox.Text;
                    item.Price = decimal.Parse(PriceTextBox.Text);
                    item.Quantity = int.Parse(QuantityTextBox.Text);

                    context.SaveChanges();
                }
            }

            Frame.Navigate(typeof(OverviewPage));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext())
            {
                Item item = context.Items.FirstOrDefault(i => i.Id == currentItem.Id);

                if (item != null)
                {
                    context.Items.Remove(item);
                    context.SaveChanges();
                }
            }

            Frame.Navigate(typeof(OverviewPage));
        }
    }
}
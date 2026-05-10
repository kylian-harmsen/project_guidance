using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using project_guidance.Data;
using project_guidance.Model;
using System;

namespace project_guidance.Pages
{
    public sealed partial class CreatePage : Page
    {
        public CreatePage()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext())
            {
                Item item = new Item
                {
                    Name = NameTextBox.Text,
                    Price = decimal.Parse(PriceTextBox.Text),
                    Quantity = int.Parse(QuantityTextBox.Text)
                };

                context.Items.Add(item);
                context.SaveChanges();
            }

            Frame.Navigate(typeof(OverviewPage));
        }
    }
}
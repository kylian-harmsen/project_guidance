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
using project_guidance.Services;
using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace project_guidance.Pages
{
    public sealed partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();

            contentFrame.Navigate(typeof(OverviewPage));

            if (!SessionManager.IsAdmin)
            {
                usersSelectorBarItem.Visibility = Visibility.Collapsed;
            }
        }

        private void contentSelectorBar_SelectionChanged(
            SelectorBar sender,
            SelectorBarSelectionChangedEventArgs args)
        {
            SelectorBarItem selectedItem = sender.SelectedItem;

            if (selectedItem == overviewSelectorBarItem)
            {
                contentFrame.Navigate(typeof(OverviewPage));
            }
            else if (selectedItem == detailSelectorBarItem)
            {
                contentFrame.Navigate(typeof(DetailPage));
            }
            else if (selectedItem == usersSelectorBarItem)
            {
                contentFrame.Navigate(typeof(UserOverviewPage));
            }
        }
    }
}

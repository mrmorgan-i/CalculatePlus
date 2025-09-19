using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;

namespace CalculatePlus.Views
{
    public partial class GraphingView : UserControl
    {
        public GraphingView()
        {
            InitializeComponent();
            WebView.NavigationCompleted += WebView_NavigationCompleted;
        }

        private void WebView_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (e.IsSuccess)
            {
                // Page loaded successfully
                WebView.Visibility = Visibility.Visible;
                ErrorDisplay.Visibility = Visibility.Collapsed;
            }
            else
            {
                // An error occurred, show custom message
                WebView.Visibility = Visibility.Collapsed;
                ErrorDisplay.Visibility = Visibility.Visible;
            }
        }
        private void RetryButton_Click(object? sender, RoutedEventArgs e)
        {
            WebView.Reload();
        }
    }
}
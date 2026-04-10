using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System.Drawing;

namespace AvaloniaApplication2.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public void UpdatePrice(object sender, RoutedEventArgs e)
        {
            var smallRadio = this.FindControl<RadioButton>("SmallRadio");
            var mediumRadio = this.FindControl<RadioButton>("MediumRadio");
            var maxRadio = this.FindControl<RadioButton>("MaxRadio");
            var cheeseCheck = this.FindControl<CheckBox>("CheeseCheck");
            var baconCheck = this.FindControl<CheckBox>("BaconCheck");
            var priceText = this.FindControl<TextBlock>("PriceText");
            var lastNameBox = this.FindControl<TextBox>("LastNameBox");

            if (priceText == null) return;

            int price = 0;

            if (smallRadio?.IsChecked == true)
                price = 250;
            else if (mediumRadio?.IsChecked == true)
                price = 350;
            else if (maxRadio?.IsChecked == true)
                price = 600;

            if (cheeseCheck?.IsChecked == true)
                price += 50;
            if (baconCheck?.IsChecked == true)
                price += 70;

            string lastName = string.IsNullOrWhiteSpace(lastNameBox?.Text)
                ? "Гость"
                : lastNameBox.Text;


            priceText.Text = $"{lastName}, Total: {price} Rub";
        }
    }
}
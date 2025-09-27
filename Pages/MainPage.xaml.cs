using lab3.Models;
using lab3.PageModels;

namespace lab3.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
        private void OnButton1Clicked(object sender, EventArgs e)
        {
            DescriptionLabel.Text = "Button Menu 1 pressed";
        }
        private void OnButton2Clicked(object sender, EventArgs e)
        {
            DescriptionLabel.Text = "Button Menu 2 pressed";
        }
        private void OnButton3Clicked(object sender, EventArgs e)
        {
            DescriptionLabel.Text = "Button Menu 3 pressed";
        }
    }
}
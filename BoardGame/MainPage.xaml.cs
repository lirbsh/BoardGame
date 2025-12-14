using BoardGame.ViewModels;

namespace BoardGame
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        protected override void OnSizeAllocated(double width, double height)
        {
            BindingContext = new MainPageVM(grdBoard, width * 0.95);
        }
    }
}

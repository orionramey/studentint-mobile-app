using StudentINT.Pages;

namespace StudentINT
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Build NavigationPage with explicit property assignment.
            // Do NOT use object-initializer syntax — it causes CS0103 in some VS versions.
            var nav = new NavigationPage(new TermsPage());
            nav.BarBackgroundColor = Color.FromArgb("#1A1A2E");
            nav.BarTextColor = Colors.White;
            MainPage = nav;
        }
    }
}

using StudentINT.Services;
using StudentINT.Models;

namespace StudentINT.Pages
{
    public partial class TermsPage : ContentPage
    {
        private readonly Database _db = Database.Instance;

        public TermsPage()
        {
            InitializeComponent();
        }

        // Refresh every time this page appears (after add/edit/delete)
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadTermsAsync();
        }

        #region UI Builders

        private async Task LoadTermsAsync()
        {
            var terms = await _db.GetTermsAsync();

            CurrentStack.Children.Clear();
            UpcomingStack.Children.Clear();
            CompletedStack.Children.Clear();

            bool hasAny = false;

            foreach (var term in terms)
            {
                var card = BuildCard(term);
                switch (term.Status)
                {
                    case "In Progress":
                        CurrentStack.Children.Add(card);
                        break;
                    case "Completed":
                        CompletedStack.Children.Add(card);
                        break;
                    default:
                        UpcomingStack.Children.Add(card);
                        break;
                }
                hasAny = true;
            }

            LblEmpty.IsVisible = !hasAny;
            LblCurrentHeader.IsVisible = CurrentStack.Children.Count > 0;
            LblUpcomingHeader.IsVisible = UpcomingStack.Children.Count > 0;
            LblCompletedHeader.IsVisible = CompletedStack.Children.Count > 0;
        }

        #endregion

        #region Card Builder (Term, Status, Dates, Course Count)

        private Frame BuildCard(Term term)
        {
            var (bg, fg) = term.Status switch
            {
                "In Progress" => ("#4CAF50", "#FFFFFF"),
                "Completed" => ("#757575", "#FFFFFF"),
                _ => ("#1565C0", "#FFFFFF")   // Upcoming
            };

            var badge = new Frame
            {
                BackgroundColor = Color.FromArgb(bg),
                CornerRadius = 12,
                Padding = new Thickness(10, 4),
                HasShadow = false,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.End,
                Content = new Label
                {
                    Text = term.Status,
                    TextColor = Color.FromArgb(fg),
                    FontSize = 11,
                    FontAttributes = FontAttributes.Bold
                }
            };

            var info = new VerticalStackLayout { Spacing = 4 };
            info.Children.Add(new Label
            {
                Text = term.Title,
                FontSize = 17,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1A1A2E")
            });
            info.Children.Add(new Label
            {
                Text = $"Duration: {term.StartDate:MM-dd-yyyy} — {term.EndDate:MM-dd-yyyy}",
                FontSize = 13,
                TextColor = Color.FromArgb("#777777")
            });
            info.Children.Add(new Label
            {
                Text = $"Courses: {term.CourseCount} Course{(term.CourseCount == 1 ? "" : "s")}",
                FontSize = 13,
                TextColor = Color.FromArgb("#777777")
            });

            var row = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto)
                }
            };
            row.Children.Add(info);
            Grid.SetColumn(info, 0);
            row.Children.Add(badge);
            Grid.SetColumn(badge, 1);

            var card = new Frame
            {
                BackgroundColor = Colors.White,
                CornerRadius = 14,
                Padding = new Thickness(16, 14),
                HasShadow = true,
                Content = row
            };

            // Tap opens TermCoursesPage for selected term
            var tap = new TapGestureRecognizer();
            tap.Tapped += async (s, e) =>
                await Navigation.PushAsync(new TermCoursesPage(term));
            card.GestureRecognizers.Add(tap);

            return card;
        }

        #endregion

        #region Event Handlers

        private async void OnAddTermClicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new NavigationPage(new TermFormPage(null)));
        }

        private async void OnSeedClicked(object sender, EventArgs e)
        {
            bool ok = await DisplayAlert(
                "Seed Evaluation Data",
                "This clears ALL data and inserts the C6 evaluation record (Anika Patel). Continue?",
                "Yes, Seed", "Cancel");
            if (!ok) return;
            await _db.SeedAsync();
            await LoadTermsAsync();
            await DisplayAlert("Done", "Seed data loaded successfully.", "OK");
        }
    }
    #endregion
}
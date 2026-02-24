using StudentINT.Services;
using StudentINT.Models;

namespace StudentINT.Pages
{
    public partial class TermCoursesPage : ContentPage
    {
        private readonly Database _db = Database.Instance;
        private Term _term;

        public TermCoursesPage(Term term)
        {
            InitializeComponent();
            _term = term;
            LblNavTitle.Text = $"{term.Title} — Courses";
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await RefreshAsync();
        }

        #region UI Builders

        private async Task RefreshAsync()
        {
            LblTermDates.Text = $"{_term.StartDate:MM-dd-yyyy}  —  {_term.EndDate:MM-dd-yyyy}";
            LblTermStatus.Text = _term.Status;

            var courses = await _db.GetCoursesForTermAsync(_term.Id);

            CoursesStack.Children.Clear();
            LblEmpty.IsVisible = courses.Count == 0;

            // Enforce 6-course limit
            bool atLimit = courses.Count >= 6;
            BtnAddCourse.IsEnabled = !atLimit;
            BtnAddCourse.Opacity = atLimit ? 0.4 : 1.0;
            BtnAddCourse.Text = atLimit ? "Maximum 6 Courses Reached" : "+ Add Course";

            foreach (var course in courses)
                CoursesStack.Children.Add(BuildCard(course));
        }

        #endregion

        #region UI - Card Builder

        private Frame BuildCard(Course course)
        {
            var badgeBg = course.Status switch
            {
                "In Progress" => "#4CAF50",
                "Completed"   => "#757575",
                "Dropped"     => "#D32F2F",
                _             => "#FF9800"   // Plan to Take
            };

            var badge = new Frame
            {
                BackgroundColor = Color.FromArgb(badgeBg),
                CornerRadius = 10,
                Padding = new Thickness(10, 4),
                HasShadow = false,
                HorizontalOptions = LayoutOptions.Start,
                Content = new Label
                {
                    Text = course.Status,
                    TextColor = Colors.White,
                    FontSize = 11,
                    FontAttributes = FontAttributes.Bold
                }
            };

            #endregion

            #region UI - Card Components 

            var info = new VerticalStackLayout { Spacing = 6 };
            info.Children.Add(new Label
            {
                Text = course.Title,
                FontSize = 15,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1A1A2E"),
                LineBreakMode = LineBreakMode.WordWrap
            });
            info.Children.Add(badge);
            info.Children.Add(new Label
            {
                Text = $"Duration: {course.StartDate:MM-dd-yyyy} — {course.EndDate:MM-dd-yyyy}",
                FontSize = 13,
                TextColor = Color.FromArgb("#777777")
            });
            info.Children.Add(new Label
            {
                Text = $"Instructor: {course.InstructorName}",
                FontSize = 13,
                TextColor = Color.FromArgb("#777777")
            });

            var card = new Frame
            {
                BackgroundColor = Colors.White,
                CornerRadius = 14,
                Padding = new Thickness(16, 14),
                HasShadow = true,
                Content = info
            };

            var tap = new TapGestureRecognizer();
            tap.Tapped += async (_, _) => await Navigation.PushAsync(new CoursePage(course, _term));
            card.GestureRecognizers.Add(tap);

            return card;
        }

        #endregion

        #region Event Handlers

        private async void OnAddCourseClicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new NavigationPage(new CourseFormPage(null, _term.Id)));
        }

        private async void OnEditTermClicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new NavigationPage(new TermFormPage(_term)));
        }
    }
        #endregion

}
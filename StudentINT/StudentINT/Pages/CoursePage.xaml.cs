using StudentINT.Services;
using StudentINT.Models;

namespace StudentINT.Pages
{
    public partial class CoursePage : ContentPage
    {
        private readonly Database _db = Database.Instance;
        private Course _course;
        private readonly Term _term;

        public CoursePage(Course course, Term term)
        {
            InitializeComponent();
            _course = course;
            _term = term;
        }

        #region Lifecycle - Refresh data every time page appears

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Reload course in case it was edited
            var all = await _db.GetCoursesForTermAsync(_term.Id);
            var refreshed = all.FirstOrDefault(c => c.Id == _course.Id);
            if (refreshed != null) _course = refreshed;

            PopulateFields();
            await LoadAssessmentsAsync();
        }

        #endregion

        #region UI - Populate course details

        private void PopulateFields()
        {
            LblNavTitle.Text = _course.Title;
            LblCourseName.Text = _course.Title;
            LblDuration.Text = $"{_course.StartDate:MM-dd-yyyy}  —  {_course.EndDate:MM-dd-yyyy}";
            LblNotif.Text = _course.NotificationsEnabled
                                        ? "Enabled for start/end dates"
                                        : "Disabled";
            LblInstructorName.Text = _course.InstructorName;
            LblPhone.Text = _course.InstructorPhone;
            LblEmail.Text = _course.InstructorEmail;
            EditorNotes.Text = _course.Notes;

            // Status badge
            var (bg, label) = _course.Status switch
            {
                "In Progress" => ("#4CAF50", "In Progress"),
                "Completed" => ("#757575", "Completed"),
                "Dropped" => ("#D32F2F", "Dropped"),
                _ => ("#FF9800", "Plan to Take")
            };
            StatusBadge.BackgroundColor = Color.FromArgb(bg);
            LblStatus.Text = label;
        }

        #endregion

        #region UI - Populate Assessment List

        private async Task LoadAssessmentsAsync()
        {
            var list = await _db.GetAssessmentsForCourseAsync(_course.Id);

            AssessmentsStack.Children.Clear();
            LblAssessmentHeader.Text = $"ASSESSMENTS ({list.Count}/2)";
            BtnAddAssessment.IsVisible = list.Count < 2;

            foreach (var a in list)
                AssessmentsStack.Children.Add(BuildAssessmentRow(a));
        }

        private Frame BuildAssessmentRow(Assessment a)
        {
            var (typeBg, typeFg) = a.Type == "Objective"
                ? ("#E3F2FD", "#1565C0")
                : ("#EDE7F6", "#4527A0");

            var typeBadge = new Frame
            {
                BackgroundColor = Color.FromArgb(typeBg),
                CornerRadius = 6,
                Padding = new Thickness(8, 3),
                HasShadow = false,
                HorizontalOptions = LayoutOptions.Start,
                Content = new Label
                {
                    Text = a.Type,
                    TextColor = Color.FromArgb(typeFg),
                    FontSize = 11,
                    FontAttributes = FontAttributes.Bold
                }
            };

            var info = new VerticalStackLayout { Spacing = 4 };
            info.Children.Add(new Label
            {
                Text = a.Title,
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1A1A2E"),
                LineBreakMode = LineBreakMode.WordWrap
            });
            info.Children.Add(typeBadge);
            info.Children.Add(new Label
            {
                Text = $"Due: {a.EndDate:MM-dd-yyyy}",
                FontSize = 12,
                TextColor = Color.FromArgb("#777777")
            });
            info.Children.Add(new Label
            {
                Text = a.NotificationsEnabled ? "Notifications on" : "Notifications off",
                FontSize = 12,
                TextColor = Color.FromArgb("#777777")
            });

            var row = new Frame
            {
                BackgroundColor = Color.FromArgb("#F5F5FF"),
                CornerRadius = 10,
                Padding = new Thickness(14, 10),
                HasShadow = false,
                BorderColor = Color.FromArgb("#DDDDEE"),
                Content = info
            };

            // Tap ? edit assessment
            var tap = new TapGestureRecognizer();
            tap.Tapped += async (_, _) =>
                await Navigation.PushModalAsync(new NavigationPage(new AssessmentFormPage(a, _course.Id)));
            row.GestureRecognizers.Add(tap);

            return row;
        }

        #endregion

        #region Event Handlers

        private async void OnEditCourseClicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new NavigationPage(new CourseFormPage(_course, _term.Id)));
        }

        private async void OnAddAssessmentClicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new NavigationPage(new AssessmentFormPage(null, _course.Id)));
        }

        private async void OnSaveNotesClicked(object sender, EventArgs e)
        {
            _course.Notes = EditorNotes.Text?.Trim() ?? "";
            await _db.SaveCourseAsync(_course);
            await DisplayAlert("Saved", "Notes saved successfully.", "OK");
        }

        private async void OnShareNotesClicked(object sender, EventArgs e)
        {
            var notes = EditorNotes.Text?.Trim();
            if (string.IsNullOrEmpty(notes))
            {
                await DisplayAlert("No Notes", "There are no notes to share.", "OK");
                return;
            }

            // MAUI built-in share — no extra NuGet needed
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Title = $"Notes — {_course.Title}",
                Text = notes
            });
        }

        #endregion
    }
}
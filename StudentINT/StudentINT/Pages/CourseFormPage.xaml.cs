using Plugin.LocalNotification;
using StudentINT.Services;
using StudentINT.Models;

namespace StudentINT.Pages
{
    /// <summary>
    /// Modal form to add or edit a Course.
    /// Pass null for a new course. termId is required for new courses.
    /// </summary>
    public partial class CourseFormPage : ContentPage
    {
        #region database and Course reference

        private readonly Database _db = Database.Instance;
        private readonly Course? _editing;
        private readonly int _termId;

        public CourseFormPage(Course? editing, int termId)
        {
            InitializeComponent();
            _editing = editing;
            _termId = termId;

            if (editing != null)
            {
                // Edit mode
                LblPageTitle.Text = "Edit Course";
                EntryName.Text = editing.Title;
                DpStart.Date = editing.StartDate;
                DpEnd.Date = editing.EndDate;
                PickerStatus.SelectedItem = editing.Status;
                EntryInstructorName.Text = editing.InstructorName;
                EntryPhone.Text = editing.InstructorPhone;
                EntryEmail.Text = editing.InstructorEmail;
                EditorNotes.Text = editing.Notes;
                SwitchNotif.IsToggled = editing.NotificationsEnabled;
                BtnSave.Text = "Save Changes";
                BtnDelete.IsVisible = true;
            }
            else
            {
                // Add mode defaults
                DpStart.Date = DateTime.Today;
                DpEnd.Date = DateTime.Today.AddMonths(3);
                PickerStatus.SelectedItem = "Plan to Take";
            }
        }

        #endregion

        #region event handlers

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            // Validators
            if (string.IsNullOrWhiteSpace(EntryName.Text))
            {
                await DisplayAlert("Required", "Course name cannot be empty.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(EntryInstructorName.Text))
            {
                await DisplayAlert("Required", "Instructor name cannot be empty.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(EntryPhone.Text))
            {
                await DisplayAlert("Required", "Instructor phone number cannot be empty.", "OK");
                return;
            }
            // Email validator — **must** contain @ and at least one dot after @
            var email = EntryEmail.Text?.Trim() ?? "";
            var atIdx = email.IndexOf('@');
            if (atIdx < 1 || !email[(atIdx + 1)..].Contains('.'))
            {
                await DisplayAlert("Invalid Email", "Please enter a valid instructor email address.", "OK");
                return;
            }
            if (DpEnd.Date < DpStart.Date)
            {
                await DisplayAlert("Invalid Dates", "End date must be on or after start date.", "OK");
                return;
            }

            // Save to database
            var course = _editing ?? new Course { TermId = _termId };
            course.Title = EntryName.Text.Trim();
            course.StartDate = DpStart.Date;
            course.EndDate = DpEnd.Date;
            course.Status = PickerStatus.SelectedItem?.ToString() ?? "Plan to Take";
            course.InstructorName = EntryInstructorName.Text.Trim();
            course.InstructorPhone = EntryPhone.Text.Trim();
            course.InstructorEmail = email;
            course.Notes = EditorNotes.Text?.Trim() ?? "";
            course.NotificationsEnabled = SwitchNotif.IsToggled;

            await _db.SaveCourseAsync(course);

            // Schedule notifications
            if (course.NotificationsEnabled)
                ScheduleNotifications(course);

            await Navigation.PopModalAsync();
        }

        #endregion

        #region Notifications
        private static void ScheduleNotifications(Course course)
        {
            try
            {
                if (course.StartDate.Date >= DateTime.Today)
                {
                    LocalNotificationCenter.Current.Show(new NotificationRequest
                    {
                        NotificationId = course.Id * 10,
                        Title = "Course Starting",
                        Description = $"{course.Title} starts today!",
                        Schedule = new NotificationRequestSchedule
                        {
                            NotifyTime = course.StartDate.Date.AddHours(8)
                        }
                    });
                }

                if (course.EndDate.Date >= DateTime.Today)
                {
                    LocalNotificationCenter.Current.Show(new NotificationRequest
                    {
                        NotificationId = course.Id * 10 + 1,
                        Title = "Course Ending",
                        Description = $"{course.Title} ends today!",
                        Schedule = new NotificationRequestSchedule
                        {
                            NotifyTime = course.EndDate.Date.AddHours(8)
                        }
                    });
                }
            }
            catch
            {
                // Notifications may silently fail in emulators — that is acceptable.
            }
        }

        #endregion

        #region Event handler for delete button (only visible in edit mode)

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (_editing == null) return;

            bool confirmed = await DisplayAlert(
                "Delete Course",
                $"Delete \"{_editing.Title}\" and all its assessments? This cannot be undone.",
                "Delete", "Cancel");
            if (!confirmed) return;

            await _db.DeleteCourseAsync(_editing);
            await Navigation.PopModalAsync();
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }
        #endregion
    }
}
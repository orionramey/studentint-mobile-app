using Plugin.LocalNotification;
using StudentINT.Services;
using StudentINT.Models;

namespace StudentINT.Pages
{
    /// <summary>
    /// Modal form to add or edit an Assessment.
    /// Pass null for a new assessment. courseId required for new records.
    /// </summary>

    public partial class AssessmentFormPage : ContentPage
    {
        #region database and Assessment reference

        private readonly Database _db = Database.Instance;
        private readonly Assessment? _editing;
        private readonly int _courseId;

        public AssessmentFormPage(Assessment? editing, int courseId)
        {
            InitializeComponent();
            _editing = editing;
            _courseId = courseId;

            if (editing != null)
            {
                // Edit mode
                LblPageTitle.Text = "Edit Assessment";
                EntryName.Text = editing.Title;
                PickerType.SelectedItem = editing.Type;
                DpStart.Date = editing.StartDate;
                DpEnd.Date = editing.EndDate;
                SwitchNotif.IsToggled = editing.NotificationsEnabled;
                BtnSave.Text = "Save Changes";
                BtnDelete.IsVisible = true;
            }
            else
            {
                // Add mode defaults
                PickerType.SelectedItem = "Objective";
                DpStart.Date = DateTime.Today;
                DpEnd.Date = DateTime.Today.AddMonths(3);
            }
        }

        #endregion

        #region Event Handlers

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(EntryName.Text))
            {
                await DisplayAlert("Required", "Assessment name cannot be empty.", "OK");
                return;
            }
            if (PickerType.SelectedItem == null)
            {
                await DisplayAlert("Required", "Please select an assessment type.", "OK");
                return;
            }
            if (DpEnd.Date < DpStart.Date)
            {
                await DisplayAlert("Invalid Dates", "End date must be on or after start date.", "OK");
                return;
            }

            var assessment = _editing ?? new Assessment { CourseId = _courseId };
            assessment.Title = EntryName.Text.Trim();
            assessment.Type = PickerType.SelectedItem.ToString()!;
            assessment.StartDate = DpStart.Date;
            assessment.EndDate = DpEnd.Date;
            assessment.NotificationsEnabled = SwitchNotif.IsToggled;

            await _db.SaveAssessmentAsync(assessment);

            if (assessment.NotificationsEnabled)
                ScheduleNotifications(assessment);

            await Navigation.PopModalAsync();
        }

        private static void ScheduleNotifications(Assessment a)
        {
            try
            {
                if (a.StartDate.Date >= DateTime.Today)
                {
                    LocalNotificationCenter.Current.Show(new NotificationRequest
                    {
                        NotificationId = a.Id * 100 + 10,
                        Title = "Assessment Starting",
                        Description = $"{a.Title} ({a.Type}) starts today!",
                        Schedule = new NotificationRequestSchedule
                        {
                            NotifyTime = a.StartDate.Date.AddHours(8)
                        }
                    });
                }

                if (a.EndDate.Date >= DateTime.Today)
                {
                    LocalNotificationCenter.Current.Show(new NotificationRequest
                    {
                        NotificationId = a.Id * 100 + 11,
                        Title = "Assessment Due",
                        Description = $"{a.Title} ({a.Type}) is due today!",
                        Schedule = new NotificationRequestSchedule
                        {
                            NotifyTime = a.EndDate.Date.AddHours(8)
                        }
                    });
                }
            }
            catch
            {
                // Silently ignore notification failures in emulators.
            }
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (_editing == null) return;

            bool confirmed = await DisplayAlert(
                "Delete Assessment",
                $"Delete \"{_editing.Title}\"? This cannot be undone.",
                "Delete", "Cancel");
            if (!confirmed) return;

            await _db.DeleteAssessmentAsync(_editing);
            await Navigation.PopModalAsync();
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }

        #endregion
    }
}
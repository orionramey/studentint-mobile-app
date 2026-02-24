using StudentINT.Services;
using StudentINT.Models;

namespace StudentINT.Pages
{
    /// <summary>
    /// Modal form to add or edit a Term.
    /// Pass null for a new term, or an existing Term object to edit.
    /// </summary>
    public partial class TermFormPage : ContentPage
    {
        #region database and Term reference

        private readonly Database _db = Database.Instance;
        private readonly Term? _editing;

        #endregion

        #region Constructor: Set up form for add vs edit

        /// <summary>
        /// if editing is null, this page is in "Add" mode. Otherwise, it's in "Edit" mode and fields are pre-filled with the term's data.
        /// </summary>
        /// <param name="editing"></param>
        public TermFormPage(Term? editing)
        {
            InitializeComponent();
            _editing = editing;

            if (editing != null)
            {
                // Edit mode — pre-fill fields
                LblPageTitle.Text = "Edit Term";
                EntryTitle.Text = editing.Title;
                DpStart.Date = editing.StartDate;
                DpEnd.Date = editing.EndDate;
                PickerStatus.SelectedItem = editing.Status;
                BtnSave.Text = "Save Changes";
                BtnDelete.IsVisible = true;
            }
            else
            {
                // Add mode — set defaults
                DpStart.Date = DateTime.Today;
                DpEnd.Date = DateTime.Today.AddMonths(6);
                PickerStatus.SelectedItem = "Upcoming";
            }
        }

        #endregion

        #region Event Handlers

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(EntryTitle.Text))
            {
                await DisplayAlert("Required", "Please enter a term name.", "OK");
                return;
            }
            if (DpEnd.Date < DpStart.Date)
            {
                await DisplayAlert("Invalid Dates", "End date must be on or after start date.", "OK");
                return;
            }

            var term = _editing ?? new Term();
            term.Title = EntryTitle.Text.Trim();
            term.StartDate = DpStart.Date;
            term.EndDate = DpEnd.Date;
            term.Status = PickerStatus.SelectedItem?.ToString() ?? "Upcoming";

            await _db.SaveTermAsync(term);
            await Navigation.PopModalAsync();
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (_editing == null) return;

            bool confirmed = await DisplayAlert(
                "Delete Term",
                $"Delete \"{_editing.Title}\" and all its courses and assessments? This cannot be undone.",
                "Delete", "Cancel");
            if (!confirmed) return;

            await _db.DeleteTermAsync(_editing);
            await Navigation.PopModalAsync();
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }
    }

    #endregion
}




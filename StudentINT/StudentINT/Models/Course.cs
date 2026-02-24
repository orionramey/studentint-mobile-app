using SQLite;

namespace StudentINT.Models
{
    public class Course
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int TermId { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime StartDate { get; set; } = DateTime.Today;

        public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(3);

        // Values: "Upcoming", "In Progress", "Completed"
        public string Status { get; set; } = "Plan to Take";

        public string InstructorName { get; set; } = string.Empty;

        public string InstructorPhone { get; set; } = string.Empty;

        public string InstructorEmail { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public bool NotificationsEnabled { get; set; } = true;
    }
}
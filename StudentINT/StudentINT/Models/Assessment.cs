using SQLite;

namespace StudentINT.Models
{
    public class Assessment
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int CourseId { get; set; }

        public string Title { get; set; } = string.Empty;

        //values: "Objective" , "Performance"
        public string Type { get; set; } = "Objective";

        public DateTime StartDate { get; set; } = DateTime.Today;

        // This is also the "Due Date" shown in the rubric!!!!
        public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(3);

        public bool NotificationsEnabled { get; set; } = true;
    }
}
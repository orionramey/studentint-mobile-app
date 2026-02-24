using SQLite;

namespace StudentINT.Models
{
    public class Term
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Values: "Upcoming", "In Progress", "Completed"
        public string Status { get; set; } = "Upcoming";

        // Not stored in DB, loaded seperately in Database.cs 
        [Ignore]
        public int CourseCount { get; set; }
    }
}
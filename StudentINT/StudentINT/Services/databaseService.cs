using SQLite;
using StudentINT.Models;

namespace StudentINT.Services
{
    public class Database
    {
        #region Singleton & Connection (Initialization and Access)

        // Singleton pattern to ensure **only** one instance of db exists
        private static Database? _instance;
        public static Database Instance => _instance ??= new Database();
        private Database() { }

        // Connection
        private SQLiteAsyncConnection? _conn;

        private async Task InitAsync()
        {
            if (_conn != null) return;
            var path = Path.Combine(FileSystem.AppDataDirectory, "studentint.db3");
            _conn = new SQLiteAsyncConnection(
                path,
                SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
            await _conn.CreateTableAsync<Term>();
            await _conn.CreateTableAsync<Course>();
            await _conn.CreateTableAsync<Assessment>();
        }

        #endregion

        #region Term Methods

        public async Task<List<Term>> GetTermsAsync()
        {
            await InitAsync();
            var terms = await _conn!.Table<Term>().ToListAsync();
            foreach (var t in terms)
                t.CourseCount = (await GetCoursesForTermAsync(t.Id)).Count;
            return terms;
        }

        public async Task SaveTermAsync(Term term)
        {
            await InitAsync();
            if (term.Id == 0)
                await _conn!.InsertAsync(term);
            else
                await _conn!.UpdateAsync(term);
        }

        public async Task DeleteTermAsync(Term term)
        {
            await InitAsync();
            // Cascade delete courses -> assessments
            var courses = await GetCoursesForTermAsync(term.Id);
            foreach (var c in courses)
                await DeleteCourseAsync(c);
            await _conn!.DeleteAsync(term);
        }

        #endregion

        #region Course Methods

        public async Task<List<Course>> GetCoursesForTermAsync(int termId)
        {
            await InitAsync();
            return await _conn!.Table<Course>().Where(c => c.TermId == termId).ToListAsync();
        }

        public async Task SaveCourseAsync(Course course)
        {
            await InitAsync();
            if (course.Id == 0)
                await _conn!.InsertAsync(course);
            else
                await _conn!.UpdateAsync(course);
        }

        public async Task DeleteCourseAsync(Course course)
        {
            await InitAsync();
            // Cascade delete assessments
            var assessments = await GetAssessmentsForCourseAsync(course.Id);
            foreach (var a in assessments)
                await _conn!.DeleteAsync(a);
            await _conn!.DeleteAsync(course);
        }

        #endregion

        #region Assessment Methods

        public async Task<List<Assessment>> GetAssessmentsForCourseAsync(int courseId)
        {
            await InitAsync();
            return await _conn!.Table<Assessment>().Where(a => a.CourseId == courseId).ToListAsync();
        }

        public async Task SaveAssessmentAsync(Assessment assessment)
        {
            await InitAsync();
            if (assessment.Id == 0)
                await _conn!.InsertAsync(assessment);
            else
                await _conn!.UpdateAsync(assessment);
        }

        public async Task DeleteAssessmentAsync(Assessment assessment)
        {
            await InitAsync();
            await _conn!.DeleteAsync(assessment);
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Clears all data and inserts the required C6 evaluation records.
        /// Instructor: Anika Patel | 555-123-4567 | anika.patel@strimeuniversity.edu
        /// </summary>
        public async Task SeedAsync()
        {
            await InitAsync();

            // Clear existing
            await _conn!.DeleteAllAsync<Assessment>();
            await _conn!.DeleteAllAsync<Course>();
            await _conn!.DeleteAllAsync<Term>();

            // Term
            var term = new Term
            {
                Title = "Spring 2026",
                StartDate = new DateTime(2026, 3, 1),
                EndDate = new DateTime(2026, 8, 31),
                Status = "In Progress"
            };
            await _conn!.InsertAsync(term);

            // Course
            var course = new Course
            {
                TermId = term.Id,
                Title = "Mobile Application Development Using C# - C971",
                StartDate = new DateTime(2026, 3, 1),
                EndDate = new DateTime(2026, 8, 31),
                Status = "In Progress",
                InstructorName = "Anika Patel",
                InstructorPhone = "555-123-4567",
                InstructorEmail = "anika.patel@strimeuniversity.edu",
                Notes = "Review rubric carefully. Complete wireframe before coding.",
                NotificationsEnabled = true
            };
            await _conn!.InsertAsync(course);

            // Objective Assessment
            await _conn!.InsertAsync(new Assessment
            {
                CourseId = course.Id,
                Title = "C971 Objective Assessment",
                Type = "Objective",
                StartDate = new DateTime(2026, 8, 1),
                EndDate = new DateTime(2026, 8, 31),
                NotificationsEnabled = true
            });

            // Performance Assessment
            await _conn!.InsertAsync(new Assessment
            {
                CourseId = course.Id,
                Title = "C971 Performance Assessment",
                Type = "Performance",
                StartDate = new DateTime(2026, 7, 1),
                EndDate = new DateTime(2026, 7, 31),
                NotificationsEnabled = true
            });
        }
        #endregion
    }
}





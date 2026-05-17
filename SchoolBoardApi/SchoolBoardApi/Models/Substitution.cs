namespace SchoolBoardApi.Models
{
    public class Substitution
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int LessonNumber { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string MissingTeacher { get; set; } = string.Empty;
        public string SubstituteTeacher { get; set; } = string.Empty;
        public string Room { get; set; } = string.Empty;
    }
}
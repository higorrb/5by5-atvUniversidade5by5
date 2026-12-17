namespace Universidade5by5.Model
{
    public class Enrollment
    {
        public int ID { get; set; }
        public int Year { get; set; }
        public int Semester { get; set; }
        public string Status { get; set; }
        public int StudentRA { get; set; }

        public Enrollment(int year, int semester, string status, int studentRA)
        {
            Year = year;
            Semester = semester;
            Status = status;
            StudentRA = studentRA;
        }

        public Enrollment(int id, int year, int semester, string status, int studentRA)
        {
            ID = id;
            Year = year;
            Semester = semester;
            Status = status;
            StudentRA = studentRA;
        }

        public override string ToString()
        {
            return $"""
                ID: {ID}
                ANO: {Year}
                Semestre: {Semester}
                Status: {Status}
                RA Do Aluno: {StudentRA}
                """;
        }
    }
}

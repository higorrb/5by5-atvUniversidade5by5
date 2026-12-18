namespace Universidade5by5.Model
{
    public class Course_Enrollment
    {
        public int ID { get; set; }
        public int Absences { get; set; }
        public decimal Grade1 { get; set; }
        public decimal Grade2 { get; set; }
        public decimal ReplacementGrade { get; set; }
        public decimal FinalAverage { get; set; }
        public string Situation { get; set; }
        public int EnrollmentID {  get; set; }
        public string Code { get; set; }

        public Course_Enrollment(int enrollmentID, string code)
        {
            EnrollmentID = enrollmentID;
            Code = code;
        }

        public Course_Enrollment(int iD, int absences, decimal grade1, decimal grade2, decimal replacementGrade, decimal finalAverage, string situation, int enrollmentID, string code)
        {
            ID = iD;
            Absences = absences;
            Grade1 = grade1;
            Grade2 = grade2;
            ReplacementGrade = replacementGrade;
            FinalAverage = finalAverage;
            Situation = situation;
            EnrollmentID = enrollmentID;
            Code = code;
        }

        public override string ToString()
        {
            return $"ID: {ID}\n" +
                   $"Código da disciplina: {Code}\n" +
                   $"Matrícula: {EnrollmentID}\n" +
                   $"Faltas: {Absences}\n" +
                   $"Nota 1: {Grade1}\n" +
                   $"Nota 2: {Grade2}\n" +
                   $"Nota substitutiva: {ReplacementGrade}\n" +
                   $"Média final: {FinalAverage}\n" +
                   $"Situação: {Situation}";
        }
    }
}

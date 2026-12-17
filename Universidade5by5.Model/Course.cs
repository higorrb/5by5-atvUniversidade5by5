namespace Universidade5by5.Model
{
    public class Course
    {
        public string SubjectCode { get; set; }
        public string Name { get; set; }
        public string Syllabus { get; set; }
        public int CourseHours { get; set; }

        public Course(string subjectCode, string name, string syllabus, int courseHours)
        {
            SubjectCode = subjectCode;
            Name = name;
            Syllabus = syllabus;
            CourseHours = courseHours;
        }

        public override string ToString()
        {
            return $"Código: {SubjectCode}\n" +
                   $"Nome: {Name}\n" +
                   $"Ementa: {Syllabus}\n" +
                   $"Carga Horária: {CourseHours} horas\n";
        }
    }
}
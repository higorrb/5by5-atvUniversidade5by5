namespace Universidade5by5.Model
{
    public class Course
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Syllabus { get; set; }
        public int CourseHours { get; set; }

        public Course(string code, string name, string syllabus, int courseHours)
        {
            Code = code;
            Name = name;
            Syllabus = syllabus;
            CourseHours = courseHours;
        }

        public override string ToString()
        {
            return $"Código: {Code}\n" +
                   $"Nome: {Name}\n" +
                   $"Ementa: {Syllabus}\n" +
                   $"Carga Horária: {CourseHours} horas\n";
        }
    }
}
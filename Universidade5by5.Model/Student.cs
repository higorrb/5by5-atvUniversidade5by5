namespace Universidade5by5.Model
{
    public class Student
    {
        public int RA { get; set; }
        public string Name { get; set; }
        public string CPF { get; set; }
        public List<Phone> Phones { get; set; } = new List<Phone>();

        public Student(int ra, string name, string cpf)
        {
            RA = ra;
            Name = name;
            CPF = cpf;

        }

        public override string ToString()
        {
            string result = $"RA: {RA}\n" +
                            $"Nome: {Name}\n" +
                            $"CPF: {CPF}\n";
            foreach (var p in Phones)
            {
                result += p.ToString() + "\n";
            }

            return result;
        }
    }
}

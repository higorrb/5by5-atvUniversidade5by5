namespace Universidade5by5.Model
{
    public class Phone(string n, string type)
    {
        public string Number { get; set; } = n;
        public string Type { get; set; } = type;

        public override string ToString()
        {
            return $"Numero: {Number}\n" +
                   $"Tipo: {Type}";
        }
    }
}
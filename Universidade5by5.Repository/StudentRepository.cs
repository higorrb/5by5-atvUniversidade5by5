using Microsoft.Data.SqlClient;
using Universidade5by5.Data;
using Universidade5by5.Model;

namespace Universidade5by5.Repository
{
    public class StudentRepository
    {
        public SqlConnection Connection { get; set; }

        public StudentRepository()
        {
            Connection = ConnectionDB.CreatreConnection();
        }

        public bool InsertStudent(Student student)
        {
            try
            {
                Connection.Open();

                //string query = "INSERT INTO Aluno (RA, Nome, CPF) VALUES (@RA, @Nome, @CPF)";
                //SqlCommand command = new SqlCommand(query, Connection);

                //SqlCommand command = new SqlCommand("SP_Cadastrar_Aluno", Connection);
                //command.CommandType = System.Data.CommandType.StoredProcedure;

                string query = "EXEC SP_Cadastrar_Aluno @pRA, @pNome, @pCPF, @pTelefone, @pTipoTelefone";
                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@pRA", student.RA);
                command.Parameters.AddWithValue("@pNome", student.Name);
                command.Parameters.AddWithValue("@pCPF", student.CPF);

                if (student.Phones.Count > 0)
                {
                    command.Parameters.AddWithValue("@pTelefone", student.Phones[0].Number);
                    command.Parameters.AddWithValue("@pTipoTelefone", student.Phones[0].Type);
                }
                else
                {
                    command.Parameters.AddWithValue("@pTelefone", DBNull.Value);
                    command.Parameters.AddWithValue("@pTipoTelefone", DBNull.Value);
                }

                command.ExecuteNonQuery();

                return true;
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();
            Student student = null;
            try
            {
                Connection.Open();
                string query = "SELECT a.RA, a.NOME, a.CPF, t.NUMERO, t.TIPO FROM ALUNO a " +
                    "LEFT JOIN TELEFONE t " +
                    "on t.fk_aluno = a.ra ";

                SqlCommand command = new SqlCommand(query, Connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int ra = reader.GetInt32(0);

                    //passa pela lista de alunos para ver se ja tem o mesmo cadastrado
                    student = students.Find(s => s.RA == ra);

                    //se for null, nao esta na lista e add o aluno
                    if (student == null)
                    {
                        string name = reader.GetString(1);
                        string cpf = reader.GetString(2);

                        student = new Student(ra, name, cpf);

                        students.Add(student);
                    }

                    //verifica se a terceira coluna do banco é DIFERENTE de NULL(numero), significa q tem telefone e vai add no aluno
                    if (!reader.IsDBNull(3))
                    {
                        string number = reader.GetString(3);
                        string phoneType = reader.GetString(4);

                        var phone = new Phone(number, phoneType);

                        //eu consigo add o fone depois q adicione ele na lista, modifico a variavel (student) q ja esta na lista
                        student.Phones.Add(phone);
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return students;
        }

        public Student GetStundent(int ra_aluno)
        {
            Student student = null;
            try
            {
                Connection.Open();
                string query = "SELECT a.RA, a.NOME, a.CPF, t.NUMERO, t.TIPO FROM ALUNO a " +
                    "LEFT JOIN TELEFONE t " +
                    "on t.fk_aluno = a.ra " +
                    "WHERE a.ra = @RA";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@RA", ra_aluno);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    if (student == null)
                    {
                        int ra = reader.GetInt32(0);
                        string name = reader.GetString(1);
                        string cpf = reader.GetString(2);

                        student = new Student(ra, name, cpf);
                    }
                    //verifica se a terceira coluna do banco é DIFERENTE de NULL(numero), significa q tem telefone e vai add no aluno
                    if (!reader.IsDBNull(3))
                    {
                        string number = reader.GetString(3);
                        string phoneType = reader.GetString(4);

                        var phone = new Phone(number, phoneType);
                        student.Phones.Add(phone);
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return student;
        }

        public bool UpdateStudent(Student student)
        {
            try
            {
                Connection.Open();

                string query = "UPDATE ALUNO SET nome = @Nome, cpf = @CPF WHERE ra = @RA";
                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@RA", student.RA);
                command.Parameters.AddWithValue("@Nome", student.Name);
                command.Parameters.AddWithValue("@CPF", student.CPF);

                command.ExecuteNonQuery();

                return true;
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public bool DeleteStudent(int ra)
        {
            try
            {
                Connection.Open();

                string query = "DELETE FROM TELEFONE WHERE fk_aluno = @RA " +
                               "DELETE FROM ALUNO WHERE ra = @RA";
                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@RA", ra);

                command.ExecuteNonQuery();

                return true;
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

    }

}


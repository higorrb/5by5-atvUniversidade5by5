using Microsoft.Data.SqlClient;
using Universidade5by5.Data;
using Universidade5by5.Model;

namespace Universidade5by5.Repository
{
    public class EnrollmentRepository
    {
        public SqlConnection Connection { get; set; }

        public EnrollmentRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertEnrollment(Enrollment enrollment)
        {
            try
            {
                Connection.Open();

                string query = "EXEC SP_CADASTRAR_MATRICULA @Ano, @Semestre, @Status, @RA";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@Ano", enrollment.Year);
                command.Parameters.AddWithValue("@Semestre", enrollment.Semester);
                command.Parameters.AddWithValue("@Status", enrollment.Status);
                command.Parameters.AddWithValue("@RA", enrollment.StudentRA);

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

        public List<Enrollment> GetAllEnrollments()
        {
            List<Enrollment> enrollments = new List<Enrollment>();

            try
            {
                Connection.Open();

                string query = "SELECT ID, Ano, Semestre, Status, FK_ALUNO FROM MATRICULA";

                SqlCommand command = new SqlCommand(query, Connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    int year = reader.GetInt32(1);
                    int semester = reader.GetInt32(2);
                    string status = reader.GetString(3);
                    int ra = reader.GetInt32(4);

                    Enrollment enrollment = new Enrollment(id, year, semester, status, ra);

                    enrollments.Add(enrollment);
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

            return enrollments;
        }

        public Enrollment GetEnrollmentByID(int Id)
        {

            Enrollment enrollment = null;
            try
            {
                Connection.Open();

                string query = "SELECT ID, Ano, Semestre, Status, fk_aluno " +
                               "FROM MATRICULA WHERE ID = @Id";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@Id", Id);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    int year = reader.GetInt32(1);
                    int semester = reader.GetInt32(2);
                    string status = reader.GetString(3);
                    int studentRA = reader.GetInt32(4);

                    enrollment = new Enrollment(id, year, semester, status, studentRA);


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
            return enrollment;

        }

        public List<Enrollment> GetEnrollmentByRA(int RA)
        {
            List<Enrollment> enrollments = new List<Enrollment>();

            try
            {
                Connection.Open();

                string query = "SELECT ID, Ano, Semestre, Status, FK_ALUNO " +
                               "FROM MATRICULA WHERE FK_ALUNO = @RA";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@RA", RA);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    int year = reader.GetInt32(1);
                    int semester = reader.GetInt32(2);
                    string status = reader.GetString(3);
                    int studentRA = reader.GetInt32(4);

                    Enrollment enrollment = new Enrollment(id, year, semester, status, studentRA);

                    enrollments.Add(enrollment);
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

            return enrollments;
        }

        public bool UpdateEnrollment(Enrollment enrollment)
        {
            try
            {
                Connection.Open();

                string query = "UPDATE MATRICULA SET " +
                               "Ano = @Ano, " +
                               "Semestre = @Semestre, " +
                               "Status = @Status, " +
                               "FK_ALUNO = @RA " +
                               "WHERE ID = @ID";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@ID", enrollment.ID);
                command.Parameters.AddWithValue("@Ano", enrollment.Year);
                command.Parameters.AddWithValue("@Semestre", enrollment.Semester);
                command.Parameters.AddWithValue("@Status", enrollment.Status);
                command.Parameters.AddWithValue("@RA", enrollment.StudentRA);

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

        public bool InactivateEnrollment(int id)
        {
            try
            {
                Connection.Open();

                string query = "UPDATE MATRICULA SET " +
                                "Status = @Status " +
                                "WHERE ID = @ID";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@ID", id);
                command.Parameters.AddWithValue("@Status", "I");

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

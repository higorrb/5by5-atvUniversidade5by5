
using Microsoft.Data.SqlClient;
using Universidade5by5.Data;
using Universidade5by5.Model;

namespace Universidade5by5.Repository
{
    public class CourseRepository
    {
        public SqlConnection Connection { get; set; }

        public CourseRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        // CADASTRAR DISCIPLINA
        public bool InsertCourse(Course course)
        {
            try
            {
                Connection.Open();

                string query = "INSERT INTO DISCIPLINA (Sigla, Nome, Ementa, Carga_horaria) " +
                               "VALUES (@Sigla, @Nome, @Ementa, @CargaHoraria)";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@Sigla", course.SubjectCode);
                command.Parameters.AddWithValue("@Nome", course.Name);
                command.Parameters.AddWithValue("@Ementa", course.Syllabus);
                command.Parameters.AddWithValue("@CargaHoraria", course.CourseHours);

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

        public List<Course> GetAllCourses()
        {
            List<Course> courses = new List<Course>();
            try
            {
                Connection.Open();

                string query = "SELECT Sigla, Nome, Ementa, Carga_horaria FROM DISCIPLINA";

                SqlCommand command = new SqlCommand(query, Connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string subjectCode = reader.GetString(0);
                    string name = reader.GetString(1);
                    string syllabus = reader.GetString(2);
                    int courseHours = reader.GetInt32(3);

                    Course course = new Course(subjectCode, name, syllabus, courseHours);

                    courses.Add(course);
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
            return courses;
        }

        public Course GetCourse(string subjectCode)
        {
            Course course = null;

            try
            {
                Connection.Open();

                string query = "SELECT Sigla, Nome, Ementa, Carga_horaria " +
                               "FROM DISCIPLINA WHERE Sigla = @Sigla";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@Sigla", subjectCode);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    string code = reader.GetString(0);
                    string name = reader.GetString(1);
                    string syllabus = reader.GetString(2);
                    int courseHours = reader.GetInt32(3);

                    course = new Course(code, name, syllabus, courseHours);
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

            return course;
        }

        public bool UpdateCourse(Course course)
        {
            try
            {
                Connection.Open();

                string query = "UPDATE DISCIPLINA SET Nome = @Nome, " +
                               "Ementa = @Ementa, " +
                               "Carga_horaria = @CargaHoraria " +
                               "WHERE Sigla = @Sigla";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@Sigla", course.SubjectCode);
                command.Parameters.AddWithValue("@Nome", course.Name);
                command.Parameters.AddWithValue("@Ementa", course.Syllabus);
                command.Parameters.AddWithValue("@CargaHoraria", course.CourseHours);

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

        public bool DeleteCourse(string subjectCode)
        {
            try
            {
                Connection.Open();

                string query = "DELETE FROM DISCIPLINA WHERE Sigla = @Sigla";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@Sigla", subjectCode);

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

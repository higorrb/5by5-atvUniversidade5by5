using Microsoft.Data.SqlClient;
using Universidade5by5.Data;
using Universidade5by5.Model;

namespace Universidade5by5.Repository
{
    public class Course_EnrollmentRepository
    {
        SqlConnection Connection { get; set; }

        public Course_EnrollmentRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertCourse_Enrollment(Course_Enrollment course_enrollment)
        {
            try
            {
                Connection.Open();


                string query = "EXEC SP_CADASTRAR_DISCIPLINA_MATRICULA @EnrollmentID, @CourseCode ";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@CourseCode", course_enrollment.Code);
                command.Parameters.AddWithValue("@EnrollmentId", course_enrollment.EnrollmentID);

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

        public bool UpdateGrade1(Course_Enrollment course_enrollment)
        {
            try
            {
                Connection.Open();

                string query = "UPDATE DISCIPLINA_MATRICULA " +
                               "SET NOTA1 = @Grade1 " +
                               "WHERE ID = @ID";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@ID", course_enrollment.ID);
                command.Parameters.AddWithValue("@Grade1", course_enrollment.Grade1);

                command.ExecuteNonQuery();

                CalculateSituation(course_enrollment.EnrollmentID);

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

        public bool UpdateGrade2(Course_Enrollment course_enrollment)
        {
            try
            {
                Connection.Open();

                string query = "UPDATE DISCIPLINA_MATRICULA " +
                               "SET NOTA2 = @Grade2 " +
                               "WHERE ID = @ID";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@ID", course_enrollment.ID);
                command.Parameters.AddWithValue("@Grade2", course_enrollment.Grade2);

                command.ExecuteNonQuery();

                CalculateSituation(course_enrollment.EnrollmentID);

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

        public bool UpdateAbsences(Course_Enrollment course_enrollment)
        {
            try
            {
                Connection.Open();

                string query = "UPDATE DISCIPLINA_MATRICULA " +
                               "SET FALTAS = @Absences " +
                               "WHERE ID = @ID";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@ID", course_enrollment.ID);
                command.Parameters.AddWithValue("@Absences", course_enrollment.Absences);

                command.ExecuteNonQuery();

                CalculateSituation(course_enrollment.EnrollmentID);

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

        public bool UpdateReplacementGrade(Course_Enrollment course_enrollment)
        {
            try
            {
                Connection.Open();

                string query = "UPDATE DISCIPLINA_MATRICULA " +
                               "SET SUB = @ReplacementGrade " +
                               "WHERE ID = @ID";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@ID", course_enrollment.ID);
                command.Parameters.AddWithValue("@ReplacementGrade", course_enrollment.ReplacementGrade);

                command.ExecuteNonQuery();

                CalculateSituation(course_enrollment.EnrollmentID);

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

        public void CalculateSituation(int enrollmentID) 
        {
            
            string query = "EXEC CALCULAR_DISCIPLINA_MATRICULA @ID";

            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("@ID", enrollmentID);

            command.ExecuteNonQuery();
       
        }

        public List<Course_Enrollment> GetAllCourse_Enrollment()
        {
            List<Course_Enrollment> course_enrollments = new List<Course_Enrollment>();

            try
            {
                Connection.Open();

                string query = "SELECT ID, FK_DISCIPLINA, FK_MATRICULA, NOTA1, NOTA2, SUB, FALTAS, MEDIA_FINAL, SITUACAO " +
                               "FROM DISCIPLINA_MATRICULA";

                SqlCommand command = new SqlCommand(query, Connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string courseCode = reader.GetString(1);
                    int enrollmentID = reader.GetInt32(2);
                    decimal grade1 = reader.GetDecimal(3);
                    decimal grade2 = reader.GetDecimal(4);
                    decimal replacementGrade = reader.GetDecimal(5);
                    int absences = reader.GetInt32(6);
                    decimal finalAverage = reader.GetDecimal(7);
                    string situation = reader.GetString(8);
              

                    Course_Enrollment course_enrollment = new Course_Enrollment(
                        id,
                        absences,
                        grade1,
                        grade2,
                        replacementGrade,
                        finalAverage,
                        situation,
                        enrollmentID,
                        courseCode
                    );

                    course_enrollments.Add(course_enrollment);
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

            return course_enrollments;
        }
    }
}

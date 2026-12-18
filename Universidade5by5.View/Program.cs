using Universidade5by5.Model;
using Universidade5by5.Repository;

Console.WriteLine("Hello, World!");

StudentRepository studentRepository = new StudentRepository();

//INSERIR ALUNO
//var s = new Student(44444,"jown wick","45645645645");
//var p = new Phone("9999999","residencial");
//s.Phones.Add(p);
//studentRepository.InsertStudent(s);

//IMPRIMIR TODOS OS ALUNOS
//var students = studentRepository.GetAllStudents();
//foreach (var student in students)
//{
//    Console.WriteLine(student);
//}

//IMPRIMIR ALUNO POR RA
//var student = studentRepository.GetStundent(123123122);
//Console.WriteLine(student);

//ALTERAR ALUNO
//var s = new Student(55555,"jhon jhon","4545454545");
//if(studentRepository.UpdateStudent(s))
//    Console.WriteLine("ALUNO ALTERADO");

//DELETAR ALUNO
//if (studentRepository.DeleteStudent(55555))
//    Console.WriteLine("ALUNO EXCLUIDO");

CourseRepository courseRepository = new CourseRepository();

// INSERIR DISCIPLINA
//var c = new Course("CA", "Ciencias Ambientais", "Conceitos CA", 30);
//courseRepository.InsertCourse(c);

// IMPRIMIR TODAS AS DISCIPLINAS
//var courses = courseRepository.GetAllCourses();
//foreach (var course in courses)
//{
//    Console.WriteLine(course);
//}

//IMPRIMIR DISCIPLINA PELA SIGLA
//var course = courseRepository.GetCourse("AL");
//Console.WriteLine(course);

//ALTERAR DISCIPLINA
//var c = new Course("AL", "Algoritmos",
//    "att ementa", 100);
//if (courseRepository.UpdateCourse(c))
//    Console.WriteLine("DISCIPLINA ALTERADA");

//DELETAR DISCIPLINA
//if (courseRepository.DeleteCourse("AL"))
//    Console.WriteLine("DISCIPLINA EXCLUIDA");

EnrollmentRepository enrollmentRepository = new EnrollmentRepository();

//INSERIR MATRICULA
//var m = new Enrollment(2026, 2, "A", 54321);
//enrollmentRepository.InsertEnrollment(m);

//IMPRIMIR TODAS AS MATRICULAS
//var matriculas = enrollmentRepository.GetAllEnrollments();
//foreach (var m in matriculas)
//{
//    Console.WriteLine(m);
//    Console.WriteLine();
//}

//IMPRIMIR MATRICULA PELO ID
//var m = enrollmentRepository.GetEnrollmentByID(3);
//Console.WriteLine(m);

//IMPRIMIR MATRICULA PELO RA
//var matriculas = enrollmentRepository.GetEnrollmentByRA(54321);
//foreach (var m in matriculas) { Console.WriteLine(m); }

//ALTERAR MATRICULA
//var m = new Enrollment(5, 2026, 2, "A", 54321);
//if (enrollmentRepository.UpdateEnrollment(m))
//    Console.WriteLine("MATRICULA ALTERADA");

//INATIVAR MATRICULA
//if (enrollmentRepository.InactivateEnrollment(5))
//    Console.WriteLine("MATRICULA INATIVADA");

Course_EnrollmentRepository course_enrollmentRepository = new Course_EnrollmentRepository();

//INSERIR MATRICULA
//var dm = new Course_Enrollment(3, "AL");
//course_enrollmentRepository.InsertCourse_Enrollment(dm);

//PEGA O ID Q VC QUER ATT
//dm.ID = 3;

//ATUALIZAR NOTA1
//dm.Grade1 = 8.5m;

//if (course_enrollmentRepository.UpdateGrade1(dm))
//    Console.WriteLine("NOTA 1 ATUALIZADA");

//ATUALIZAR NOTA2
//dm.Grade2 = 7;

//if (course_enrollmentRepository.UpdateGrade2(dm))
//    Console.WriteLine("NOTA 2 ATUALIZADA");

// ATUALIZAR NOTA SUBSTITUTIVA
//dm.ReplacementGrade = 9.0m;

//if (course_enrollmentRepository.UpdateReplacementGrade(dm))
//    Console.WriteLine("NOTA SUBSTITUTIVA ATUALIZADA");

//ATUALIZAR FALTAS
//dm.Absences = 2;

//if (course_enrollmentRepository.UpdateAbsences(dm))
//    Console.WriteLine("FALTAS ATUALIZADAS");

// IMPRIMIR TODAS AS DISCIPLINA-MATRICULA
//var course_enrollment = course_enrollmentRepository.GetAllCourse_Enrollment();
//foreach (var ce in course_enrollment)
//{
//    Console.WriteLine(ce);
//}
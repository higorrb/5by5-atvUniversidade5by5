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

// IMPRIMIR DISCIPLINA PELA SIGLA
//var course = courseRepository.GetCourse("AL");
//Console.WriteLine(course);

//ALTERAR DISCIPLINA
//var c = new Course("AL", "Algoritmos",
//    "att ementa", 100);
//if (courseRepository.UpdateCourse(c))
//    Console.WriteLine("DISCIPLINA ALTERADA");

// DELETAR DISCIPLINA
//if (courseRepository.DeleteCourse("AL"))
//    Console.WriteLine("DISCIPLINA EXCLUIDA");
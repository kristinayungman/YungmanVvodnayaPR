// See https://aka.ms/new-console-template for more information
using yungmanВводнаяПР;
//Student student;
List<Student> students = new List<Student>();
string st="a";
st.Contains("Стоп");
for(int i=0; i < st.Length; i++)
{
 Console.WriteLine($"Введите имя {i+1} студента");
    string name= Console.ReadLine();
    Console.WriteLine($"Введите возраст {i + 1} студента");
    int age=Convert.ToInt32(Console.ReadLine());
    Student newstudent = new Student()
    {
        Name = name,
        Age = age
    };
    students.Add(newstudent);
   /* students.Add(name);
    students.Add(age);*/
   // students.Add(new Student { Name=name, Age=age });

}
Console.WriteLine("Студенты");
foreach(Student stud  in students)
{
  Console.WriteLine($"Имя {stud.Name} Возраст {stud.Age}");
}






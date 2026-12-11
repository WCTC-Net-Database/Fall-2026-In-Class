Dictionary<string, string> johnGrades = new Dictionary<string, string>();
johnGrades.Add("English", "A");
johnGrades.Add("Math", "B");
johnGrades.Add("Science", "A");

Dictionary<string, string> janeGrades = new Dictionary<string, string>();
janeGrades.Add("English", "B");
janeGrades.Add("Math", "A");
janeGrades.Add("Science", "B");

// Store all the grades for a student in a Dictionary, where the key is the Student Name and the key/value is the class name and the grade.
Dictionary<string, Dictionary<string, string>> student = new Dictionary<string, Dictionary<string, string>>();
student.Add("John", johnGrades);
student.Add("Jane", janeGrades);

foreach (var kvpStudent in student)
{
    Console.WriteLine($"Student: {kvpStudent.Key}");
    foreach (var kvpGrades in kvpStudent.Value)
    {
        Console.WriteLine($"\tClass: {kvpGrades.Key}, Grade: {kvpGrades.Value}");
    }
}


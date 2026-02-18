namespace InstituteApp;

class Program {
    static void Main(string[] args) {
        Console.WriteLine($"ВФ Волгу");
        Console.WriteLine($"Группа ПМИ-231");
        Console.WriteLine();
        Student Alex = new Student("Александра", "Вредная", 20, "ПМИ-231");
        //Alex.FirstName = "Александра";
        //Alex.LastName = "Вредная";
        //Alex.Age = 20;
        //Alex.Group = "ПМИ-231";
        Alex.Introduce();
        Alex.Study();
    }
}
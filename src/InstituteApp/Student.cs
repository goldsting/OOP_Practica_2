namespace InstituteApp {
    class Student{
        public string FirstName;
        public string LastName;
        public int Age;
        public string Group;


        public Student(string firstname,string lastname, int age, string group) {
            FirstName = firstname;
            LastName = lastname;
            Age = age;
            Group = group;
        }

        public void Introduce() {
            Console.WriteLine($"Привет, меня зовут {FirstName} {LastName}");
            Console.WriteLine($"Мне {Age} лет, я учусь в группе {Group}");
        }

        public void Study () {
            Console.WriteLine($"{FirstName} изучает ООПу");
        }

    }
}
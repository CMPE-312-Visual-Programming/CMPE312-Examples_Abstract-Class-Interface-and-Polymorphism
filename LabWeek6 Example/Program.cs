namespace LabWeek6_Example;

class Program
{
    static void Main(string[] args)
    {
        Person[] people = new Person[]
        {
            new Personel("Satoru Gojo", 28),
            new Student("Yuta Okkotsu", 17)
        };

        foreach (Person person in people)
        {
            person.Login();
        }

        IControlable controlPersonel = (Personel)people[0];
        controlPersonel.Control();
        ISaveable saveStudent = (Student)people[1];
        saveStudent.Save();
    }
}
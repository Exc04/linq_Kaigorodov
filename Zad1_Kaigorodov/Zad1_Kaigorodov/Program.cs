using Zad1_Kaigorodov;

List<Ludi> people = new List<Ludi>();


if (File.Exists("Ludi.txt"))
{
    using (StreamReader sr = new StreamReader("Ludi.txt"))
    {
        while (!sr.EndOfStream)
        {
            string line = sr.ReadLine();
            string[] parts = line.Split(' ');

            if (parts.Length >= 5)
            {
                people.Add(new Ludi { SurName = parts[0], Name = parts[1], Otchestvo = parts[2], Age = int.Parse(parts[3]), Weight = double.Parse(parts[4]) });
            }
        }
    }

    var youngPeople = from p in people
                      where p.Age < 40
                      select p;

    Console.WriteLine("Люди младше 40 лет:");
    foreach (var p in youngPeople)
    {
        Console.WriteLine($"{p.SurName} {p.Name} — {p.Age} лет");
    }
}
else
{
    Console.WriteLine("Файла нет.");
}

Console.ReadKey();
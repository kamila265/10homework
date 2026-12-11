using System;

namespace HobbyLibrary
{
    public class Person
    {
        public string Name { get; set; }
        public string Hobby { get; set; }

        public Person(string name, string hobby)
        {
            Name = name;
            Hobby = hobby;
        }

        // Реакция человека на событие
        public void ReactToEvent(string eventName)
        {
            Console.WriteLine($"[{Name}] Ого! Меня интересует '{Hobby}', поэтому я иду на '{eventName}'!");
        }
    }
}
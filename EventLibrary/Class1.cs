using System;
using System.Collections.Generic;
using System.Linq;

namespace EventLibrary
{
    public class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public int MissedEventsCount { get; set; } = 0; // Счетчик пропусков

        public Student(string name, string group)
        {
            Name = name;
            Group = group;
        }
    }

    public class EventManager
    {
        private List<Student> students = new List<Student>();
        
        // Событие, которое срабатывает при создании мероприятия
        public event Action<string, List<Student>> EventCreated;

        public void AddStudent(Student s) => students.Add(s);

        public void CreateEvent(string eventName, int countPerGroup)
        {
            var selectedStudents = new List<Student>();
            
            // Группируем студентов по группам
            var groups = students.GroupBy(s => s.Group);

            foreach (var group in groups)
            {
                // Сортируем группу по количеству пропусков 
                var candidates = group.OrderByDescending(s => s.MissedEventsCount).Take(countPerGroup);
                
                foreach (var student in candidates)
                {
                    selectedStudents.Add(student);
                    student.MissedEventsCount = 0; // Сбросили счетчик, так как он пошел на мероприятие
                }
            }

            // Вызываем событие, если есть подписчики
            EventCreated?.Invoke(eventName, selectedStudents);
        }
    }
}
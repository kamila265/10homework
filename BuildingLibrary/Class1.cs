using System.Collections.Generic;

namespace BuildingLibrary
{
    public class Building
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Конструктор internal 
        internal Building(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }

    public static class Creator
    {
        // Хеш-таблица 
        private static Dictionary<int, Building> buildings = new Dictionary<int, Building>();
        private static int nextId = 1;

        static Creator() { }

        // Перегруженный метод 1 
        public static Building CreateBuild(string name)
        {
            Building b = new Building(nextId++, name);
            buildings.Add(b.Id, b);
            return b;
        }

        // Перегруженный метод 2 
        public static Building CreateBuild(string name, int customId)
        {
            Building b = new Building(customId, name);
            buildings.Add(customId, b);
            return b;
        }

        // Удаление по ID
        public static bool RemoveBuild(int id)
        {
            return buildings.Remove(id);
        }
    }
}
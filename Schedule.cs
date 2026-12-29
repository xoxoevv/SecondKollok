using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Kollokvium.Models
{
    public class Schedule
    {
        public string Name { get; set; }
        public List<Lesson> Lessons { get; set; }

        public Schedule(string name)
        {
            Name = name;
            Lessons = new List<Lesson>();
        }

        public void Add(Lesson lesson)
        {
            Lessons.Add(lesson);
        }

        public void Save(string path)
        {
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public static Schedule Load(string path)
        {
            if (!File.Exists(path))
                return new Schedule("Факультет");

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<Schedule>(json);
        }
    }
}
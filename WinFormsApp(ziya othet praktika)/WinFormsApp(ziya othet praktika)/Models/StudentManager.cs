using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;

namespace WinFormsApp_ziya_othet_praktika_.Models
{
    public class StudentManager
    {
        public List<Student> Students { get; set; } = new List<Student>();

        public void AddStudent(Student student)
        {
            Students.Add(student);
        }

        public void RemoveStudent(Student student)
        {
            Students.Remove(student);
        }

        public List<Student> FindByName(string name)
        {
            return Students
                .Where(s => s.FullName.ToLower().Contains(name.ToLower()))
                .ToList();
        }

        public double GetAverageGrade()
        {
            if (Students.Count == 0)
                return 0;

            return Students.Average(s => s.Grade);
        }

        // ===== Сохранение/Загрузка =====
        public void SaveToFile(string filename)
        {
            string json = JsonSerializer.Serialize(Students);
            File.WriteAllText(filename, json);
        }

        public void LoadFromFile(string filename)
        {
            if (File.Exists(filename))
            {
                string json = File.ReadAllText(filename);
                Students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
            }
        }
    }
}




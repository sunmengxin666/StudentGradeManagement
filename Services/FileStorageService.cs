using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using StudentGradeManagement.Models;

namespace StudentGradeManagement.Services
{
    /// <summary>
    /// 负责学生数据的文件存储与读取（JSON格式）
    /// </summary>
    public static class FileStorageService
    {
        // 定义默认保存路径：应用程序目录下的 students.json
        private static readonly string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "students.json");

        /// <summary>
        /// 从文件加载学生列表，如果文件不存在则返回空列表
        /// </summary>
        public static List<Student> Load()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    Console.WriteLine("[提示] 数据文件不存在，将使用空列表。");
                    return new List<Student>();
                }

                string json = File.ReadAllText(FilePath);
                var students = JsonSerializer.Deserialize<List<Student>>(json);

                // 反序列化可能为 null，返回空列表
                return students ?? new List<Student>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"[警告] 数据文件格式错误：{ex.Message}");
                return new List<Student>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[错误] 加载数据失败：{ex.Message}");
                return new List<Student>();
            }
        }

        /// <summary>
        /// 保存学生列表到文件
        /// </summary>
        public static void Save(IEnumerable<Student> students)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(students, options);
                File.WriteAllText(FilePath, json);
                Console.WriteLine($"[成功] 数据已保存到 {FilePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[错误] 保存数据失败：{ex.Message}");
            }
        }
    }
}
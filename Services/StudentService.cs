using System;
using System.Collections.Generic;
using System.Linq;
using StudentGradeManagement.Models;
using StudentGradeManagement.Utils;

namespace StudentGradeManagement.Services
{
    /// <summary>
    /// 学生管理服务，提供增删改查、统计、排序等功能
    /// 数据存储在内存 List<Student> 中，后续可与文件持久化结合
    /// </summary>
    public class StudentService
    {
        // 私有集合，封装数据
        private List<Student> _students;

        public StudentService()
        {
            _students = new List<Student>();
        }

        /// <summary>
        /// 获取当前学生总数（只读）
        /// </summary>
        public int Count => _students.Count;

        /// <summary>
        /// 添加新学生，学号不能重复
        /// 返回 true 表示添加成功，false 表示学号已存在
        /// </summary>
        public bool AddStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            // 检查学号是否已经存在
            if (_students.Any(s => s.StudentId == student.StudentId))
            {
                Console.WriteLine($"[错误] 学号 {student.StudentId} 已存在，无法重复添加！");
                return false;
            }

            _students.Add(student);
            Console.WriteLine($"[成功] 学生 {student.Name}({student.StudentId}) 已添加。");
            return true;
        }

        /// <summary>
        /// 根据学号删除学生，返回被删除的学生对象，失败返回 null
        /// </summary>
        public Student DeleteStudent(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
                throw new ArgumentException("学号不能为空", nameof(studentId));

            var student = _students.FirstOrDefault(s => s.StudentId == studentId);
            if (student == null)
            {
                Console.WriteLine($"[错误] 未找到学号为 {studentId} 的学生。");
                return null;
            }

            _students.Remove(student);
            Console.WriteLine($"[成功] 学生 {student.Name}({studentId}) 已删除。");
            return student;
        }

        /// <summary>
        /// 根据学号修改学生信息（可修改姓名、成绩等）
        /// 返回 true 表示修改成功，false 表示未找到
        /// 支持传入可选参数，不修改的字段传入 null 或 -1
        /// </summary>
        public bool UpdateStudent(string studentId, string newName = null, double? newChinese = null, double? newMath = null, double? newEnglish = null)
        {
            if (string.IsNullOrWhiteSpace(studentId))
                throw new ArgumentException("学号不能为空", nameof(studentId));

            var student = _students.FirstOrDefault(s => s.StudentId == studentId);
            if (student == null)
            {
                Console.WriteLine($"[错误] 未找到学号为 {studentId} 的学生，修改失败。");
                return false;
            }

            // 依次修改非空字段
            if (!string.IsNullOrWhiteSpace(newName))
                student.Name = newName;
            if (newChinese.HasValue)
                student.ChineseScore = newChinese.Value;
            if (newMath.HasValue)
                student.MathScore = newMath.Value;
            if (newEnglish.HasValue)
                student.EnglishScore = newEnglish.Value;

            Console.WriteLine($"[成功] 学生 {student.StudentId} 信息已更新。");
            return true;
        }

        /// <summary>
        /// 按学号精确查询，返回 Student 对象，未找到返回 null
        /// </summary>
        public Student FindById(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
                throw new ArgumentException("学号不能为空", nameof(studentId));

            return _students.FirstOrDefault(s => s.StudentId == studentId);
        }

        /// <summary>
        /// 按姓名模糊查询（包含即匹配），返回列表
        /// </summary>
        public List<Student> FindByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<Student>();  // 返回空列表

            return _students
                .Where(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>
        /// 获取所有学生列表（按学号排序）
        /// </summary>
        public List<Student> GetAllStudents()
        {
            return _students
                .OrderBy(s => s.StudentId)
                .ToList();
        }

        // ============ 统计与排序功能 ============

        /// <summary>
        /// 统计信息：最高分、最低分、平均分等
        /// </summary>
        public void ShowStatistics()
        {
            if (_students.Count == 0)
            {
                Console.WriteLine("[提示] 系统中暂无学生数据，无法统计。");
                return;
            }

            double maxTotal = _students.Max(s => s.TotalScore);
            double minTotal = _students.Min(s => s.TotalScore);
            double avgTotal = _students.Average(s => s.TotalScore);

            var topStudent = _students.OrderByDescending(s => s.TotalScore).First();
            var lowStudent = _students.OrderBy(s => s.TotalScore).First();

            Console.WriteLine("----- 成绩统计 -----");
            Console.WriteLine($"总人数：{_students.Count}");
            Console.WriteLine($"最高总分：{maxTotal:F2} (学生：{topStudent.Name}, 学号：{topStudent.StudentId})");
            Console.WriteLine($"最低总分：{minTotal:F2} (学生：{lowStudent.Name}, 学号：{lowStudent.StudentId})");
            Console.WriteLine($"总分平均分：{avgTotal:F2}");
        }

        /// <summary>
        /// 按总分降序排名（从高到低）并显示
        /// </summary>
        public void ShowRanking(bool ascending = false)
        {
            if (_students.Count == 0)
            {
                Console.WriteLine("[提示] 暂无学生，无法排名。");
                return;
            }

            var sorted = ascending
                ? _students.OrderBy(s => s.TotalScore).ToList()
                : _students.OrderByDescending(s => s.TotalScore).ToList();

            Console.WriteLine("----- 成绩排名 -----");
            Console.WriteLine("名次\t学号\t\t姓名\t总分");
            for (int i = 0; i < sorted.Count; i++)
            {
                Console.WriteLine($"{i + 1}\t{sorted[i].StudentId}\t{sorted[i].Name}\t{sorted[i].TotalScore:F2}");
            }
        }
        public StudentService(IEnumerable<Student> initialData)
        {
            _students = initialData?.ToList() ?? new List<Student>();
        }
    }
}
using System;
using System.Collections.Generic;
using StudentGradeManagement.Models;
using StudentGradeManagement.Services;
using StudentGradeManagement.Utils;

namespace StudentGradeManagement
{
    class Program
    {
        static StudentService studentService = new StudentService();

        static void Main(string[] args)
        {
            // ---------- 1. 加载持久化数据 ----------
            List<Student> loadedStudents = FileStorageService.Load();
            studentService = new StudentService(loadedStudents);
            Console.WriteLine($"已加载 {studentService.Count} 条学生记录。");
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("===== 学生成绩管理系统 v1.0 =====");
                Console.WriteLine("1. 添加学生");
                Console.WriteLine("2. 删除学生");
                Console.WriteLine("3. 修改学生");
                Console.WriteLine("4. 查询学生（按学号）");
                Console.WriteLine("5. 查询学生（按姓名模糊）");
                Console.WriteLine("6. 显示全部学生");
                Console.WriteLine("7. 成绩统计");
                Console.WriteLine("8. 成绩排名（降序）");
                Console.WriteLine("9. 成绩排名（升序）");
                Console.WriteLine("0. 退出");
                Console.Write("请输入选项数字: ");

                string choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddStudentMenu();
                            break;
                        case "2":
                            DeleteStudentMenu();
                            break;
                        case "3":
                            UpdateStudentMenu();
                            break;
                        case "4":
                            FindByIdMenu();
                            break;
                        case "5":
                            FindByNameMenu();
                            break;
                        case "6":
                            ShowAllStudents();
                            break;
                        case "7":
                            studentService.ShowStatistics();
                            break;
                        case "8":
                            studentService.ShowRanking(ascending: false);
                            break;
                        case "9":
                            studentService.ShowRanking(ascending: true);
                            break;
                        case "0":
                            exit = true;
                            Console.WriteLine("感谢使用，再见！");
                            break;
                        default:
                            Console.WriteLine("[错误] 无效选项，请重新选择。");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[系统异常] {ex.Message}");
                }

                if (!exit)
                {
                    Console.WriteLine("\n按任意键继续...");
                    Console.ReadKey(true);
                }
            }
            var allStudents = studentService.GetAllStudents();
            FileStorageService.Save(allStudents);
        }

        #region 菜单功能方法
        static void AddStudentMenu()
        {
            Console.WriteLine("--- 添加学生 ---");
            string id = Validator.ReadNonEmptyString("请输入学号: ");
            // 检查是否已存在
            if (studentService.FindById(id) != null)
            {
                Console.WriteLine("[错误] 学号已存在，添加失败。");
                return;
            }
            string name = Validator.ReadNonEmptyString("请输入姓名: ");
            double chinese = Validator.ReadScore("请输入语文成绩 (0-100): ");
            double math = Validator.ReadScore("请输入数学成绩 (0-100): ");
            double english = Validator.ReadScore("请输入英语成绩 (0-100): ");

            var student = new Student(id, name, chinese, math, english);
            studentService.AddStudent(student);
        }

        static void DeleteStudentMenu()
        {
            Console.WriteLine("--- 删除学生 ---");
            string id = Validator.ReadNonEmptyString("请输入要删除的学号: ");
            Console.Write("确认删除？(y/n): ");
            if (Console.ReadLine().Trim().ToLower() == "y")
            {
                studentService.DeleteStudent(id);
            }
            else
            {
                Console.WriteLine("取消删除。");
            }
        }

        static void UpdateStudentMenu()
        {
            Console.WriteLine("--- 修改学生信息 ---");
            string id = Validator.ReadNonEmptyString("请输入要修改的学号: ");
            var existing = studentService.FindById(id);
            if (existing == null)
            {
                Console.WriteLine("[错误] 学号不存在，无法修改。");
                return;
            }

            Console.WriteLine($"当前信息: {existing}");
            Console.WriteLine("直接回车保留原值，输入新值则修改。");

            Console.Write("新姓名: ");
            string newName = Console.ReadLine().Trim();
            Console.Write("新语文成绩: ");
            string chineseInput = Console.ReadLine().Trim();
            Console.Write("新数学成绩: ");
            string mathInput = Console.ReadLine().Trim();
            Console.Write("新英语成绩: ");
            string englishInput = Console.ReadLine().Trim();

            // 使用可空值处理
            double? newChinese = string.IsNullOrEmpty(chineseInput) ? (double?)null : double.TryParse(chineseInput, out double c) ? c : null;
            double? newMath = string.IsNullOrEmpty(mathInput) ? (double?)null : double.TryParse(mathInput, out double m) ? m : null;
            double? newEnglish = string.IsNullOrEmpty(englishInput) ? (double?)null : double.TryParse(englishInput, out double e) ? e : null;

            studentService.UpdateStudent(id, newName, newChinese, newMath, newEnglish);
        }

        static void FindByIdMenu()
        {
            Console.WriteLine("--- 按学号查询 ---");
            string id = Validator.ReadNonEmptyString("请输入学号: ");
            var student = studentService.FindById(id);
            if (student != null)
            {
                Console.WriteLine(student.ToString());
            }
            else
            {
                Console.WriteLine("未找到该学生。");
            }
        }

        static void FindByNameMenu()
        {
            Console.WriteLine("--- 按姓名查询 ---");
            string name = Validator.ReadNonEmptyString("请输入姓名关键词: ");
            var results = studentService.FindByName(name);
            if (results.Count == 0)
            {
                Console.WriteLine("未找到匹配的学生。");
            }
            else
            {
                Console.WriteLine($"找到 {results.Count} 个学生：");
                foreach (var s in results)
                {
                    Console.WriteLine(s.ToString());
                }
            }
        }

        static void ShowAllStudents()
        {
            Console.WriteLine("--- 全部学生 ---");
            var all = studentService.GetAllStudents();
            if (all.Count == 0)
            {
                Console.WriteLine("系统中暂无学生。");
                return;
            }
            Console.WriteLine("学号       姓名      语文   数学   英语   总分    均分");
            Console.WriteLine("---------------------------------------------------------");
            foreach (var s in all)
            {
                Console.WriteLine(s.ToString());
            }
            Console.WriteLine($"共 {all.Count} 条记录。");
        }
        #endregion
    }
}
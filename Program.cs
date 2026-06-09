using System;
using System.Collections.Generic;
using StudentGradeManagement.Models;

namespace StudentGradeManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("学生成绩管理系统 v0.1 启动\n");

            // 创建两个示例学生（硬编码，仅测试）
            var student1 = new Student("S001", "张三", 85.5, 92, 78);
            var student2 = new Student("S002", "李四", 70, 88, 90.5);

            List<Student> students = new List<Student> { student1, student2 };

            // 打印列表
            Console.WriteLine("学号       姓名      语文   数学   英语   总分    均分");
            Console.WriteLine("---------------------------------------------------------");
            foreach (var s in students)
            {
                Console.WriteLine(s.ToString());
            }

            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }
    }
}
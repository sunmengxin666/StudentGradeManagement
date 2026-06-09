using System;
using System.Collections.Generic;
using System.Text;

namespace StudentGradeManagement.Models
{
    /// <summary>
    /// 学生实体类，包含基本信息和成绩
    /// 学号作为唯一标识，成绩范围应为0~100
    /// </summary>
    public class Student
    {
        // 学号：唯一标识，不可为空
        public string StudentId { get; set; }

        // 姓名
        public string Name { get; set; }

        // 语文成绩
        public double ChineseScore { get; set; }

        // 数学成绩
        public double MathScore { get; set; }

        // 英语成绩
        public double EnglishScore { get; set; }

        // 计算属性：总分（自动求和，只读）
        public double TotalScore => Math.Round(ChineseScore + MathScore + EnglishScore, 2);

        // 计算属性：平均分（保留两位小数，只读）
        public double AverageScore => Math.Round(TotalScore / 3.0, 2);

        // 构造函数（便于创建对象）
        public Student(string studentId, string name, double chinese, double math, double english)
        {
            StudentId = studentId;
            Name = name;
            ChineseScore = chinese;
            MathScore = math;
            EnglishScore = english;
        }

        // 无参构造函数（JSON反序列化时需要）
        public Student() { }

        // 重写 ToString 方便打印
        public override string ToString()
        {
            return $"学号:{StudentId,-10} 姓名:{Name,-8} 语文:{ChineseScore,5:F1} 数学:{MathScore,5:F1} 英语:{EnglishScore,5:F1} 总分:{TotalScore,6:F1} 均分:{AverageScore,5:F2}";
        }
    }
}

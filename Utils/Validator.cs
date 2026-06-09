using System;
using System.Collections.Generic;
using System.Text;

namespace StudentGradeManagement.Utils
{
    /// <summary>
    /// 提供控制台输入校验的静态方法
    /// </summary>
    public static class Validator
    {
        /// <summary>
        /// 读取一个非空字符串
        /// </summary>
        public static string ReadNonEmptyString(string prompt)
        {
            string input;
            do
            {
                Console.Write(prompt);
                input = Console.ReadLine()?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(input))
                    Console.WriteLine("[错误] 输入不能为空，请重新输入。");
            } while (string.IsNullOrWhiteSpace(input));
            return input;
        }

        /// <summary>
        /// 读取一个0~100之间的成绩
        /// </summary>
        public static double ReadScore(string prompt)
        {
            double score;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out score))
                {
                    if (score >= 0 && score <= 100)
                        return score;
                    else
                        Console.WriteLine("[错误] 成绩必须在0~100之间，请重新输入。");
                }
                else
                {
                    Console.WriteLine("[错误] 请输入有效的数字！");
                }
            }
        }
    }
}
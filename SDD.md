# 软件设计文档 (SDD)

## 1. 系统架构
采用分层架构：
- **表示层**：Program.cs，控制台交互
- **业务逻辑层**：Services/StudentService，增删改查逻辑
- **数据访问层**：Data/FileDataStore，JSON读写
- **模型层**：Models/Student，数据实体

## 2. 数据模型

```
Student {
string StudentId;      // 学号（唯一标识）
string Name;           // 姓名
double ChineseScore;   // 语文成绩
double MathScore;      // 数学成绩
double EnglishScore;   // 英语成绩
double TotalScore;     // 总分（计算属性）
double AverageScore;   // 平均分（计算属性）
}
```

## 3. 数据存储
- 格式：JSON
- 文件：./data/students.json
- 策略：启动时加载到List<Student>，退出时覆盖写入

## 4. 模块划分
- Student.cs：模型定义
- StudentService.cs：CRUD业务
- StatisticsService.cs：统计排序
- FileDataStore.cs：文件读写
- Validator.cs：输入校验工具
- Program.cs：控制台菜单
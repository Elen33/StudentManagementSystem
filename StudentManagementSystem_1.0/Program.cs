namespace StudentManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] score = new int[10];  // 用于存储10个学生的成绩，数组长度为10
            bool hasScores = false;     // 用于判断是否已经输入过成绩，可以处理0分的情况
            do
            {
                Console.WriteLine("=====Student Scores System=====");
                Console.WriteLine("1. Input Student Scores");
                Console.WriteLine("2. Show Student Scores");
                Console.WriteLine("3. Count Average Score");
                Console.WriteLine("4. Show Top Scores");
                Console.WriteLine("5. Exit");
                Console.WriteLine();
                Console.Write("Please select an option: ");
                if (!int.TryParse(Console.ReadLine(), out int choice))  // 使用int.TryParse方法将输入的字符串转换为整数，如果转换失败则提示用户重新输入
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }
                switch (choice)
                {
                    case 1: // Input Student Scores
                        int inputScore;     // 将输入的成绩用变量存储，避免直接赋值给数组元素score[i]，便于后续验证
                        for (int i = 0; i < score.Length; i++)
                        {
                            Console.WriteLine($"Please input student {i + 1} score:");
                            if (!int.TryParse(Console.ReadLine(), out inputScore))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid score.Press any key to continue.");
                                i--; // Decrement i to retry the same student
                                Console.WriteLine();
                            }
                            else if (inputScore < 0 || inputScore > 100)
                            {
                                Console.WriteLine("Score must be between 0 and 100. Please try again.Press any key to continue.");
                                i--; // Decrement i to retry the same student
                                Console.WriteLine();
                            }
                            else
                            {
                                score[i] = inputScore;  // 将输入的成绩赋值给数组元素score[i]
                            }
                        }
                        hasScores = true;   // 标记已经输入过成绩
                        Console.WriteLine("score is input successfully.Press any key to continue.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 2: // Show Student Scores
                        if (hasScores)   // 只有在已经输入过成绩的情况下才遍历显示成绩，也解决了0分的情况
                        {
                            for (int i = 0; i < score.Length; i++)
                            {
                                Console.WriteLine($"Student {i + 1}'s score: {score[i]}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No scores available.Press any key to continue.");
                        }
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 3: // Count Average Score
                        if (hasScores)  // 只有在已经输入过成绩的情况下才计算平均分，也解决了0分的情况
                        {
                            double average = 0;
                            int sum = 0;
                            for (int i = 0; i < score.Length; i++)
                            {
                                sum += score[i];
                            }
                            average = (double)sum / score.Length;
                            Console.WriteLine($"Average Score: {average:F2}");
                        }
                        else
                        {
                            Console.WriteLine("No scores available.Press any key to continue.");
                        }
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 4: // Show Top Scores
                        if (hasScores)  // 只有在已经输入过成绩的情况下才计算最高分，也解决了0分的情况
                        {
                            int max = score[0];
                            for (int i = 1; i < score.Length; i++)
                            {
                                if (max < score[i])
                                {
                                    max = score[i];
                                }
                            }
                            Console.WriteLine($"Top Score: {max}");
                        }
                        else
                        {
                            Console.WriteLine("No scores available.Press any key to continue.");
                        }
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 5: // Exit
                        Console.WriteLine("Exit System~");
                        return; // Exit the program
                    default: // Invalid option
                        Console.WriteLine("Invalid option. Please try again.Press any key to continue.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
            } while (true);

        }
    }
}

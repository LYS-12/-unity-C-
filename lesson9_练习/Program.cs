namespace lesson9_练习
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("异常捕获练习题：");
            #region 一、请用户输入一个数字，如果输入有误，则提醒用户输入错误
        
            try
            {
                Console.WriteLine("请输入数字：");

                string str = Console.ReadLine();
                int i =int.Parse(str);
            }
            catch
            {

                Console.WriteLine("输入错误");
            }
            finally { }
            #endregion
            #region 二、提示用户输入姓名、语文、数学、英语成绩，如果输入的成绩有误，则提示用户输入错误，否则将其转化为整形存储
            
            try
            {
                Console.WriteLine("请输入姓名：");
                Console.ReadLine();
                Console.WriteLine("请输入语文成绩");
                string str1 = Console.ReadLine();
                int i1 =int.Parse(str1);
                Console.WriteLine(i1);
                Console.WriteLine("请输入数学成绩");
                string str2 = Console.ReadLine();
                int i2 =int.Parse(str2);
                Console.WriteLine(i2);
                Console.WriteLine("请输入英语成绩");
                string str3 = Console.ReadLine();
                int i3 =int.Parse(str3);
                Console.WriteLine(i3);
            }
            catch
            {
                Console.WriteLine("输入错误");
            }
            finally
            {

            }
            #endregion
        }
    }
}

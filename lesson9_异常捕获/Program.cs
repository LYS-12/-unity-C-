namespace lesson9_异常捕获
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("异常捕获");

            try {
                Console.WriteLine("请输入整形数字");
                string str = Console.ReadLine();
                int i =int.Parse(str);
                Console.WriteLine(i);
            }
            catch {
                Console.WriteLine("请输入合法数据");
            }
            finally {
                Console.WriteLine("执行完毕");
            }
        }
    }
}

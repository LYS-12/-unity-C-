namespace lesson8_练习
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("练习题目");

            #region 一、显示类型转换一共有几种方式，他们分别是什么？
            //四种方式：
            //1、括号强转；
            //作用：高精度转低精度;
            //（变量类型）变量
            int i =2 ;
            long l = 45;
            float f = 1.9f;
            l = (long)f;
            Console.WriteLine(l);

            //2、Parse法；
            //作用：把字符串转换成需要的类型;
            //变量类型.Parse("字符串")；
            i = int.Parse("156");

            Console.WriteLine(i);


            //3、Convert法；
            //作用：更准确的将各个类型之间互相转换
            //Convert.To目标类型（变量或者常量）；

            i = Convert.ToInt32(f);
            Console.WriteLine(i);
            //4、其他类型转string；
            //变量.Tostring()；

            //int i2 =Console.ReadLine();
            i = 56;
            //int i2 = Console.Read();
            //char c = (char)i;
            //string str = c.ToString();

            //Console.WriteLine(str);
            #endregion

            #region 二、请将24069转换成字符并打印
            int m = 24069;
            char c=(char)m;
            Console.WriteLine(c);

            #endregion


            #region 三、提示用户输入姓名、语文、英语、数学成绩，并将输入的3门成绩用整型变量存储
            Console.WriteLine("请输入姓名");
            string name= Console.ReadLine();

      

            Console.WriteLine("请输入语文成绩");

            Console.WriteLine("请输入英语成绩");
            Console.WriteLine("请输入数学成绩");
            #endregion
        }
    }
}

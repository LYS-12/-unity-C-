namespace lesson10_练习
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("算术运算符练习题");
            #region 一、计算十年后的年龄
            int myAge = 18;
            myAge += 10;
            Console.WriteLine("十年后我的年龄是："+myAge);
            #endregion
            #region 二、计算半径为5的圆的面积和周长
            float pi = 3.14f,s,r,l;
            r = 5f;
            s = pi * r * r;
            l = 2f * pi * r;
            Console.WriteLine("半径为5的圆的面积为:" + s + "\n" + "半径为5的圆的面积为:" + l);
            #endregion
            #region 三、计算任意三门成绩的总分、平均分；
            Console.WriteLine("输入数学成绩：");
            float sx = float.Parse(Console.ReadLine());
            Console.WriteLine("输入语文成绩：");

            float yw = float.Parse(Console.ReadLine());
            Console.WriteLine("输入英语成绩：");

            float yy = float.Parse(Console.ReadLine());
            float zf=sx+yw+yy;
            float pjf = zf / 3;
            Console.WriteLine("总分为："+zf+"\n"+"平均分为："+pjf);

            #endregion
        }
    }
}

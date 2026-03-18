namespace lesson14_位运算符
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("位运算符");
            // 主要用数值类型进行计算的；
            // 将数值转化为二进制，再进行位运算；
            #region 知识点一   位与&
            //规则：连接俩个数值进行位运算，将数值转为二进制；
            //对位运算：有0则0；
            int a = 1;//001;
            int b = 5;//101;
            //   001
            // & 101
            //   001
            int c = a & b;
            Console.WriteLine(c);

            //多个数值进行位运算，没有括号时，从左到右，依次运算；
            a = 1 ;//00001;
            b = 5 ;//00101;
            c = 19;//10011;
            //  00001;
            // &00101;
            //  00001;
            // &10011;
            //  00001;

            int d = a & b & c;

            Console.WriteLine(d);
            #endregion
            #region 知识点二   位或|
            //规则：连接俩个数值进行位计算，将数值转为二进制
            //对位运算：有1则1；
            #endregion
            #region 知识点三   异或

            #endregion
            #region 知识点四   位取反 ~

            #endregion
        }
    }
}

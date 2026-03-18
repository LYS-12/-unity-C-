using System.Net.Sockets;

namespace lesson7_隐式转换
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("类型转换————隐式转换");
            //隐式转换的基本规则————不同类型之间自动进行转换
            //大范围装小范围
            #region 知识点一  相同大类型之间的转换


            //有符号 sbyte int   short   long
            //无符号 byte  uint  ushort  ulong
            //浮点型 float double decimal
            //特殊类型 blur char string


            //有符号{long--->int--->short--->sbyte}
            long l = 1;           //8字节
            int i = 1;            //4字节
            short s = 1;          //2字节
            sbyte sb = 1;         //1字节

            l = i;  //大范围装小范围（隐式转换int转换成了long）
                    //i = l;  //小范围装不了

            //有符号{ulong--->uint--->ushort--->byte}



            //浮点
            decimal de = 1.1m;
            double d = 1.1;
            float f = 1.1f;
            //decimal无法隐式转换


            //特殊类型 blur char string 
            //不存在隐式转换










            #endregion
            #region 知识点二  不同大类型之间的转换

            #region 有符号和无符号之间的转换

            //无符号
            byte b2 = 1;  //（0~255）
            ushort us2 = 1;
            uint ui2 = 1;
            ulong ul2 = 1;

            //有符号
            sbyte sb2 = 1; //（0~255）
            short s2 = 1;
            int i2 = 1;
            long l2 = 1;


            //无符号装有符号
            //有符号的不能装在无符号里

            //有符号可以装无符号的，但是必须大于无符号的容量

            s2 = b2;



            #endregion
            #region 浮点数和整数（有、无符号）之间

            decimal de2 = 1.1m;
            double d2 = 1.1;
            float f2 = 1.1f;


            //浮点装整数{double--->float--->long\int\short\sbyte等等无符号}
            //{decimal --->long\int\short\sbyte等等无符号}
            //浮点可以装任何类型的整数


            #endregion
            #region 特殊类型和其他类型之间
            //blur  string无法隐式转换

            //char 可以转换成整型和浮点型{ASCII码}
            char c2 = 'A';
            f2 = c2;
            i2 = c2;
            Console.WriteLine(f2);
            Console.WriteLine(i2);

            #endregion
            #endregion
            //总结
            //{double--->float--->整型（无符号、有符号）--->char}
            //{decimal--->整型（无符号、有符号）--->char}
        }
    }
}

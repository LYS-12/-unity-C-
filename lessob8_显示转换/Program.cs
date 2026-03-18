namespace lessob8_显示转换
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("类型转换-----显示转换");
            //“显示转换”——手动处理  强制转换

            #region 知识点一    括号强转
            //作用： 将高精度的类型强制转换为低精度
            //语法： 变量类型 变量名 = （变量类型）变量
            //注意： 精度问题 范围问题


            //相同大类的整型
            //有符号整型

            sbyte sb = 1;
            short s = 1;
            int i = 1;
            long l = 1;
            s = (short)i;
            Console.WriteLine(s);



            #endregion



            #region 知识点二    Parse法
            //  把字符串类型转换成需要的类型
            //  变量类型.Parse("字符串")
            //  注意：字符串必须能够转换成对应范围，不然程序报错

            int i4 = int.Parse("123");
            Console.WriteLine(i4);

            float i5=float.Parse("123.12");
            Console.WriteLine(i5);



            #endregion



            #region 知识点三    convert法
            //  作用：更准确的将各个类型之间进行相互转换
            //  convert.To目标类型（变量或者常量）
            //  注意：填写的变量或者常量必须正确，否则出错

            //  转字符串  如果把字符串转对应类型，那么字符串一定要合法合规

            int a=Convert.ToInt32("147");
            Console.WriteLine(a);


            a = Convert.ToInt32(147.12f);
            Console.WriteLine(a);

            float b = Convert.ToSingle("12.45");
            Console.WriteLine(b);

            //  把bool类型也可以转换成数值类型
            a = Convert.ToInt32(true);
            Console.WriteLine(a);


           b=Convert.ToSingle(true);
            Console.WriteLine(b);





            sbyte sb5 = Convert.ToSByte(6);
            short lo1 = Convert.ToInt16(64);
            int lo2 = Convert.ToInt32(64);
            long lo3 = Convert.ToInt64(64);
            float lo4 = Convert.ToSingle(64.25);
            double lo5 =Convert.ToDouble(64.47);
            bool lo6 =Convert.ToBoolean(1);
            char lo7 = Convert.ToChar(64);
            string lo8 = Convert.ToString(54.55f);
            Console.WriteLine(lo6);
            #endregion



            #region 知识点四    其他类型转string
            //  作用：拼接打印
            //  语法：变量.tostring();
            string  str = 12.25f.ToString();
            Console.WriteLine(str);
            #endregion
        }
    }
}

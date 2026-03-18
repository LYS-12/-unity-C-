namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("变量本质");
            #region 不同类型字符的长度
            //有符号
            //int   long   short   sbyte
            //无符号
            //uint  ulong  ushort  byte
            //浮点型
            //float double decimal
            //特殊类型
            //blur  char   string
            int sbyteSize = sizeof(sbyte);
            Console.WriteLine("sbyte的字节数:" + sbyteSize);
            int intSize = sizeof(int);
            Console.WriteLine( "int的字节数:"+intSize);
            int longSize = sizeof(long);
            Console.WriteLine("long的字节数:" + longSize);
            int shortSize = sizeof(short);
            Console.WriteLine("short的字节数:" + shortSize);

            Console.WriteLine("***************************");
            int byteSize = sizeof(byte);
            Console.WriteLine("byte的字节数:" + byteSize);
            int uintSize = sizeof(uint);
            Console.WriteLine("uint的字节数:" + uintSize);
            int ulongSize = sizeof(ulong);
            Console.WriteLine("ulong的字节数:" + ulongSize);
            int ushortSize = sizeof(ushort);
            Console.WriteLine("ushort的字节数:" + ushortSize);

            Console.WriteLine("***************************");
            int floatSize = sizeof(float);
            Console.WriteLine("float的字节数:" + floatSize);
            int doubleSize = sizeof(double);
            Console.WriteLine("double的字节数:" + doubleSize);
            int decimalSize = sizeof(decimal);
            Console.WriteLine("decimal的字节数:" + decimalSize);

            Console.WriteLine("***************************");
            int boolSize = sizeof(bool);
            Console.WriteLine("bool的字节数:" + boolSize);
            int charSize = sizeof(char);
            Console.WriteLine("char的字节数:" + charSize);




            #endregion
        }
    }
}

namespace lesson_6转义字符
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region 什么是转义字符
            //转义字符就是字符串的一部分，换行、引号
            //转义字符的表示
            //固定写法  \字符
            //  \字符和不同字符的组合  表示不同的含义

            //  单引号 \'
            string str = "\'哈哈哈\'";
            Console.WriteLine(str);

            //双引号  \"
            str = "\"哈哈哈\"";
            Console.WriteLine(str);
             
            //换行    \n
            str = "123123\n123123";
            Console.WriteLine(str);

            //斜杠    \\
            str = "哈哈\\哈";
            Console.WriteLine(str);


            //不常用的    
            //制表符   \t   (tab四个空格)
            str = "哈哈\t哈";
            Console.WriteLine(str);

            //光标退格 \b
            str = "123\b123";
            Console.WriteLine(str);

            //空字符  \0
            str = "哈哈\0哈";
            Console.WriteLine(str);

            //警报音  \a
            str = "\a";
            Console.WriteLine(str);


            #endregion
            #region 取消转义字符
            string str2 = @"哈哈\哈哈";
            Console.WriteLine(str2);



            #endregion
        }
    }
}

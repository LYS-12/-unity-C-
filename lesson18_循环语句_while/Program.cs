namespace lesson18_循环语句_while
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("循环语句_while");
            #region 知识点一 作用
            //让顺序执行的代码，可以不停的循环执行某一代码块的内容
            //条件分支语句 是让代码产生分支
            //循环语句 是 让代码可以被重复执行
            #endregion
            #region 知识点二 语法相关


            #endregion
            #region 知识点三 嵌套使用
            int a = 0;
            while (a<10)
            {
                ++a;
                //每次是从外循环进来
                //b和上一次的b没有关系，不是同一个变量
                int b = 0;
                while (b < 10)
                {
                    ++b;
                }
            }
            #endregion
            #region 知识点四 流程控制关键词
            //作用：控制循环逻辑的关键词
            //break:跳出循环
            //continue:回到循环的开始 继续执行


            //注意：break和continue主要是配合循环语句使用，和continue没关系
            #endregion
        }
    }
}

namespace lesson17_switch语句
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("switch语句");
            #region 知识点一 作用
            //作用：让顺序执行的代码 产生分支
            #endregion
            #region 知识点二 基本语法
            // 变量等于常量，执行case和break之间的语法
            //switch (变量) 
            //{
            //    case 常量:
            //        满足条件执行的代码语句;
            //    break;
            //    case 常量:
            //        满足条件执行的代码语句;
            //    break;
            //    default:
            //        如果上面的都不满足，就会执行的代码语句;
            //    break;

            //}
            //注意：常量只能写一个固定的值，不能写范围

            #endregion
            #region 知识点三 default可省略

            #endregion
            #region 知识点四 可以定义常量

            #endregion
            #region 知识点五 贯穿
            int aa = 1;
            switch (aa)
            {
                case 1:
                case 3:
                case 4:
                case 2:
                    Console.WriteLine("贯穿");
             
                    break;
            }
            //不写case后面配对的break就叫贯穿，满足1342中的任何一个条件都执行代码；
            //case和break之间可以写n个语句，并且可以嵌套使用
            #endregion
        }
    }
}

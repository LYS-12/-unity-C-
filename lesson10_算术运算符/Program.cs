namespace lesson10_算术运算符
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("算术运算符：");
            #region 知识点一：赋值符号
            //先看右侧，再看左侧，将右侧的值赋给左侧的变量
            string myName = "罗老师";

            #endregion
            #region 知识点二：算术运算符
            #region 加+

            #endregion
            #region 减-

            #endregion
            #region 乘*

            #endregion
            #region 除/
            //注意：必须其中之一加f
            //如果用int来运算，会丢失后面的小数
            float f = 10f / 4;
            Console.WriteLine(f);
            #endregion
            #region 取余%

            #endregion
            #endregion

            #region 知识点三：算术运算符优先级
            //先算乘除取余 再算 加减
            //乘除取余优先级一样
            //括号可以改变优先级，先算括号里面的，再算括号外面的
            //多组括号，先算里面的，再算外面的
            #endregion
            #region 知识点四：算数运算符的 复合运算符
            //固定写法：运算符=
            //+=  -=  /=  *=  %=
            #endregion
            #region 知识点五：算术运算符的自增减
            //自增运算符
            //++
            //a++  先用后加
            //++a  先加后用
            int a2 = 1;
            Console.WriteLine(a2++);//等于1
            Console.WriteLine(++a2);//等于3
            //自减运算符
            //--
            #endregion
        }
    }
}

namespace lesson13_逻辑运算符
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("逻辑运算符");
            //对布尔类型进行逻辑运算
            #region 知识点一 逻辑与&&
            //符号：&&
            //规则：对俩个布尔值进行逻辑运算，有假则假，同真为真
            bool result =true && false;
            Console.WriteLine(result);
            //bool相关类型 bool变量 条件运算符
            //逻辑运算符低于条件运算符低于算术运算符；
            result = 1 < 3 == 2 > 1;
            Console.WriteLine(result);
            //多个逻辑运算符，从左到右看；
            #endregion
            #region 知识点二 逻辑或||
            //符号：||
            //规则：同真则真，同假则假： 

            #endregion
            #region 知识点三 逻辑非!<必须是英语符号>
            //符号：!

            result = !true;
            Console.WriteLine(!result);
            result = !(1 < 3);
            //逻辑非的优先级较高
            #endregion
            #region 知识点四 混合运算优先级
            //逻辑非!的优先级最高，逻辑与&&优先级高于逻辑或||
            //逻辑运算符优先级低于算术运算符和比较运算符（逻辑非!除外）
            #endregion
            #region 知识点五 逻辑运算符的短路规则
            int i3 = 1;
            result = ++i3 >= 1||i3 > 0 ;
            //有真则真
            //只要逻辑与，逻辑或 左边满足了条件
            Console.WriteLine("i3的结果是"+i3);
            #endregion
        }
    }
}

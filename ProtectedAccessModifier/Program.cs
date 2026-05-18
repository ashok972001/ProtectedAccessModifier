//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ProtectedAccessModifier
//{
//    class MyClass
//    {
//        protected int a = 10;

//        public void methodd()
//        {
//            Console.WriteLine("VALUE OF A IS" + a);
//        }
//    }
//    class newclass:MyClass
//    {
//        public void method2()
//        {
//            Console.WriteLine("value of a is" + a);
//        }
//    }
using ProtectedAccessModifier;

internal class Program
{
    static void Main(string[] args)
    {
        //newclass obj = new newclass();
        //obj.methodd();
        //obj.method2();
        collegestudent stud = new collegestudent(125);

    }
}


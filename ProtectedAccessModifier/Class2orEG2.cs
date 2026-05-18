using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtectedAccessModifier
{
    class student
    {
        protected student(int sid)
        {
            Console.WriteLine("Protected Constructor called id is" + sid);
        }
    }
    class collegestudent : student
    {
        public collegestudent(int sid) : base(sid)
        { 
            Console.WriteLine("college student called"+sid);
        }   
    }
    //internal class program
    //{
    //    static void Main(string[] args)
    //    {
    //        //collegestudent stud = new collegestudent(125);

    //    }
    //}
}

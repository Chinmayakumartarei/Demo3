using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace constructor_check
{
    public class NormalClass : AbstractClass, Iinterface3, Iinterface2
    {
        public NormalClass(int a )
        {
            Console.WriteLine("it is a Normal class constructor .."+ a);
        }
         static NormalClass()
        {
            Console.WriteLine("it is static constructor..");
        }
        
        public void DogSound()
        {

        }
        public int CatSound()
        {
            return 0;
        }
        public string PoppySound()
        {
            return "hellow";

        }
        public override int CowSound()
        {
            return 0;
        }
        public int add(int a , int b )
        {
            return a + b;
        }
        public int Diff(int a , int b )
        {
            return a - b;
        }
    }
}
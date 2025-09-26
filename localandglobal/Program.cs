using console;
using System;

namespace console
{
    class Bread
    {
        public int counter; 
    }
     
    class Butter
    {
        public static int counter;
    }

}

class Program
{
    static void  Main(string[] args)
    {
        Bread a=new Bread();
        a.counter = 5;
        Console.WriteLine("Bread : "+ a.counter);

        Butter.counter = 7;
        Console.WriteLine("Butter : " + Butter.counter);
       
    
    }
}
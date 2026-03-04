using oop_polymorphism;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_polymorphism
{
    class Animal
    {
        //public string Name;
        //public string sound;


        public void animalsound()
        {
            Console.WriteLine("animal makes a sound");
        }



    }

    class dog : Animal
    {
        public void animalsound()
        {
            Console.WriteLine("dog make the sound :bow bow");
        }

    }

    class cat : Animal
    {
        public void animalsound()
        {
            Console.WriteLine("cat make the sound :meoww mewww");
        }

    }




    internal class Program
    {
        static void Main(string[] args)
        {
            Animal myAnimal = new Animal();
            cat mycat = new cat();
            dog mydog = new dog();

            myAnimal.animalsound();
            mycat.animalsound();
            mydog.animalsound();
                Console.ReadLine();
        }
    }

}
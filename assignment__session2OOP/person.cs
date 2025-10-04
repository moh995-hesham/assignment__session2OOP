using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment__session2OOP
{
    internal struct Person
    {
        private String?[] name;
        private int[] age;
        private int size;


        //--------------------------------------------
        public Person(int sizedis)
        {
            size = sizedis;
            name = new String?[size];
            age = new int[size];

        }
        //------------------------------------------------
        public int Size()
        {
            return size;
        }
        public void Addperson(int numberarray, String? namearray, int agearray)
        {

            name[numberarray] = namearray;
            age[numberarray] = agearray;

        }
        public String this[int index]
        {
            get
            {

                return $"number:{index} \n name :{name[index]} age :{age[index]}\n************************************* ";

            }



        }
        public int oldest() {
            return age.Max();
        
        }
        




    }
}


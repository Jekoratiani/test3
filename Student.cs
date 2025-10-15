using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopDavaleba2
{
    internal class Student:Person
    {
        private int grade;

        public Student(int grade)
        {
            this.grade = grade;
        }


        public int Grade 
        {
            get 
            { 
                return this.grade;
            } 
            set
            { 
              if (value >=0)
                {
                    this.grade = value;
                }  
            } 
        }


    }
}

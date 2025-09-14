using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SA_DP_CALCULATOR
{
    public class student
    {
        //so student is the parent class that is going to get its attributes and behaviours inherited by mainstream class and foundation class

        //private attributes
        private string studNum;
        private double test1;

        //property structures
        public string propStudNum
        {
            get { return studNum; }
            set { studNum = value; }
        }
        public double proptest1
        {
            get { return test1; }
            set { test1 = value; }
        }

        //default constructor
        public student()
        {
            propStudNum = "";
            proptest1 = 0.0d;
        }

        //parameterised constructor
        public student(string s,double t1)
        {
            propStudNum = s;
            proptest1 = t1; 
        }


        //methods(actions)
        public double test1CalcPercentage()
        {
            double test1;

            test1 =( proptest1 / 55.0) * 100;
            return test1;
        }













    }
}

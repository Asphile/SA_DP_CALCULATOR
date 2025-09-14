using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SA_DP_CALCULATOR
{
    public class foundation:student
    {
        //private attributes
        private double sporttest1;
        private double sporttest2;
         double sporttest1perc;
         double sporttest2perc;

        //property structures
        public double propsporttest1
        {
            get { return sporttest1; }
            set { sporttest1 = value; }
        }

        public double propsporttest2
        {
            get { return sporttest2; }
            set { sporttest2 = value; } 
        }


        //default constructor
        public foundation()
        {
            base.proptest1 = 0.0d;
            this.propsporttest1 = 0.0d;
            this.propsporttest2 = 0.0d;
        }

        //parameterised constructor
        public foundation(double t1,double sport1,double sport2)
        {
            base.proptest1 = t1;
            this.propsporttest1= sport1;
            this.propsporttest2 = sport2;
        }

        //methos(actions)

        public double foundationDpCalc()
        {
            double total, t1, av;

            sporttest1perc= ( propsporttest1 / 40.0) * 100;
            sporttest2perc = (propsporttest2 / 60.0) * 100;

            t1 = (60 / 100.0) * base.test1CalcPercentage();
            av = ((sporttest1perc + sporttest2perc)/2) * (40 / 100.0);
            total = t1 + av;
            return total;
        }













    }
}

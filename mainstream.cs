using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SA_DP_CALCULATOR
{
    public class mainstream:student
    {
        // private attributes
        private double test2;
        private double projectmark;

        //property structures
        public double proptest2
        {
            get { return test2; }
            set { test2 = value; }
        }
        public double propprojectmark
        {
            get { return projectmark; }
            set { projectmark = value; }
        }

        //default constructor
        public mainstream()
        {
            base.proptest1 = 0.0d;
            this.proptest2 = 0.0d;
            this.propprojectmark = 0.0d;
        }

        //parameterised constructor
        public mainstream(double t1,double t2,double p)
        {
            base.proptest1 = t1;
            this.proptest2 = t2;
            this.propprojectmark = p;   
        }

        //method(actions)
        public double mainstreamDpCalc()
        {
            double dpProject, tests = 0.0d,total;

            dpProject = propprojectmark * (50 / 100.0);

            if (base.proptest1 > proptest2)
            {
                tests = (35 / 100.0) * base.proptest1 + proptest2 * (15 / 100.0);
            }
            else if(base.proptest1 < proptest2)
            {
                tests = (15 / 100.0) * base.proptest1 + proptest2 * (35 / 100.0);
            }
            total = dpProject + tests;
            return total;

        }

















    }
}

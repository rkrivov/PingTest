using System;
using System.Collections.Generic;
using System.Text;

namespace PingTest.Utils
{
    public static class SysSequence
    {
        private static int nextValue = 0;
        private static int step = 1;

        public static int Step
        {
            get 
            { 
                return step; 
            } 
            set 
            { 
                step = value; 
            }
        }

        public static int NextValue
        { 
            get 
            { 
                int currentValue = nextValue;
                nextValue += step;
                return currentValue; 
            } 
        }
    }
}

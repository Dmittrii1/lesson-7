using System;
using System.Collections.Generic;
using System.Text;

namespace lesson_7
{
    public interface ICalc
    {
        int Less(int valueToCompare);
        int Greater(int valueToCompare);
    }

    public interface IOutput1
    {
        void ShowEven();
        void ShowOdd();
    }

    public interface ICalc2
    {
        int CountDistinct();
        int EqualToValue(int valueToCompare);

    }

    public class Array1 : ICalc, IOutput1, ICalc2
    {
        private int[] data;

        public Array1(int[] data)
        {
            this.data = data;
        }

        public int Less(int valueToCompare)
        {
            int count = 0;

            foreach (int item in data)
            {
                if (item < valueToCompare)
                    count++;
            }

            return count;
        }

        public int Greater(int valueToCompare)
        {
            int count = 0;

            foreach (int item in data)
            {
                if (item > valueToCompare)
                    count++;
            }

            return count;
        }
        public void ShowEven()
        {
            Console.WriteLine("Even numbers:");
            foreach (int item in data)
            {
                if (item % 2 == 0)
                    Console.WriteLine(item);
            }
        }

        public void ShowOdd() {
            Console.WriteLine("Odd number:");
                foreach (int item in data) 
            {
                if (item % 2 != 0)
                    Console.WriteLine(item);
            } 
        }

        public int CountDistinct()
        {
            HashSet<int> distinctItems = new HashSet<int>(data);
            return distinctItems.Count;
        }

        public int EqualToValue(int valueToCompare)
        {
            int count = 0;
            foreach (int item in data)
            {
                if (item == valueToCompare)
                    count++;
            }
            return count;
        }

    }

}

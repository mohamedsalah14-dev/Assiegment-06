namespace ConsoleApp28
{
    internal class Program
    {

        #region Q1
        public static void Swap(int x, int y)
        {
            int temp;
            temp = x;
            x = y;
            y = temp;
        
        }
        public static void Swap(ref int x,ref int y)
        {
            int temp;
            temp = x;
            x = y;
            y = temp;

        }
        #endregion
        #region Q2
        //public static void Func1(int[] Arr)
        //{
        //    if (Arr == null)
        //    {
        //        return;

        //    }
        //    Arr[0] = 100;
        //    Arr = new int[] { 1, 2, 3, 4 };
        //}
        //public static void Func1(ref int[] Arr)
        //{
        //    if (Arr == null)
        //    {
        //        return;

        //    }
        //    Arr[0] = 100;
        //    Arr = new int[] { 1, 2, 3, 4 };
        //}
        #endregion
        #region Q3
        //public static object SumSub(int x, int y, out int sum, out int sub)
        //{
        //    sum = x + y;
        //    sub = x - y;
        //    return new { sum, sub };


        //}
        #endregion
        #region Q4
        //public static int SumD(int n)
        //{
        //    int sum = 0;
        //    while (n != 0)
        //    {
        //        sum += n % 10;
        //        n /=10;
        //    }
        //    return sum;
        //}

        #endregion
        #region Q5
        //public static bool isprime(int n)
        //{
        //    if (n < 2)
        //    {
        //        return false;
        //    }
        //    for (int i = 2; i <= n; i++)
        //    {
        //        if (n%i == 0)
        //        {
        //            return false;
        //        }

        //    }
        //    return true;
        //}
        #endregion
        #region Q6
        //public static int MINMAX(int[] Arr, ref int max, ref int min)
        //{
        //    if (Arr == null)
        //    {
        //       return 0;
        //    }

        //    max = Arr[0];
        //    min = Arr[0];
        //    for (int i = 0; i <= Arr.Length; i++)
        //    {


        //        if (max < Arr[i])
        //        {
        //            max = Arr[i];
        //        }
        //        if (min > Arr[i])
        //        { 
        //        min= Arr[i];
        //        }


        //    }
        //  return max;

        //}
        #endregion
        #region Q7
        //public static long Fact(int Num)
        //{
        //    int result = 1;
        //    for (int i = 1; i <= Num; i++)
        //    {
        //        result *= Num;
        //    }
        //return result;  
        
        //}
        #endregion

        static void Main(string[] args)
        {
            //int n1 = 10;
            //int n2 = 20;
            //Swap(n1, n2);
            //Console.WriteLine(n1);
            //Console.WriteLine(n2);
            //int n1 = 10;
            //int n2 = 20;
            //Swap(ref n1,ref n2);
            //Console.WriteLine(n1);
            //Console.WriteLine( n2);

            //int[] Numbers = { 5, 2, 3 };
            //Func1(Numbers);
            //Console.WriteLine(Numbers[0]);
            // int[] Numbers = { 5, 2, 3 };
            //Func1(ref Numbers);
            //Console.WriteLine(Numbers[0]);

            //int a = 5, b = 8, sumresult, subresult;
            //SumSub(a, b, out sumresult, out subresult);
            //Console.WriteLine(sumresult);
            //Console.WriteLine(subresult);

            //Console.WriteLine(SumD(123));

            //Console.WriteLine(isprime(4));
            //int max = 0, min = 0;
            //int[] Numbers = { 1, 2, 3, 4, 5, 6 };
            //Console.WriteLine(MINMAX(Numbers,ref max,ref min));
            //Console.WriteLine(Fact(9));
        }
    
    }
}

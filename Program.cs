using System.ComponentModel;

namespace task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region task1
            //int smallCarpetprice = 25;
            //int largeCarpetprice = 35;
            //double taxRate = 0.06;
            //Console.WriteLine("Welcome to the Carpet Cleaning Service!");
            //Console.WriteLine("how much small carpets do you need?");
            //int smallCarpetqt = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("how much large carpets do you need?");
            //int largeCarpetqt = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine($"number of small carpets: {smallCarpetqt}");
            //Console.WriteLine($"number of large carpets: {largeCarpetqt}");
            //Console.WriteLine($"price of small carpets: {smallCarpetprice:C}");
            //Console.WriteLine($"price of large carpets: {largeCarpetprice:C}");
            //int forSmallCarpet = smallCarpetqt * smallCarpetprice;
            //int forLargeCarpet = largeCarpetqt * largeCarpetprice;
            //int cost = forSmallCarpet + forLargeCarpet;
            //Console.WriteLine($"cost: {cost:C}");
            //double tax = cost * taxRate;
            //Console.WriteLine($"tax: {tax:C}");
            //Console.WriteLine("================================");
            //Console.WriteLine($"total: {cost + tax:C}");
            //Console.WriteLine("This estimate is valid for 30 days.");

            #endregion
            #region searchtask
            int x = 10;
            int y = 20;
            Console.WriteLine($"Equation: {x} + {y} = {x + y:C}");
            // 1-
            // الجزء الأول من المعادلة ده بيحط كيمه اكس لوخدها و قيمه واي لوحده في بيكون اكس و واي و
            // بعدين بيجمعهم و بيطبع الناتج في المعادلة التانيه لان التنين في نفس البركت
            // ف اول واحده بكله 10 + 20 بس  و التانيه بتجمعهم و بتطلع الناتج 30

            // 2-
            //و فايدته مثلا انك بدل ما تعمل متفير و تعمل علامه او فواصل ف
            //في عملات موجوده في  اللغه نفسها بتسعدك اسرع عشان يكون الكود اقصر و انضف

            // 3- المثال
            double e = 2.5;
            double f = 3.5;
            Console.WriteLine($"Equation: {e} + {f} = {e + f:C}");
            #endregion
        }
    }
}

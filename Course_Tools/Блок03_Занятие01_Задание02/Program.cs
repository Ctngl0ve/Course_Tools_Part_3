

namespace Блок03_Занятие01_Задание02
{
    internal class Program
    {


        public static void Main(string[] args)
        {

        }

        public class ShoppingCartService
        {
            public static decimal BaseTotals { get; set; }

            public decimal CalculateTotalPrice()
            {
                int t = Convert.ToInt32(Console.ReadLine());
                decimal[] baseTo = new decimal[t];
                for (int i = 0; i < t; i++)
                {
                    baseTo[i] = Convert.ToDecimal(Console.ReadLine());
                    BaseTotals += baseTo[i];

                }

                decimal discount = 0;
                discount = BaseTotals * 0.05m;

                decimal finalPrice = BaseTotals - discount;

                Console.WriteLine($"Base: {BaseTotals}, Discount: {discount}, Final: {finalPrice}");
                return finalPrice;
            }
        }
    }
}

namespace Блок03_Занятие01_Задание01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Оставить отдельный метод (CalculateTotalPriceWithQuantities) и все данные метода (CalculateTotalPrice) кажется разумным, то есть эти части кода
            //    public decimal CalculateTotalPrice( (KiSS - обоснование строка 22) string customerType,*//* List<decimal> itemPrices)
            //{
            //    decimal baseTotal = 0;

            //for (int i = 0; i < itemPrices.Count; i++)
            //{
            //    baseTotal += itemPrices[i];
            //}


            //public decimal CalculateTotalPriceWithQuantities(string customerType, Dictionary<decimal, int> itemsWithQuantities)
            //{
            //    обоснование строка 16 - в данном случае можно словарь считать массивом, на что в принципе мы можем и заменить Dictionary, тут выходит
            //    так мы собираем цену и количество товаров

            //    List<decimal> allPrices = new List<decimal>();
            //    foreach (var item in itemsWithQuantities)
            //    {
            //        for (int i = 0; i < item.Value; i++)
            //        {
            //            allPrices.Add(item.Key);
            //        }
            //    }
            //    return CalculateTotalPrice(customerType, allPrices);
            //}
            //}
            //}
            //
            // но если нам нужно упростить до минимума, то почему бы и нет, кажется есть и другой способ (не мой выбранный массив), поэтому меня и смущает эти оба метода
        }
    }
    public class ShoppingCartService
    {
        public decimal CalculateTotalPrice(/* (KiSS - обоснование строка 22) string customerType,*//* List<decimal> itemPrices*/)
        {
            decimal baseTotal = 0;

            // Нарушение KISS - можно вместо этого создать массив 
            //for (int i = 0; i < itemPrices.Count; i++)
            //{
            //    baseTotal += itemPrices[i];
            //}

            decimal discount = 0;

            // нарушение KiSS+DRY - скорее натянуто, но тк у нас остается один основной тип, а значит и сикдка у нас будет одна (5%) +(dry) обоснование на 29
            //if (customerType == "Regular")
            //{
            discount = baseTotal * 0.05m; // 5% тут тоже удалить
            //}


            // нарушение YAGNI+DRY - По условию - нам нужна поддержка только типа "Regular" + все вычесления можно вынести в отдельный метод; 

            //else if (customerType == "Premium")
            //{
            //    discount = baseTotal * 0.15m; // 15%
            //    if (discount > 1000)
            //    {
            //        discount = 1000 + (discount - 1000) * 0.1m;
            //    }
            //}
            //else if (customerType == "VIP")
            //{
            //    discount = baseTotal * 0.20m; // 20%
            //}


            decimal finalPrice = baseTotal - discount;

            Console.WriteLine($"Base: {baseTotal}, Discount: {discount}, Final: {finalPrice}");
            return finalPrice;
        }
    }
}

//public decimal CalculateTotalPriceWithQuantities(string customerType, Dictionary<decimal, int> itemsWithQuantities)
//{
//    обоснование строка 16 - в данном случае можно словарь считать массивом, на что в принципе мы можем и заменить Dictionary, тут выходит
//    так мы собираем цену и количество товаров

//    List<decimal> allPrices = new List<decimal>();
//    foreach (var item in itemsWithQuantities)
//    {
//        for (int i = 0; i < item.Value; i++)
//        {
//            allPrices.Add(item.Key);
//        }
//    }
//    return CalculateTotalPrice(customerType, allPrices);
//}
//}
//}



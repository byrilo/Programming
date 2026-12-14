using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Выполняет обработку списков товаров.
    /// </summary>
    public static class DataTools
    {
        /// <summary>
        /// Возвращает новый список товаров, подходящих под заданное условие.
        /// </summary>
        /// <param name="items">Исходный список товаров.</param>
        /// <param name="matches">Условие отбора товара.</param>
        /// <returns>Отфильтрованный список.</returns>
        public static List<Item> Filter(List<Item> items, Func<Item, bool> matches)
        {
            var result = new List<Item>();
            foreach (var item in items)
            {
                if (matches(item))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        /// <summary>
        /// Проверяет, стоит ли товар больше 5000.
        /// </summary>
        public static bool CostsMoreThan5000(Item item)
        {
            return item.Cost > 5000;
        }

        /// <summary>
        /// Проверяет, относится ли товар к электронике.
        /// </summary>
        public static bool IsElectronics(Item item)
        {
            return item.Category == Category.Electronics;
        }

        /// <summary>
        /// Возвращает список товаров, упорядоченный переданным способом.
        /// </summary>
        public static List<Item> Sort(List<Item> items, Func<List<Item>, List<Item>> orderItems)
        {
            return orderItems(items);
        }

        /// <summary>
        /// Создаёт список товаров в алфавитном порядке.
        /// </summary>
        public static List<Item> SortByName(List<Item> items)
        {
            var result = new List<Item>(items);
            result.Sort((first, second) =>
                StringComparer.CurrentCultureIgnoreCase.Compare(first.Name, second.Name));
            return result;
        }

        /// <summary>
        /// Создаёт список товаров по возрастанию цены.
        /// </summary>
        public static List<Item> SortByCostAscending(List<Item> items)
        {
            var result = new List<Item>(items);
            result.Sort((first, second) => first.Cost.CompareTo(second.Cost));
            return result;
        }

        /// <summary>
        /// Создаёт список товаров по убыванию цены.
        /// </summary>
        public static List<Item> SortByCostDescending(List<Item> items)
        {
            var result = new List<Item>(items);
            result.Sort((first, second) => second.Cost.CompareTo(first.Cost));
            return result;
        }

    }
}

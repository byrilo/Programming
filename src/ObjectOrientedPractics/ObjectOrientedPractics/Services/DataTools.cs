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
    }
}

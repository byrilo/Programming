using ObjectOrientedPractics.Model.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.View.Tabs
{

    public partial class ItemsTab : UserControl
    {
        /// <summary>Возникает при добавлении, удалении или редактировании товара.</summary>
        public event EventHandler<EventArgs>? ItemsChanged;

        /// <summary>
        /// Список товаров.
        /// </summary>
        private List<Item> _items = new();

        /// <summary>
        /// Показывает, что список или поля заполняются программно.
        /// </summary>
        private bool _isUpdatingView;

        /// <summary>
        /// Возвращает и задаёт список товаров, отображаемых на вкладке.
        /// </summary>
        public List<Item> Items
        {
            get { return _items; }
            set
            {
                _items = value;
                RefreshItems(null);
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="ItemsTab"/>.
        /// </summary>
        public ItemsTab()
        {
            InitializeComponent();

            _sortComboBox.Items.Add("Name");
            _sortComboBox.Items.Add("Price ascending");
            _sortComboBox.Items.Add("Price descending");
            _sortComboBox.SelectedIndex = 0;

            // Заполнение комбобокса категориями товаров.
            foreach (var category in Enum.GetValues(typeof(Category)))
            {
                _itemsCategoryComboBox.Items.Add(category);
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки добавления товара
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _addButton_Click(object sender, EventArgs e)
        {
            var item = new Item("Item", "", 0, Category.Other);
            _items.Add(item);
            RefreshItems(item);
            ItemsChanged?.Invoke(this, EventArgs.Empty);
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки удаления товара
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _removeButton_Click(object sender, EventArgs e)
        {
            if (!_isUpdatingView && _itemsListBox.SelectedItem is Item selectedItem)
            {
                int index = _items.FindIndex(item => ReferenceEquals(item, selectedItem));
                if (index >= 0)
                {
                    _items.RemoveAt(index);
                    RefreshItems(null);
                    ItemsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        /// <summary>
        /// Обрабатывает выбранный товар
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _itemsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingView)
            {
                return;
            }

            _isUpdatingView = true;
            try
            {
                _nameTextBox.BackColor = SystemColors.Window;
                _descriptionTextBox.BackColor = SystemColors.Window;
                _costTextBox.BackColor = SystemColors.Window;
                var item = _itemsListBox.SelectedItem as Item;
                _idTextBox.Text = item?.Id.ToString() ?? string.Empty;
                _nameTextBox.Text = item?.Name ?? string.Empty;
                _descriptionTextBox.Text = item?.Info ?? string.Empty;
                _costTextBox.Text = item?.Cost.ToString() ?? string.Empty;
                _itemsCategoryComboBox.SelectedItem = item?.Category;
            }
            finally
            {
                _isUpdatingView = false;
            }
        }

        /// <summary>
        /// Показывает товары, соответствующие поиску, и восстанавливает выбор по ссылке.
        /// </summary>
        private void RefreshItems(Item? selectedItem)
        {
            string query = _searchTextBox.Text;
            var displayedItems = DataTools.Filter(_items,
                item => item.Name.Contains(query, StringComparison.OrdinalIgnoreCase));
            Func<List<Item>, List<Item>> orderItems = _sortComboBox.SelectedIndex switch
            {
                1 => DataTools.SortByCostAscending,
                2 => DataTools.SortByCostDescending,
                _ => DataTools.SortByName
            };

            displayedItems = DataTools.Sort(displayedItems, orderItems);
            int index = displayedItems.FindIndex(item => ReferenceEquals(item, selectedItem));

            _isUpdatingView = true;
            try
            {
                _itemsListBox.ClearSelected();
                _itemsListBox.DataSource = displayedItems;
                _itemsListBox.SelectedIndex = index;
            }
            finally
            {
                _isUpdatingView = false;
            }

            _itemsListBox_SelectedIndexChanged(this, EventArgs.Empty);
        }

        /// <summary>
        /// Обновляет список при изменении поиска или порядка сортировки.
        /// </summary>
        private void _itemsViewOptions_Changed(object? sender, EventArgs e)
        {
            RefreshItems(_itemsListBox.SelectedItem as Item);
        }

        /// <summary>
        /// Обновляет список после завершения редактирования названия или цены.
        /// </summary>
        private void _itemTextBox_Validated(object? sender, EventArgs e)
        {
            if (_itemsListBox.SelectedItem is Item item)
            {
                RefreshItems(item);
            }
        }
        /// <summary>
        /// Обрабатывает изменения наименования товара
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _nameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingView && _itemsListBox.SelectedItem is Item selectedItem)
            {
                try
                {
                    bool changed = selectedItem.Name != _nameTextBox.Text;
                    selectedItem.Name = _nameTextBox.Text;
                    _nameTextBox.BackColor = SystemColors.Window;
                    if (changed)
                    {
                        ItemsChanged?.Invoke(this, EventArgs.Empty);
                    }
                }
                catch (ArgumentException)
                {
                    _nameTextBox.BackColor = Color.Red;
                }
            }
        }
        /// <summary>
        /// Обрабатывает изменение описания товара
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _descriptionTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingView && _itemsListBox.SelectedItem is Item selectedItem)
            {
                try
                {
                    bool changed = selectedItem.Info != _descriptionTextBox.Text;
                    selectedItem.Info = _descriptionTextBox.Text;
                    _descriptionTextBox.BackColor = SystemColors.Window;
                    if (changed)
                    {
                        ItemsChanged?.Invoke(this, EventArgs.Empty);
                    }
                }
                catch (ArgumentException)
                {
                    _descriptionTextBox.BackColor = Color.Red;
                }
            }
        }
        /// <summary>
        /// Обрабатывает изменение цены товара
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _costTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingView && _itemsListBox.SelectedItem is Item selectedItem)
            {
                if (double.TryParse(_costTextBox.Text, out double cost))
                {
                    try
                    {
                        bool changed = !selectedItem.Cost.Equals(cost);
                        selectedItem.Cost = cost;
                        _costTextBox.BackColor = SystemColors.Window;
                        if (changed)
                        {
                            ItemsChanged?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        _costTextBox.BackColor = Color.Red;
                    }
                }
                else
                {
                    _costTextBox.BackColor = Color.Red;
                }
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки случайных значений товара
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _itemsRandomButton_Click(object sender, EventArgs e)
        {
            var item = ItemFactory.GetRandomItem();
            _items.Add(item);
            RefreshItems(item);
            ItemsChanged?.Invoke(this, EventArgs.Empty);
        }
        /// <summary>
        /// Проверка выбранной категории товара и присвоение её выбранному товару.
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _itemsCategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingView && _itemsCategoryComboBox.SelectedItem is Category selectedCategory && _itemsListBox.SelectedItem is Item selectedItem
                && selectedItem.Category != selectedCategory)
            {
                selectedItem.Category = selectedCategory;
                ItemsChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}

using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Вкладка для управления корзинами покупателей.
    /// </summary>
    public partial class CartsTab : UserControl
    {
        /// <summary>Возникает после оформления заказа.</summary>
        public event EventHandler<EventArgs>? OrderCreated;

        /// <summary>
        /// Список товаров.
        /// </summary>
        private List<Item> _items = new List<Item>();

        /// <summary>
        /// Список покупателей.
        /// </summary>
        private List<Customer> _customers = new List<Customer>();

        /// <summary>
        /// Текущий выбранный покупатель.
        /// </summary>
        private Customer? _currentCustomer;

        /// <summary>
        /// Возвращает и задаёт список товаров, отображаемых на вкладке.
        /// </summary>
        public List<Item> Items
        {
            get { return _items; }
            set
            {
                _items = value;
                _itemsListBox.DataSource = _items;
            }
        }

        /// <summary>
        /// Возвращает и задаёт список покупателей, отображаемых на вкладке.
        /// </summary>
        public List<Customer> Customers
        {
            get { return _customers; }
            set
            {
                _customers = value;
                _customerComboBox.DataSource = _customers;
                _customerComboBox.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Возвращает и задаёт текущего выбранного покупателя.
        /// </summary>
        private Customer? CurrentCustomer
        {
            get { return _currentCustomer; }
            set { _currentCustomer = value; }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="CartsTab"/>.
        /// </summary>
        public CartsTab()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обновляет данные вкладки по текущим спискам товаров и покупателей:
        /// перезаполняет список товаров и выпадающий список покупателей, сохраняя выбранного
        /// покупателя, если он остался в списке, и обновляет его корзину и стоимость.
        /// </summary>
        public void RefreshData()
        {
            Customer? previousCustomer = CurrentCustomer;

            _itemsListBox.DataSource = null;
            _itemsListBox.DataSource = _items;

            _customerComboBox.DataSource = null;
            _customerComboBox.DataSource = _customers;
            _customerComboBox.SelectedIndex = previousCustomer == null ? -1 : _customers.IndexOf(previousCustomer);

            CurrentCustomer = _customerComboBox.SelectedItem as Customer;
            UpdateDiscounts();
            UpdateCart();
        }

        /// <summary>
        /// Обрабатывает выбор покупателя в выпадающем списке и показывает товары его корзины.
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _customerComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentCustomer = _customerComboBox.SelectedItem as Customer;
            UpdateDiscounts();
            UpdateCart();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки добавления выбранного товара в корзину текущего покупателя.
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _addToCartButton_Click(object sender, EventArgs e)
        {
            if (CurrentCustomer != null && _itemsListBox.SelectedItem is Item selectedItem)
            {
                CurrentCustomer.Cart.Items.Add(selectedItem);
                UpdateCart();
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки удаления выбранного товара из корзины текущего покупателя.
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _removeItemButton_Click(object sender, EventArgs e)
        {
            if (CurrentCustomer != null && _cartListBox.SelectedIndex >= 0)
            {
                // Равные по данным товары могут быть разными объектами.
                CurrentCustomer.Cart.Items.RemoveAt(_cartListBox.SelectedIndex);
                UpdateCart();
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки очистки корзины текущего покупателя.
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _clearCartButton_Click(object sender, EventArgs e)
        {
            if (CurrentCustomer != null)
            {
                CurrentCustomer.Cart.Items.Clear();
                UpdateCart();
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки создания заказа: переносит товары из корзины
        /// текущего покупателя в новый заказ, добавляет заказ покупателю и очищает корзину.
        /// Для приоритетного покупателя создаётся <see cref="PriorityOrder"/>, для остальных — <see cref="Order"/>.
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Данные события</param>
        private void _createOrderButton_Click(object sender, EventArgs e)
        {
            if (CurrentCustomer != null && CurrentCustomer.Cart.Items.Count > 0)
            {
                Order order;
                if (CurrentCustomer.IsPriority)
                {
                    order = new PriorityOrder(
                        CurrentCustomer.Address,
                        CurrentCustomer.Cart.Items,
                        DateTime.Today,
                        PriorityOrder.AvailableDeliveryTimes[0]);
                }
                else
                {
                    order = new Order(CurrentCustomer.Address, CurrentCustomer.Cart.Items);
                }

                foreach (IDiscount discount in _discountsCheckedListBox.CheckedItems)
                {
                    order.DiscountAmount += discount.Apply(order.Items);
                }

                foreach (IDiscount discount in CurrentCustomer.Discounts)
                {
                    discount.Update(order.Items);
                }

                CurrentCustomer.Orders.Add(order);
                CurrentCustomer.Cart.Items.Clear();
                UpdateDiscounts();
                UpdateCart();
                OrderCreated?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Обновляет отображение корзины текущего покупателя: список товаров и общую стоимость.
        /// Если покупатель не выбран, список пуст, а стоимость равна нулю.
        /// </summary>
        private void UpdateCart()
        {
            _cartListBox.DataSource = null;
            if (CurrentCustomer != null)
            {
                _cartListBox.DataSource = CurrentCustomer.Cart.Items;
                _amountValueLabel.Text = CurrentCustomer.Cart.Amount.ToString("N2");
            }
            else
            {
                _amountValueLabel.Text = 0.0.ToString("N2");
            }

            UpdateDiscountAmount();
        }

        /// <summary>Показывает скидки покупателя и включает их при смене покупателя.</summary>
        private void UpdateDiscounts()
        {
            _discountsCheckedListBox.Items.Clear();
            if (CurrentCustomer != null)
            {
                foreach (IDiscount discount in CurrentCustomer.Discounts)
                {
                    _discountsCheckedListBox.Items.Add(discount, true);
                }
            }
        }

        /// <summary>Пересчитывает скидку и итоговую сумму до оформления заказа.</summary>
        /// <param name="changedIndex">Индекс галочки, которая сейчас меняется.</param>
        /// <param name="newState">Новое состояние этой галочки.</param>
        private void UpdateDiscountAmount(int changedIndex = -1, CheckState newState = CheckState.Unchecked)
        {
            double discountAmount = 0;
            double amount = CurrentCustomer?.Cart.Amount ?? 0;

            if (CurrentCustomer != null)
            {
                for (int i = 0; i < _discountsCheckedListBox.Items.Count; i++)
                {
                    bool isChecked = i == changedIndex
                        ? newState == CheckState.Checked
                        : _discountsCheckedListBox.GetItemChecked(i);
                    if (isChecked && _discountsCheckedListBox.Items[i] is IDiscount discount)
                    {
                        discountAmount += discount.Calculate(CurrentCustomer.Cart.Items);
                    }
                }
            }

            _discountAmountValueLabel.Text = discountAmount.ToString("N2");
            _totalValueLabel.Text = (amount - discountAmount).ToString("N2");
        }

        /// <summary>Обновляет сумму при изменении выбранных скидок.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Новое состояние галочки.</param>
        private void _discountsCheckedListBox_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            UpdateDiscountAmount(e.Index, e.NewValue);
        }
    }
}

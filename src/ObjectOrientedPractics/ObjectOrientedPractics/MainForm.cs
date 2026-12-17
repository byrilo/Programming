using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.View.Tabs;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics
{
    public partial class MainForm : Form
    {
        /// <summary>
        /// Хранилище данных приложения
        /// </summary>
        private Store _store = new Store();

        /// <summary>
        /// Создаёт главное окно и передаёт данные магазина во вкладки.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            _itemsTab.Items = _store.Items;
            customersTab1.Customers = _store.Customers;
            cartsTab1.Items = _store.Items;
            cartsTab1.Customers = _store.Customers;
            _ordersTab.Customers = _store.Customers;
            _itemsTab.ItemsChanged += OnStoreDataChanged;
            customersTab1.CustomersChanged += OnStoreDataChanged;
            cartsTab1.OrderCreated += OnOrderCreated;
        }

        /// <summary>Обновляет корзины и заказы при изменении товаров или покупателей.</summary>
        private void OnStoreDataChanged(object? sender, EventArgs e)
        {
            cartsTab1.RefreshData();
            _ordersTab.RefreshData();
        }

        /// <summary>Показывает новый заказ и обновляет бонусы покупателя.</summary>
        private void OnOrderCreated(object? sender, EventArgs e)
        {
            _ordersTab.RefreshData();
            customersTab1.RefreshData();
        }
    }
}

namespace EventsDemo
{
    /// <summary>Редактирует общий контакт и показывает изменения из других окон.</summary>
    public class EventForm : Form
    {
        private readonly TextBox _fullNameTextBox = new() { Dock = DockStyle.Fill };
        private readonly TextBox _phoneNumberTextBox = new() { Dock = DockStyle.Fill };
        private readonly TextBox _addressTextBox = new() { Dock = DockStyle.Fill };
        private Contact? _contact;

        /// <summary>Меняет контакт и переподключает его обработчики.</summary>
        public Contact? Contact
        {
            get { return _contact; }
            set
            {
                if (ReferenceEquals(_contact, value))
                {
                    return;
                }

                if (_contact != null)
                {
                    _contact.FullNameChanged -= OnFullNameChanged;
                    _contact.PhoneNumberChanged -= OnPhoneNumberChanged;
                    _contact.AddressChanged -= OnAddressChanged;
                }

                _contact = value;
                if (_contact != null)
                {
                    _contact.FullNameChanged += OnFullNameChanged;
                    _contact.PhoneNumberChanged += OnPhoneNumberChanged;
                    _contact.AddressChanged += OnAddressChanged;
                }

                OnFullNameChanged(this, EventArgs.Empty);
                OnPhoneNumberChanged(this, EventArgs.Empty);
                OnAddressChanged(this, EventArgs.Empty);
            }
        }

        /// <summary>Создаёт окно с тремя полями и кнопкой закрытия.</summary>
        public EventForm()
        {
            Text = "Main Window";
            ClientSize = new Size(280, 245);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                Padding = new Padding(12)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            AddField(layout, "Full Name", _fullNameTextBox);
            AddField(layout, "Phone Number", _phoneNumberTextBox);
            AddField(layout, "Address", _addressTextBox);
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var closeButton = new Button { Text = "Close", Anchor = AnchorStyles.Right, AutoSize = true };
            closeButton.Click += (_, _) => Close();
            layout.Controls.Add(closeButton, 0, 7);
            Controls.Add(layout);

            _fullNameTextBox.TextChanged += (_, _) =>
            {
                if (Contact != null) Contact.FullName = _fullNameTextBox.Text;
            };
            _phoneNumberTextBox.TextChanged += (_, _) =>
            {
                if (Contact != null) Contact.PhoneNumber = _phoneNumberTextBox.Text;
            };
            _addressTextBox.TextChanged += (_, _) =>
            {
                if (Contact != null) Contact.Address = _addressTextBox.Text;
            };
        }

        /// <summary>Отписывает окно от контакта перед освобождением ресурсов.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Contact = null;
            }

            base.Dispose(disposing);
        }

        /// <summary>Добавляет подпись и поле ввода в две строки таблицы.</summary>
        private static void AddField(TableLayoutPanel layout, string label, TextBox textBox)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(new Label { Text = label, AutoSize = true });
            layout.Controls.Add(textBox);
        }

        private void OnFullNameChanged(object? sender, EventArgs e)
        {
            _fullNameTextBox.Text = Contact?.FullName ?? string.Empty;
        }

        private void OnPhoneNumberChanged(object? sender, EventArgs e)
        {
            _phoneNumberTextBox.Text = Contact?.PhoneNumber ?? string.Empty;
        }

        private void OnAddressChanged(object? sender, EventArgs e)
        {
            _addressTextBox.Text = Contact?.Address ?? string.Empty;
        }
    }
}

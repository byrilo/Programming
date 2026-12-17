namespace EventsDemo
{
    /// <summary>Хранит данные контакта и уведомляет формы об изменениях.</summary>
    public class Contact
    {
        private string _fullName = string.Empty;
        private string _phoneNumber = string.Empty;
        private string _address = string.Empty;

        /// <summary>Возникает при изменении имени.</summary>
        public event EventHandler<EventArgs>? FullNameChanged;

        /// <summary>Возникает при изменении номера телефона.</summary>
        public event EventHandler<EventArgs>? PhoneNumberChanged;

        /// <summary>Возникает при изменении адреса.</summary>
        public event EventHandler<EventArgs>? AddressChanged;

        /// <summary>Возвращает и задаёт имя контакта.</summary>
        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (_fullName == value)
                {
                    return;
                }

                _fullName = value;
                FullNameChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>Возвращает и задаёт телефон контакта.</summary>
        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                if (_phoneNumber == value)
                {
                    return;
                }

                _phoneNumber = value;
                PhoneNumberChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>Возвращает и задаёт адрес контакта.</summary>
        public string Address
        {
            get { return _address; }
            set
            {
                if (_address == value)
                {
                    return;
                }

                _address = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model
{
    public class Address : ICloneable, IEquatable<Address>
    {
        /// <summary>Возникает при изменении любого поля адреса.</summary>
        public event EventHandler<EventArgs>? AddressChanged;

        /// <summary>
        /// Индекс получателя.
        /// </summary>
        private int _index;
        /// <summary>
        /// Страна получателя.
        /// </summary>
        private string _country = string.Empty;
        /// <summary>
        /// Город получателя.
        /// </summary>
        private string _city = string.Empty;
        /// <summary>
        /// Улица получателя.
        /// </summary>
        private string _street = string.Empty;
        /// <summary>
        /// Подьезд получателя.
        /// </summary>
        private string _building = string.Empty;
        /// <summary>
        /// Квартира получателя.
        /// </summary>
        private string _apartment = string.Empty;

        /// <summary>
        /// Свойство для получения и установки индекса. Индекс должен быть шестизначным числом.
        /// </summary>
        public int Index
        {
            get { return _index; }
            set
            {
                if (value < 100000 || value > 999999)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Индекс должен быть шестизначным числом.");
                }
                if (_index == value)
                {
                    return;
                }

                _index = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Свойство для получения и установки страны. Страна должна быть не длиннее 50 символов.
        /// </summary>
        public string Country
        {
            get { return _country; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 50, nameof(Country));
                if (_country == value)
                {
                    return;
                }

                _country = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Город получателя. Свойство для получения и установки города. Город должен быть не длиннее 50 символов.
        /// </summary>
        public string City
        {
            get { return _city; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 50, nameof(City));
                if (_city == value)
                {
                    return;
                }

                _city = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Улица получателя. Свойство для получения и установки улицы. Улица должна быть не длиннее 100 символов.
        /// </summary>
        public string Street
        {
            get { return _street; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 100, nameof(Street));
                if (_street == value)
                {
                    return;
                }

                _street = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Подьезд получателя. Свойство для получения и установки подъезда. Подьезд должен быть не длиннее 10 символов.
        /// </summary>
        public string Building
        {
            get { return _building; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 10, nameof(Building));
                if (_building == value)
                {
                    return;
                }

                _building = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Квартира получателя. Свойство для получения и установки квартиры. Квартира должна быть не длиннее 10 символов.
        /// </summary>
        public string Apartment
        {
            get { return _apartment; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 10, nameof(Apartment));
                if (_apartment == value)
                {
                    return;
                }

                _apartment = value;
                AddressChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        /// <summary>
        /// Конструктор класса Address, который инициализирует новый экземпляр адреса с пустыми значениями.
        /// </summary>
        public Address()
        {
        }
        /// <summary>
        /// Конструктор класса Address, который инициализирует новый экземпляр адреса с заданными значениями.
        /// </summary>
        /// <param name="index">Индекс адреса.</param>
        /// <param name="country">Страна адреса.</param>
        /// <param name="city">Город адреса.</param>
        /// <param name="street">Улица адреса.</param>
        /// <param name="building">Номер здания адреса.</param>
        /// <param name="apartment">Номер квартиры адреса.=</param>
        public Address(int index, string country, string city, string street, string building, string apartment)
        {
            Index = index;
            Country = country;
            City = city;
            Street = street;
            Building = building;
            Apartment = apartment;
        }

        /// <summary>
        /// Создаёт независимую копию адреса, включая незаполненный адрес.
        /// </summary>
        /// <returns>Копия адреса.</returns>
        public object Clone()
        {
            // Подписчики исходного адреса не должны получать события копии.
            var copy = (Address)MemberwiseClone();
            copy.AddressChanged = null;
            return copy;
        }

        /// <summary>
        /// Сравнивает все составляющие адресов с учётом регистра строк.
        /// </summary>
        /// <param name="other">Адрес для сравнения.</param>
        /// <returns>Истина, если все составляющие совпадают.</returns>
        public bool Equals(Address? other)
        {
            if (other == null)
            {
                return false;
            }

            if (object.ReferenceEquals(this, other))
            {
                return true;
            }

            return Index == other.Index && Country == other.Country
                && City == other.City && Street == other.Street
                && Building == other.Building && Apartment == other.Apartment;
        }

        /// <inheritdoc />
        public override bool Equals(object? other)
        {
            if (other == null)
            {
                return false;
            }

            if (other is not Address)
            {
                return false;
            }

            if (object.ReferenceEquals(this, other))
            {
                return true;
            }

            var otherAddress = (Address)other;
            return Equals(otherAddress);
        }


    }
}

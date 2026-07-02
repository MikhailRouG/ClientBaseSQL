using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data.SqlClient;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;

namespace P16
{
    /// <summary>
    /// Interaction logic for AddWindow.xaml
    /// </summary>
    public partial class AddWindow : Window
    {
        public AddWindow(MSAccessEntities ms)
        {
            InitializeComponent();
            cancelBtn.Click += delegate { DialogResult = false; };

            OkBtn.Click += delegate
            {
                if (string.IsNullOrWhiteSpace(SurnameText.Text))
                {
                    MessageBox.Show("Enter surname.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(NameText.Text))
                {
                    MessageBox.Show("Enter name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Nullable<int> phone = null;
                if (!string.IsNullOrWhiteSpace(PhoneText.Text))
                {
                    if (!int.TryParse(PhoneText.Text, out int parsedPhone))
                    {
                        MessageBox.Show("Phone number must contain digits only.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    phone = parsedPhone;
                }

                if (!string.IsNullOrWhiteSpace(EmailText.Text) && !EmailText.Text.Contains("@"))
                {
                    MessageBox.Show("Enter a valid email address.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var customer = new Customer()
                {
                    Surname = SurnameText.Text.Trim(),
                    Name = NameText.Text.Trim(),
                    Name2 = Name2Text.Text.Trim(),
                    Phone = phone,
                    Email = EmailText.Text.Trim()
                };
                ms.Customer.Add(customer);
                ms.SaveChanges();
                DialogResult = true;
                Close();
            };
        }
    }
}

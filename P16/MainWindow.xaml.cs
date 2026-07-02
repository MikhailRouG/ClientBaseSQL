using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using System.Data.Entity;
using System.Security.Cryptography;

namespace P16
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private string login;
        private string password;
        DataBaseEntities data;
        public MainWindow()
        {
            InitializeComponent();
            data = new DataBaseEntities();
            data.Verification.Load();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            login = LoginText.Text.Trim();
            password = PasswordText.Text;
            ErrorText.Content = string.Empty;

            if (string.IsNullOrEmpty(login))
            {
                ErrorText.Content = "Enter login";
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                ErrorText.Content = "Enter password";
                return;
            }

            if (Verification())
            {
                DBState.Content = "Open";
                MSState.Content = "Open";
                Window2 window2 = new Window2();
                window2.Show();
                Close();
            }
            else
            {
                ErrorText.Content = "Invalid login or password";
            }
        }

        /// <summary>
        /// Checks login and password against the Verification table
        /// </summary>
        /// <returns></returns>
        private bool Verification()
        {
            string hashedPassword = HashPassword(password);
            if (data.Verification.Where(w => w.Email == login && w.Password == hashedPassword).Count() > 0)
            {
                return true;
            }
            return false;
        }

        private string HashPassword(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}

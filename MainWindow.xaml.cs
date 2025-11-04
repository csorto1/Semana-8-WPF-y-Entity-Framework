using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using WpfEfCoreSimpleApp_NET8.Models;

namespace WpfEfCoreSimpleApp_NET8
{
    public partial class MainWindow : Window
    {
        private readonly AppDbContext _db = new();

        public MainWindow()
        {
            InitializeComponent();
            _db.Database.EnsureCreated();
            _db.SeedIfEmpty();
            LoadData();
        }

        private void LoadData()
        {
            dgCustomers.ItemsSource = _db.Customers.AsNoTracking().OrderBy(c => c.CustomerId).ToList();
            dgOrders.ItemsSource = null;
        }

        private void dgCustomers_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgCustomers.SelectedItem is Customer c)
            {
                var orders = _db.Orders.Where(o => o.CustomerId == c.CustomerId)
                                       .OrderBy(o => o.OrderDate)
                                       .ToList();
                dgOrders.ItemsSource = orders;
            }
            else
            {
                dgOrders.ItemsSource = null;
            }
        }

        private void AddCustomer_Click(object sender, RoutedEventArgs e)
        {
            var newC = new Customer { Name = "Nuevo cliente", City = "Ciudad", Phone = "" };
            _db.Customers.Add(newC);
            _db.SaveChanges();
            LoadData();
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Re-attach editable items to context and save
                foreach (var item in dgCustomers.Items)
                {
                    if (item is Customer c)
                    {
                        var entry = _db.Customers.Find(c.CustomerId);
                        if (entry != null)
                        {
                            entry.Name = c.Name;
                            entry.City = c.City;
                            entry.Phone = c.Phone;
                        }
                    }
                }

                if (dgOrders.ItemsSource != null)
                {
                    foreach (var item in dgOrders.Items)
                    {
                        if (item is Order o)
                        {
                            var entry = _db.Orders.Find(o.OrderId);
                            if (entry != null)
                            {
                                entry.OrderDate = o.OrderDate;
                                entry.Amount = o.Amount;
                            }
                        }
                    }
                }

                _db.SaveChanges();
                LoadData();
                MessageBox.Show("Cambios guardados.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}");
            }
        }

        private void DeleteCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (dgCustomers.SelectedItem is not Customer c) return;
            if (MessageBox.Show("¿Eliminar cliente y sus pedidos?", "Confirmar", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            var customer = _db.Customers.Include(x => x.Orders).First(x => x.CustomerId == c.CustomerId);
            _db.Orders.RemoveRange(customer.Orders);
            _db.Customers.Remove(customer);
            _db.SaveChanges();
            LoadData();
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (dgCustomers.SelectedItem is not Customer c)
            {
                MessageBox.Show("Seleccione un cliente para agregar un pedido.");
                return;
            }
            var order = new Order { CustomerId = c.CustomerId, OrderDate = DateTime.Today, Amount = 0m };
            _db.Orders.Add(order);
            _db.SaveChanges();
            dgCustomers_SelectionChanged(null!, null!);
        }

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem is not Order o) return;
            _db.Orders.Remove(o);
            _db.SaveChanges();
            dgCustomers_SelectionChanged(null!, null!);
        }
    }
}

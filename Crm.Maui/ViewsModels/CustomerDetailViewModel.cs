using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Crm.Maui.Models;
using Crm.Maui.Persistence;
using Crm.Maui.Views;
using Microsoft.EntityFrameworkCore;

namespace Crm.Maui.ViewsModels
{
    public partial class CustomerDetailViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private Customer _customer;

        public Func<Customer, Task> ParentRefreshAction { get; set; }

        public virtual void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out object? currentItem))
            {
                Customer = (Customer) currentItem;
            }
            // Sirve para pasarle datos al otro formulario
            if (query.TryGetValue("ParentRefreshAction",
               out object? parentRefreshAction))
            {
                ParentRefreshAction = (Func<Customer, Task>)parentRefreshAction;
            }

            query.Clear();
        }

        [RelayCommand]
        public async Task ShowEditFormAsync()
        {
            CrmDbContext dbContext = new CrmDbContext();
            Customer? editedItem = await dbContext.Customers.FirstOrDefaultAsync<Customer>(c => c.Id == Customer.Id);
            await Shell.Current.GoToAsync
            (nameof(CustomerEditPage),
            parameters: new Dictionary<string, object>
            {
                {"Item", editedItem },
                {"ParentRefreshAction", (Func<Customer, Task>) ItemEditedAsync},
                {"IsNewItem", false}
            });
        }

        //Esto se ejecutara cuand se le de a guardar
        public async Task ItemEditedAsync(Customer customer)
        {
            Customer = customer;
            await ParentRefreshAction(customer);
        }
    }
}

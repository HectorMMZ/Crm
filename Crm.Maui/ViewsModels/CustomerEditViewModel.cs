using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Crm.Maui.Persistence;
using Crm.Maui.Views;
using Microsoft.EntityFrameworkCore;

namespace Crm.Maui.ViewsModels
{
    public partial class CustomerEditViewModel: CustomerDetailViewModel
    {
        [ObservableProperty]
        private bool _isNewItem;

        [ObservableProperty]
        private string _customerEditTitle;

        //[ObservableProperty]
        //private Customer _cust;

        //protected Func<Customer,Task> ParentRefreshAction {  get; set; }

        public override void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query != null)
            {
                //if (query.TryGetValue("Item", out var CurrentCustomer))
                //{
                //    Cust = (Customer)CurrentCustomer;
                //}
                //if (query.TryGetValue("ParameterRefreshAction",out object? parentRefreshAction))
                //{
                //    ParentRefreshAction = (Func<Customer, Task>)parentRefreshAction;
                //}
                if (query.TryGetValue(
                    "IsNewItem", out object? isNew))
                {
                    IsNewItem = (bool)isNew;
                    CustomerEditTitle =
                        IsNewItem ? "Nuevo Contacto" : "Editar Contacto";
                }
                base.ApplyQueryAttributes(query);
                query.Clear();
            }
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            // Guardar en la base de datos a un nuevo cliente
            using CrmDbContext dbContext= new CrmDbContext();
            if (IsNewItem)
            {
                await dbContext.Customers.AddAsync(Customer);
            }
            else
            {
                dbContext.Customers.Attach(Customer);
                dbContext.Entry(Customer).State = EntityState.Modified;
            }
            await dbContext.SaveChangesAsync();

            // Agregamos/actualizamos el nuevo cliente a la colección Customers de la pantalla padre invocando 
            // a ParentRefreshAction
            await ParentRefreshAction(Customer);

            // Regresar a la pantalla padre
            await Shell.Current.GoToAsync("..");
        }
    }
}

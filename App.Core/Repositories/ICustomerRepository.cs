using App.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Core.Repositories
{
    public interface ICustomerRepository
    {
        List<GetCustomerResponseEntity> GetCustomerDetails();
        public void InsertCustomer (InsertCustomerRequestEntity entity);
        public void UpdateCustomer(UpdateCustomerRequestEntity entity);
        public void DeleteCustomer(DeleteCustomerRequestEntity id);
    }
}

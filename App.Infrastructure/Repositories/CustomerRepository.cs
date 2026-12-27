using App.Core.Entities;
using App.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private static List<GetCustomerResponseEntity> _customer = new List<GetCustomerResponseEntity>
        {
            new GetCustomerResponseEntity()
            {
                Id = 1,
                Name = "Himanshu",
                Email = "abc@gmail.com",
                Address = "Hargobind Avenue"
            },
            {
            new GetCustomerResponseEntity
            {
                 Id = 2,
                 Name = "Aman",
                 Email = "xyz@gmail.com",
                 Address = "Paradise Colony"
             }
            }
        };

        List<GetCustomerResponseEntity> ICustomerRepository.GetCustomerDetails()
        {
            return _customer;
        }
        public void InsertCustomer(InsertCustomerRequestEntity entity)
        {
            var count = _customer.Count + 1;
            GetCustomerResponseEntity customer = new GetCustomerResponseEntity()
            {
                Id = count,
                Name = entity.Name,
                Email = entity.Email,
                Address = entity.Address,
            };
            _customer.Add(customer);
            
        }
        public void UpdateCustomer(UpdateCustomerRequestEntity input)
        {
            var customer = _customer.FirstOrDefault(x => x.Id == input.Id);

            if (customer == null)
            {
                throw new Exception($"Customer with {input.Id} is not found");
            }

            customer.Name = input.Name;
            customer.Email = input.Email;
            customer.Address = input.Address;
        }
        public void DeleteCustomer(DeleteCustomerRequestEntity id)
        {
            var customer = _customer.FirstOrDefault(x => x.Id == id.Id);
            if(customer == null)
            {
                throw new Exception($"Student with {id.Id} is not found");
            }
            _customer.Remove(customer);
        }


    }
}

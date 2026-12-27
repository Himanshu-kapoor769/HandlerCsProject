using App.Core.Entities;
using App.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private static List<GetEmployeeResponseEntity> employees = new List<GetEmployeeResponseEntity>()
        {
            new GetEmployeeResponseEntity()
            {
                Id = 1,
                Name = "Rahul",
                Email = "rahul@123",
                Address = "Dutta Enclave"
            },
            new GetEmployeeResponseEntity()
            {
                Id = 2,
                Name = "Aman",
                Email = "Aman@234",
                Address = "Majitha Road"
            }

        };
        
        public List<GetEmployeeResponseEntity> GetEmployeeDetails()
        {
            return employees;
        }

        public void InsertEmployee(InsertEmployeeRequestEntity entity)
        {
            var count = employees.Count + 1;

            GetEmployeeResponseEntity _emp = new GetEmployeeResponseEntity()
            {
                Id = count,
                Name = entity.Name,
                Email = entity.Email,
                Address = entity.Address,
            };
            employees.Add(_emp);

        }

        public void UpdateEmployee(UpdateEmployeeRequestEntity entity)
        {
             var emp = employees.FirstOrDefault(x => x.Id == entity.Id);
            if (emp == null)
            {
                throw new Exception($"No data found for {entity.Id}");
            }
            emp.Name = entity.Name;
            emp.Email = entity.Email;
            emp.Address = entity.Address;
        }
    }
}

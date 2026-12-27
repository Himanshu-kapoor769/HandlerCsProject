using App.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Core.Repositories
{
    public interface IEmployeeRepository
    {
        public List<GetEmployeeResponseEntity> GetEmployeeDetails();
        public void InsertEmployee(InsertEmployeeRequestEntity entity);

        public void UpdateEmployee(UpdateEmployeeRequestEntity entity);
    }
}

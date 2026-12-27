using App.Application.Command;
using App.Application.Mapper;
using App.Core.Entities;
using App.Core.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Application.Handler
{
    public class EmployeeInsertHandler : IRequestHandler<EmployeeInsertCommand>
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeInsertHandler(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
        public Task Handle(EmployeeInsertCommand request, CancellationToken cancellationToken)
        {
            InsertEmployeeRequestEntity requestEntity = UserMapper.Mapper.Map<InsertEmployeeRequestEntity>(request);
            _employeeRepository.InsertEmployee(requestEntity);
            return Task.CompletedTask;
        }
    }
}

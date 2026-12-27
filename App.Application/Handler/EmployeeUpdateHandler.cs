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
    public class EmployeeUpdateHandler : IRequestHandler<EmployeeUpdateCommand>
    {
        private readonly IEmployeeRepository _repository;
        public EmployeeUpdateHandler(IEmployeeRepository repository)
        {
            _repository = repository;
        }
        public Task Handle(EmployeeUpdateCommand request, CancellationToken cancellationToken)
        {
            UpdateEmployeeRequestEntity entity = UserMapper.Mapper.Map<UpdateEmployeeRequestEntity>(request);
            _repository.UpdateEmployee(entity);
            return Task.CompletedTask;
        }
    }
}

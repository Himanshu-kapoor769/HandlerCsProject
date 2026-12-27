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
    public class UpdateCustomerHandler : IRequestHandler<CustomerUpdateCommand>
    {
        private readonly ICustomerRepository _repository;
        public UpdateCustomerHandler(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public Task Handle(CustomerUpdateCommand request, CancellationToken cancellationToken)
        {
            UpdateCustomerRequestEntity entity = UserMapper.Mapper.Map<UpdateCustomerRequestEntity>(request);
            _repository.UpdateCustomer(entity);
            return Task.CompletedTask;
        }
    }
}

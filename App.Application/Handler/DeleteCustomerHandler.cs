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
    public class DeleteCustomerHandler : IRequestHandler<DeleteCustomerCommand>
    {
        private readonly ICustomerRepository _customerRepository;
        public DeleteCustomerHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public Task Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
        {
            DeleteCustomerRequestEntity entity = UserMapper.Mapper.Map<DeleteCustomerRequestEntity>(request);
            _customerRepository.DeleteCustomer(entity);
            return Task.CompletedTask;
        }
    }
}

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
    public class InsertCustomerHandler : IRequestHandler<InsertCustomerCommand>
    {
        private readonly ICustomerRepository _customerRepository;
        public InsertCustomerHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        public Task Handle(InsertCustomerCommand request, CancellationToken cancellationToken)
        {
            InsertCustomerRequestEntity requestEntity = UserMapper.Mapper.Map<InsertCustomerRequestEntity>(request);
            _customerRepository.InsertCustomer(requestEntity);
            return Task.CompletedTask;
        }
    }
}

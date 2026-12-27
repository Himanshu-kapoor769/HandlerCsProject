using App.Application.Mapper;
using App.Application.Query;
using App.Application.ResponseMdls;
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
    public class GetCustomerHandler : IRequestHandler<GetCustomerQuery, List<GetCustomerResponseMdl>>
    {
        private readonly ICustomerRepository _customerRepository;
        public GetCustomerHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        Task<List<GetCustomerResponseMdl>> IRequestHandler<GetCustomerQuery, List<GetCustomerResponseMdl>>.Handle(GetCustomerQuery request, CancellationToken cancellationToken)
        {
            List<GetCustomerResponseEntity> responseEntity = _customerRepository.GetCustomerDetails();
            List<GetCustomerResponseMdl> response = UserMapper.Mapper.Map<List<GetCustomerResponseMdl>>(responseEntity);
            return Task.FromResult(response);
        }
    }
}

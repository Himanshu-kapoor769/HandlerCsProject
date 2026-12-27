using App.Application.Mapper;
using App.Application.Query;
using App.Application.ResponseMdls;
using App.Core.Entities;
using App.Core.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace App.Application.Handler
{
    public class GetEmployeeHandler : IRequestHandler<GetEmployeeQuery, List<GetEmployeeResponseMdl>>
    {
        private readonly IEmployeeRepository _employeeRepository;
        public GetEmployeeHandler(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

         Task<List<GetEmployeeResponseMdl>> IRequestHandler<GetEmployeeQuery, List<GetEmployeeResponseMdl>>.Handle(GetEmployeeQuery request, CancellationToken cancellationToken)
         {
            List<GetEmployeeResponseEntity> entity = _employeeRepository.GetEmployeeDetails();
            List<GetEmployeeResponseMdl> response = UserMapper.Mapper.Map<List<GetEmployeeResponseMdl>>(entity);
            return Task.FromResult(response);
         }
    }
}

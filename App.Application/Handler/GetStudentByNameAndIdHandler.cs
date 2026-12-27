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
    public class GetStudentByNameAndIdHandler : IRequestHandler<GetStudentByNameAndIdQuery, GetStudentResponseMdl>
    {
        private readonly IStudentRepository _repository;
        public GetStudentByNameAndIdHandler(IStudentRepository repository)
        {
            _repository = repository;
        }
        public Task<GetStudentResponseMdl> Handle(GetStudentByNameAndIdQuery request, CancellationToken cancellationToken)
        {
            GetStudentRequestEntity requestEntity = UserMapper.Mapper.Map<GetStudentRequestEntity>(request);
            GetStudentResponeEntity result = _repository.GetStudentByNameAndId(requestEntity);
            GetStudentResponseMdl response = UserMapper.Mapper.Map<GetStudentResponseMdl>(result);

            return Task.FromResult(response);
        }
    }
}

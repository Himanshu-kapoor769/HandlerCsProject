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
    public class GetStudentsHandler : IRequestHandler<GetStudentsQuery, List<GetStudentResponseMdl>>
    {
        private readonly IStudentRepository _respository;

        public GetStudentsHandler(IStudentRepository respository)
        {
            _respository = respository;
        }

        public Task<List<GetStudentResponseMdl>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
        {
            List<GetStudentResponeEntity> getStudentResponse = _respository.GetStudentDetails();
            List<GetStudentResponseMdl> response = UserMapper.Mapper.Map<List<GetStudentResponseMdl>>(getStudentResponse);
            return Task.FromResult(response);

        }
    }
}

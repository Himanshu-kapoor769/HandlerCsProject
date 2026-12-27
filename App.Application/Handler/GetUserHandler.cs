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
    public class GetUserHandler : IRequestHandler<QueryUser1, GetUserResponseMdl>
    {
        private readonly IRepository _repository;
        public GetUserHandler(IRepository repository)
        {
            _repository = repository;
        }
        public Task<GetUserResponseMdl> Handle(QueryUser1 request, CancellationToken cancellationToken)
        {
            GetUserResponseEntity1 getdetails = _repository.GetUserInfo();
            GetUserResponseMdl response = UserMapper.Mapper.Map<GetUserResponseMdl>(getdetails);
            return Task.FromResult(response);
        }
    }
}

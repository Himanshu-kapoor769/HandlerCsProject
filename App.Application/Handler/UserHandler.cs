using App.Application.Mapper;
using App.Core.Entities;
using App.Core.Repositories;
using MediatR;

namespace App.Application.Handler
{
    public class UserHandler : IRequestHandler<QueryUser, ResponseMdl>
    {
        private readonly IRepository _repository;
     
        public UserHandler(IRepository repository)
        {
            _repository = repository;
            
        }
        public Task<ResponseMdl> Handle(QueryUser request, CancellationToken cancellationToken)
        {
            //application -- Mdl Param(Query/Command) - request response (resposeMdl) --return
            //infrastructure --Enitity Param(request entity), retun (response entity)
            //query -> requestEnitiy
            //responseEntity -> resposeMdl
            GetUserRequestEntity requestEntity = UserMapper.Mapper.Map<GetUserRequestEntity>(request);
            ResponseEntity getUserDetail = _repository.GetUserDetails(requestEntity);
            ResponseMdl result = UserMapper.Mapper.Map<ResponseMdl>(getUserDetail);

            return Task.FromResult(result);
            
        }


        public void method(string name)  //no response, yes request
        {

        }

    }
}

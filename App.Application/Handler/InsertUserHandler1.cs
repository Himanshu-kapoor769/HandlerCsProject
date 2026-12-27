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
    public class InsertUserHandler1 : IRequestHandler<CommandInsert>
    {
        private readonly IRepository _repository;
        public InsertUserHandler1(IRepository repository)
        {
            _repository = repository;
        }
        public Task Handle(CommandInsert request, CancellationToken cancellationToken)
        {
           InsertUserRequestEntity1 requestEntity = UserMapper.Mapper.Map<InsertUserRequestEntity1>(request); //converting model to entity
           _repository.InsertUser1(requestEntity);
           return Task.CompletedTask;
        }
    }
}

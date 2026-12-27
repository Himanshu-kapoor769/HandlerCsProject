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
    public class InsertUserHander : IRequestHandler<CommandInsertUser>
    {
        private readonly IRepository _insertRepository;
        public InsertUserHander(IRepository insertRepository)
        {
            _insertRepository = insertRepository;
        }

        Task IRequestHandler<CommandInsertUser>.Handle(CommandInsertUser request, CancellationToken cancellationToken)
        {
            var entityRequest = UserMapper.Mapper.Map<InsertUserRequestEntity>(request);
            _insertRepository.InsertUser(entityRequest);
            return Task.CompletedTask;
        }
    }
}

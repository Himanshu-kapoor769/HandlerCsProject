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
    public class InsertStudentHandler : IRequestHandler<InsertStudentCommand>
    {
        private readonly IStudentRepository _repository;
        public InsertStudentHandler(IStudentRepository repository)
        {
            _repository = repository;
        }

        public Task Handle(InsertStudentCommand request, CancellationToken cancellationToken)
        {
            InsertStudentRequestEntity requestEntity = UserMapper.Mapper.Map<InsertStudentRequestEntity>(request);
            _repository.InsertStudent(requestEntity);
            return Task.CompletedTask;
                

        }
    }
}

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
    public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand>
    {
        private readonly IStudentRepository _repository;
        public DeleteStudentHandler(IStudentRepository repository)
        {
            _repository = repository;
        }
        public Task Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            DeleteStudentRequestEntity entity = UserMapper.Mapper.Map<DeleteStudentRequestEntity>(request);
            _repository.DeleteStudent(entity);
            return Task.CompletedTask;
        }
    }
}

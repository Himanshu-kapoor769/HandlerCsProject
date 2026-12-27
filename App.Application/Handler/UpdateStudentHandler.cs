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
    public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand>
    {
        private readonly IStudentRepository _repository;
        public UpdateStudentHandler(IStudentRepository repository)
        {
            _repository = repository;
        }
        public Task Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            UpdateStudentRequestEntity requestEntity = UserMapper.Mapper.Map<UpdateStudentRequestEntity>(request);
            _repository.UpdateStudent(requestEntity);
            return Task.CompletedTask;
        }
    }
}

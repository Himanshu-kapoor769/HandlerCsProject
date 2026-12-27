using App.Application.Command;
using App.Application.Handler;
using App.Application.Query;
using App.Application.ResponseMdls;
using App.Core.Entities;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Application.Mapper
{
    internal class UserMappingProfile: Profile
    {
        public UserMappingProfile()
        {
            CreateMap<ResponseMdl, ResponseEntity>().ReverseMap();
            CreateMap<CommandInsertUser, InsertUserRequestEntity>().ReverseMap();
            CreateMap<QueryUser, GetUserRequestEntity>();
            CreateMap<CommandInsert, InsertUserRequestEntity1>().ReverseMap();
            CreateMap<GetUserResponseMdl, GetUserResponseEntity1>().ReverseMap();
            CreateMap<GetStudentResponseMdl, GetStudentResponeEntity>().ReverseMap();
            CreateMap<GetStudentByNameAndIdQuery, GetStudentRequestEntity>();
            CreateMap<InsertStudentCommand, InsertStudentRequestEntity>().ReverseMap();
            CreateMap<UpdateStudentCommand, UpdateStudentRequestEntity>().ReverseMap();
            CreateMap<GetCustomerResponseMdl, GetCustomerResponseEntity>().ReverseMap();
            CreateMap<InsertCustomerCommand, InsertCustomerRequestEntity>().ReverseMap();
            CreateMap<CustomerUpdateCommand, UpdateCustomerRequestEntity>().ReverseMap();
            CreateMap<DeleteCustomerCommand, DeleteCustomerRequestEntity>().ReverseMap();
            CreateMap<DeleteStudentCommand, DeleteStudentRequestEntity>().ReverseMap();
            CreateMap<GetEmployeeResponseMdl, GetEmployeeResponseEntity>().ReverseMap();
            CreateMap<EmployeeInsertCommand, InsertEmployeeRequestEntity>().ReverseMap();
            CreateMap<EmployeeUpdateCommand, UpdateEmployeeRequestEntity>().ReverseMap();
        }
    }
}

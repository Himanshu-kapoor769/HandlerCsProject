using App.Core.Entities;
using App.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace App.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private static List<GetStudentResponeEntity> _students = new List<GetStudentResponeEntity>
        {
            new GetStudentResponeEntity()
            {
                Id = 1,
                FirstName = "Himanshu",
                LastName = "Kapoor",
                Address = "Hargobind Avenue"
            },
            new GetStudentResponeEntity()
            {
                Id = 2,
                FirstName = "Rishima",
                LastName = "Kapoor",
                Address = "Hargobind Avenue"
            }
        };

        public List<GetStudentResponeEntity> GetStudentDetails()
        {
            return _students;
        }
        public GetStudentResponeEntity GetStudentByNameAndId(GetStudentRequestEntity input)
        {
            GetStudentResponeEntity student = null!;

            if (input.Id != null && !string.IsNullOrEmpty(input.Name))
            {
                student = _students.FirstOrDefault(x => x.Id == input.Id && x.FirstName?.ToUpper() == input.Name?.ToUpper())!;
            }
            else if (input.Id != null)
            {
                student = _students.FirstOrDefault(x => x.Id == input.Id)!;
            }
            else if (!string.IsNullOrEmpty(input.Name))
            {
                student = _students.FirstOrDefault(x => x.FirstName?.ToUpper() == input.Name?.ToUpper())!;
            }
            else
            {
                throw new MissingFieldException("Value should be pass in the parameter");
            }

            if (student == null)
            {
                throw new InvalidDataException("Values are not correct");
            }

            return student;

        }

        public void InsertStudent(InsertStudentRequestEntity input)
        {
            var count = _students.Count + 1;
            GetStudentResponeEntity student = new GetStudentResponeEntity()
            {
                Id = count,
                FirstName = input.FirstName,
                LastName = input.LastName,
                Address = input.Address,
            };
            _students.Add(student);
            
        }
        public void UpdateStudent(UpdateStudentRequestEntity input)
        {
            var student = _students.FirstOrDefault(x => x.Id == input.Id);

            if (student == null)
            {
                throw new Exception($"Student with{input.Id} Was not found");
            }

            student.FirstName = input.FirstName;
            student.LastName = input.LastName;
            student.Address = input.Address;

        }
        public void DeleteStudent(DeleteStudentRequestEntity request)
        {
          // var count = _students.Exists(x => x.Id == id);

          //  if (!count)
          //  {
          //      throw new Exception($"Student with{id} Was not found");
          //  }
          //  _students.RemoveAll(x => x.Id == id);

            //Or

            var student = _students.FirstOrDefault(x => x.Id == request.Id);

            if (student == null)
            {
                throw new Exception($"Student with {request.Id} Was not found");
            }
            _students.Remove(student);

            //Or

          //  var obj = this.GetStudentByNameAndId(new GetStudentRequestEntity
           // {
            //    Id = id,
            //    Name = null!
           // });           
           // _students.Remove(obj);

        }
       
    }
}

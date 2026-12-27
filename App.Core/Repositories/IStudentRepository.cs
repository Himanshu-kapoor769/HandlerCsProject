using App.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Core.Repositories
{
    public interface IStudentRepository
    {
        public List<GetStudentResponeEntity> GetStudentDetails();
        public GetStudentResponeEntity GetStudentByNameAndId(GetStudentRequestEntity input);
        public void InsertStudent(InsertStudentRequestEntity input);
        public void UpdateStudent(UpdateStudentRequestEntity input);
        public void DeleteStudent(DeleteStudentRequestEntity entity);
    }
}

using App.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Core.Repositories
{
    public interface IRepository
    {
       public  ResponseEntity GetUserDetails(GetUserRequestEntity input);
       public void InsertUser(InsertUserRequestEntity input);
       public void InsertUser1(InsertUserRequestEntity1 input);
       public GetUserResponseEntity1 GetUserInfo();
      
    }
}

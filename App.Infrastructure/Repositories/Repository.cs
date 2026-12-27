using App.Core.Entities;
using App.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Infrastructure.Repositories
{
    public class Repository : IRepository
    {
        public ResponseEntity GetUserDetails(GetUserRequestEntity input)
        {
            return new ResponseEntity { FirstName = "Himanshu", LastName = "Kapoor", UserId = input.UserId };
        }

        public void InsertUser(InsertUserRequestEntity input)
        {
            Console.WriteLine(input.FirstName + " " + input.LastName);
        }
        public void InsertUser1(InsertUserRequestEntity1 input)
        {
            Console.WriteLine(input.Name + " " + input.Address);
        }
        public GetUserResponseEntity1 GetUserInfo()
        {
            return new GetUserResponseEntity1
            {
                Id = 1,
                Name = "Aman",
                Email = "Aman@12",
                MobileNum = 98768943
            };
        }
    }
}

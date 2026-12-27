using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Application
{
    public class QueryUser : IRequest<ResponseMdl>
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

}

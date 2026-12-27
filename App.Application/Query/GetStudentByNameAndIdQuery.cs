using App.Application.ResponseMdls;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Application.Query
{
    public class GetStudentByNameAndIdQuery: IRequest<GetStudentResponseMdl>
    {
        public int? Id { get; set; } = null;
        public string Name { get; set; } = string .Empty;

    }
}

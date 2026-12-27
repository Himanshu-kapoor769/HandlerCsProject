using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Core.Entities
{
    public class GetStudentRequestEntity
    {
        public int? Id { get; set; } = null;
        public string Name { get; set; } = string.Empty;

    }
}

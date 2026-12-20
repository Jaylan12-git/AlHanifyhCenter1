using Core.Entities;
using Core.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.GroupDto
{
    public class UpdateRegistration
    {
        public DateTime RegisterationDate { get; set; }
        public Money PayedAmount { get; set; }
        public Money RemainedAmount { get; set; }


    }
}

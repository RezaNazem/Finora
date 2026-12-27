using Finora.Domain.ProjectName.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finora.Domain.ProjectName.Models.ObjectValues
{
    public class UserName
    {
        public UserName(string value)
        {
            Value = value;
        }

        public string Value { get;private set; }

        public void SetValue(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new InvalidParamException();
            }
        }

       
    }
}

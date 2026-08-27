using System;
using System.Collections.Generic;
using System.Text;

namespace Properties.Domain.Exeptions
{
    public class BussinesRuleExeption : Exception
    {
        public BussinesRuleExeption(string message) : base(message)
        {

        }
        
    }
}

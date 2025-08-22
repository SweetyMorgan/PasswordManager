using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Models
{
    public class Password
    {
        public Guid AccountId { get; }
        public string Value { get; }
    }
}

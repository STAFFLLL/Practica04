using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica04.ViewModels
{
    public class DataMessage
    {
        public decimal Value { get; }
        public DataMessage(decimal value) => Value = value;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simpl3DatabaseEngine.Core
{
    public sealed class Row
    {
        private readonly Dictionary<string, object> _values;

        public Row(Dictionary<string, object> values)
        {
            _values = values;
        }

        //public object this[string columnName] => _values[columnName];

        public object this[string column]
        {
            get => _values[column];
            set => _values[column] = value;
        }


        public Dictionary<string, object> Values => _values;
    }

}

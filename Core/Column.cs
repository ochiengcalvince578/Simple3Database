using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simpl3DatabaseEngine.Core
{
    public sealed class Column
    {

        public string Name { get; }
        public DataType Type { get; }
        public bool IsPrimaryKey { get; }

        public bool IsUnique { get; }

        public bool IsNullable { get; }


        public Column(string name, DataType type, bool isPrimaryKey = false, bool isUnique = false, bool isNullable = false)
        {
            Name = name;
            Type = type;
            IsPrimaryKey = isPrimaryKey;
            IsUnique = isUnique;
            IsNullable = isNullable;
        }

    }
}

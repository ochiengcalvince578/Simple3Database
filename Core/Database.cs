using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simpl3DatabaseEngine.Core
{
    public sealed class Database
    {

        public Database()
        {
            Console.WriteLine("DATABASE INSTANCE CREATED: " + GetHashCode());
        }

        private readonly Dictionary<string, Table> _tables = new();

        public void CreateTable(TableSchema schema)
        {
            if (_tables.ContainsKey(schema.TableName))
                throw new InvalidOperationException("Table already exists");

            _tables[schema.TableName.ToLowerInvariant()] = new Table(schema);
            Console.WriteLine("CREATED TABLE: users");

        }

        public Table GetTable(string name)
        {
            Console.WriteLine("KNOWN TABLES: " + string.Join(",", _tables.Keys));

            if (!_tables.TryGetValue(name.ToLowerInvariant(), out var table))
                throw new InvalidOperationException("Table not found");

            return table;
        }

    }

}

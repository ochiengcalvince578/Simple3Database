using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simpl3DatabaseEngine.Core
{
    public sealed class TableSchema
    {
        public string TableName { get; }
        public IReadOnlyList<Column> Columns { get; }

        public TableSchema(string tableName, IEnumerable<Column> columns)
        {
            TableName = tableName;
            Columns = columns.ToList().AsReadOnly();


            if (Columns.Count(c => c.IsPrimaryKey) > 1)
                throw new InvalidOperationException("Only one primary key allowed.");

        }


        //constraints
        public Column? PrimaryKeyColumn =>
            Columns.SingleOrDefault(c => c.IsPrimaryKey);
         




    }

}

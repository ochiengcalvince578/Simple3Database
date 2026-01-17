using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simpl3DatabaseEngine.Core
{
    public sealed class Table
    {
        public TableSchema Schema { get; }
        //private readonly List<Row> _rows = new();
        private List<Row> _rows = new();

        private readonly HashSet<object> _primaryKeyIndex = new();


        public Table(TableSchema schema)
        {
            Schema = schema;
        }

        public void Insert(Row row)
        {
            ValidateRow(row);
            _rows.Add(row);
        }

        public IReadOnlyList<Row> Rows => _rows;

        private void ValidateRow(Row row)
        {

            // Check for extra columns not in schema

            foreach (var columnName in row.Values.Keys)
            {
                if (!Schema.Columns.Any(c => c.Name == columnName))
                {
                    throw new InvalidOperationException(
                        $"Column '{columnName}' does not exist in table schema.");
                }
            }


            foreach (var column in Schema.Columns)
            {
                // Column must exist
                if (!row.Values.TryGetValue(column.Name, out var value))
                {
                    throw new InvalidOperationException(
                        $"Missing value for column '{column.Name}'.");
                }

                // NOT NULL enforcement
                if (value == null)
                {
                    if (column.IsPrimaryKey)
                        throw new InvalidOperationException(
                            $"Primary key '{column.Name}' cannot be null.");

                    if (!column.IsNullable)
                        throw new InvalidOperationException(
                            $"Column '{column.Name}' cannot be null.");

                    continue;
                }

                // Type enforcement
                if (!IsValidType(column.Type, value))
                {
                    throw new InvalidOperationException(
                        $"Invalid type for column '{column.Name}'. Expected {column.Type}.");
                }

              
                if (column.IsPrimaryKey)
                {
                    if (_primaryKeyIndex.Contains(value))
                        throw new InvalidOperationException(
                            $"Duplicate primary key value '{value}'.");
                }
            }

          
            var pkColumn = Schema.PrimaryKeyColumn;
            if (pkColumn != null)
            {
                var pkValue = row.Values[pkColumn.Name];
                _primaryKeyIndex.Add(pkValue);
            }
        }


        //select all rows
        public IReadOnlyList<Row> Select()
          {
             return _rows.AsReadOnly();
          }


        
        public IReadOnlyList<Row> Select(Func<Row, bool> predicate)
        {
            return _rows.Where(predicate).ToList().AsReadOnly();
        }


     
        public int Delete(Func<Row, bool> predicate)
        {
            var toDelete = _rows.Where(predicate).ToList();
            foreach (var row in toDelete)
            {
                _rows.Remove(row);

                // Remove from PK index
                var pkColumn = Schema.PrimaryKeyColumn;
                if (pkColumn != null && row.Values.TryGetValue(pkColumn.Name, out var pkValue))
                {
                    _primaryKeyIndex.Remove(pkValue);
                }
            }
            return toDelete.Count;
        }

    
        public int Update(Func<Row, bool> predicate, Action<Row> updater)
        {
            var rowsToUpdate = _rows.Where(predicate).ToList();

            foreach (var row in rowsToUpdate)
            {
                // Store original PK value
                var pkColumn = Schema.PrimaryKeyColumn;
                object originalPkValue = null;
                if (pkColumn != null)
                {
                    originalPkValue = row.Values[pkColumn.Name];
                }

                updater(row);

                // Validate updated row (excluding PK uniqueness since it already exists)
                ValidateUpdatedRow(row, originalPkValue);
            }

            return rowsToUpdate.Count;
        }



        private void ValidateUpdatedRow(Row row, object originalPkValue)
        {
            foreach (var column in Schema.Columns)
            {
                if (!row.Values.TryGetValue(column.Name, out var value))
                {
                    throw new InvalidOperationException(
                        $"Missing value for column '{column.Name}'.");
                }

                if (value == null)
                {
                    if (column.IsPrimaryKey)
                        throw new InvalidOperationException(
                            $"Primary key '{column.Name}' cannot be null.");
                    if (!column.IsNullable)
                        throw new InvalidOperationException(
                            $"Column '{column.Name}' cannot be null.");
                    continue;
                }

                if (!IsValidType(column.Type, value))
                {
                    throw new InvalidOperationException(
                        $"Invalid type for column '{column.Name}'. Expected {column.Type}.");
                }

                // Check if PK was changed
                if (column.IsPrimaryKey && !value.Equals(originalPkValue))
                {
                    throw new InvalidOperationException(
                        $"Cannot update primary key column '{column.Name}'.");
                }
            }
        }


        //isValid Helper
        private bool IsValidType(DataType dataType, object value)
        {
            return dataType switch
            {
                DataType.Int => value is int,
                DataType.Text => value is string,
                DataType.Decimal => value is decimal,
                DataType.Bool => value is bool,
                DataType.DateTime => value is DateTime,
                _ => false
            };
        }





    }

}

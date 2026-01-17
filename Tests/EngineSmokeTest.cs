using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Simpl3DatabaseEngine.Core;

namespace Simpl3DatabaseEngine.Tests
{
   
    public class EngineSmokeTests
    {
        public static void Run()
        {
            var db = new Database();

          db.CreateTable(
                new TableSchema(
                    "users",
                    new[]
                    {
                    new Column("id", DataType.Int, isPrimaryKey: true),
                    new Column("name", DataType.Text)
                    }
                )
            );

            db.GetTable("users").Insert(
                new Row(new Dictionary<string, object>
                {
                    ["id"] = 1,
                    ["name"] = "Calvince"
                })
            );


            db.GetTable("users").Insert(

                new Row(new Dictionary<string, object>
                {

                    ["id"] = 2,
                    ["name"] = "Erica"
                })
                );

            var usersTable = db.GetTable("users");


           
            var allRows = usersTable.Select();
            Console.WriteLine("All Rows:");
            foreach (var row in allRows)
            {
                Console.WriteLine($"{row["id"]} | {row["name"]}");
            }



            //select with filter for Calvine

            var row1 = usersTable.Select(r => (int)r["id"] == 1);
            Console.WriteLine("\nFiltered row:");
            foreach (var row in row1)
            {
                Console.WriteLine($"{row["id"]} | {row["name"]}");
            }



            Console.WriteLine("Before update:");
            foreach (var row in usersTable.Select())
                Console.WriteLine($"{row["id"]} | {row["name"]}");

            // Update row with id = 1
            var updatedCount = usersTable.Update(
                r => (int)r["id"] == 1,
                r => r.Values["name"] = "Bob" // in-place modification
            );
            Console.WriteLine($"\nUpdated {updatedCount} row(s)");

            Console.WriteLine("\nAfter update:");
            foreach (var row in usersTable.Select())
                Console.WriteLine($"{row["id"]} | {row["name"]}");


            Console.WriteLine("Before delete:");
            foreach (var row in usersTable.Select())
                Console.WriteLine($"{row["id"]} | {row["name"]}");

            // Delete id = 1
            var deleted = usersTable.Delete(r => (int)r["id"] == 1);
            Console.WriteLine($"\nDeleted {deleted} row(s)");

            Console.WriteLine("\nAfter delete:");
            foreach (var row in usersTable.Select())
                Console.WriteLine($"{row["id"]} | {row["name"]}");







            //Console.WriteLine("Smoke test passed.");
        }
    }

}

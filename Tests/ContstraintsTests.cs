using Simpl3DatabaseEngine.Core;

namespace Simpl3.DatabaseEngine.Tests
{
    public static class ConstraintSmokeTests
    {
        public static void Run()
        {
            Console.WriteLine("Running constraint smoke tests...");

            DuplicatePrimaryKey_ShouldFail();
            NullPrimaryKey_ShouldFail();
            InvalidType_ShouldFail();
            PrimaryKeyUpdate_ShouldFail();

            Console.WriteLine("Constraint smoke tests completed.\n");
        }

        private static void DuplicatePrimaryKey_ShouldFail()
        {
            try
            {
                var db = CreateUsersDb();
                var table = db.GetTable("users");

                table.Insert(Row(1, "Alice"));
                table.Insert(Row(1, "Bob")); // ❌

                Fail("Duplicate PK was allowed");
            }
            catch (InvalidOperationException)
            {
                Pass("Duplicate primary key rejected");
            }
        }

        private static void NullPrimaryKey_ShouldFail()
        {
            try
            {
                var db = CreateUsersDb();
                var table = db.GetTable("users");

                table.Insert(new Row(new()
                {
                    ["id"] = null!,
                    ["name"] = "Alice"
                }));

                Fail("Null PK was allowed");
            }
            catch (InvalidOperationException)
            {
                Pass("Null primary key rejected");
            }
        }

        private static void InvalidType_ShouldFail()
        {
            try
            {
                var db = CreateUsersDb();
                var table = db.GetTable("users");

                table.Insert(new Row(new()
                {
                    ["id"] = 1,
                    ["name"] = 100 // ❌
                }));

                Fail("Invalid type was allowed");
            }
            catch (InvalidOperationException)
            {
                Pass("Invalid column type rejected");
            }
        }

        private static void PrimaryKeyUpdate_ShouldFail()
        {
            try
            {
                var db = CreateUsersDb();
                var table = db.GetTable("users");

                table.Insert(Row(1, "Alice"));

                table.Update(
                    r => (int)r["id"] == 1,
                    r => r.Values["id"] = 99 // ❌
                );

                Fail("Primary key update was allowed");
            }
            catch (InvalidOperationException)
            {
                Pass("Primary key update rejected");
            }
        }

        // ----------------- helpers -----------------

        private static Database CreateUsersDb()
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
            return db;
        }

        private static Row Row(int id, string name) =>
            new(new()
            {
                ["id"] = id,
                ["name"] = name
            });

        private static void Pass(string message) =>
            Console.WriteLine($"[PASS] {message}");

        private static void Fail(string message)
        {
            Console.WriteLine($"[FAIL] {message}");
            throw new Exception(message);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

public static class StoredProcedureHelper
{
    public static void AddStoredProcedure(MigrationBuilder migrationBuilder, string procedureName, string procedureBody)
    {
        migrationBuilder.Sql($"DROP PROCEDURE IF EXISTS [dbo].[{procedureName}]");
        migrationBuilder.Sql($@"CREATE PROCEDURE [dbo].[{procedureName}]
        {procedureBody}");
    }
    public static void DropStoredProcedure(MigrationBuilder migrationBuilder, string procedureName)
    {
        migrationBuilder.Sql($"DROP PROCEDURE IF EXISTS [dbo].[{procedureName}]");
    }

    public static void AddTrigger(MigrationBuilder migrationBuilder, string tringgerName, string triggerBody)
    {
        migrationBuilder.Sql($"DROP TRIGGER IF EXISTS [dbo].[{tringgerName}]");
        migrationBuilder.Sql($@"CREATE TRIGGER [dbo].[{tringgerName}]
        {triggerBody}");
    }

    public static void AddFunction(MigrationBuilder migrationBuilder, string functionName, string functionBody)
    {
        migrationBuilder.Sql($"DROP FUNCTION IF EXISTS [dbo].[{functionName}]");
        migrationBuilder.Sql($@"CREATE FUNCTION [dbo].[{functionName}]
        {functionBody}");
    }
}

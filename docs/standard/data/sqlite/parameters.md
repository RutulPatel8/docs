---
title: Parameters
ms.date: 12/25/2026
description: Learn how to use SQL parameters.
---
# Parameters

Parameters are used to protect against SQL injection attacks. Instead of concatenating user input with SQL statements, use parameters to ensure input is only ever treated as a literal value and never executed. In SQLite, parameters are typically allowed anywhere a literal is allowed in SQL statements.

Parameters can be prefixed with either `:`, `@`, or `$`.

[!code-csharp[](../../../../samples/snippets/standard/data/sqlite/HelloWorldSample/Program.cs?name=snippet_Parameter)]

See [Data types](types.md) for details about how .NET values are mapped to SQLite values.

## Pass a SQL NULL

To bind SQL `NULL`, set the parameter value to <xref:System.DBNull.Value>. If you pass C# `null` to `AddWithValue`, Microsoft.Data.Sqlite treats the parameter as unset and throws <xref:System.InvalidOperationException> when you execute the command.

For example, for a nullable string named `name`, use `command.Parameters.AddWithValue("$name", (object?)name ?? DBNull.Value)` to send the string when it has a value and SQL `NULL` otherwise.

## Truncation

Use the <xref:Microsoft.Data.Sqlite.SqliteParameter.Size> property to truncate TEXT and BLOB values.

```csharp
// Truncate name to 30 characters
command.Parameters.AddWithValue("$name", name).Size = 30;
```

## Alternative types

Sometimes, you may want to use an alternative SQLite type. Do this by setting the <xref:Microsoft.Data.Sqlite.SqliteParameter.SqliteType> property.

The following alternative type mappings can be used. For the default mappings, see [Data types](types.md).

| Value          | SqliteType | Remarks          |
| -------------- | ---------- | ---------------- |
| Char           | Integer    | UTF-16           |
| DateOnly       | Real       | Julian day value |
| DateTime       | Real       | Julian day value |
| DateTimeOffset | Real       | Julian day value |
| Guid           | Blob       |                  |
| TimeOnly       | Real       | In days          |
| TimeSpan       | Real       | In days          |

[!code-csharp[](../../../../samples/snippets/standard/data/sqlite/DateAndTimeSample/Program.cs?name=snippet_SqliteType)]

## Output parameters

SQLite doesn't support output parameters. Return values in the query results instead.

## See also

* [Data types](types.md)

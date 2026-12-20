/*----------------------------------------------------------------------------
    %%File: CatFunSql
----------------------------------------------------------------------------*/
using TCore.Logging;
using TCore.SqlCore;

namespace Catfun.Database.Shared;

/*----------------------------------------------------------------------------
    %%Class: CatFunSql
    %%Qualified: Catfun.Database.Shared.CatFunSql
----------------------------------------------------------------------------*/
public static class CatFunSql
{
    // this will return ALL claims that match this userid, even if the user is no longer associated with the catalog
    // to differentiate, you need to add a Where that verifies either the usercatalogmap.catalogid is not null OR
    // the claims.catalogid is the root catalog
    public static SqlCommandTextInit s_SelectBase_AuthWithClaims =
        new SqlCommandTextInit(
            "SELECT $$tcat_auth$$.userid, $$tcat_auth$$.email, $$tcat_auth$$.password, "
            + "$$tcat_claims$$.claim, $$tcat_claims$$.value, $$tcat_userprofile$$.firstname, $$tcat_userprofile$$.lastname,"
            + "$$tcat_claims$$.catalogid, $$tcat_catalogs$$.name, $$tcat_catalogs$$.description, $$tcat_usercatalogmap$$.catalogid "
            + "FROM $$#tcat_auth$$ "
            + "LEFT OUTER JOIN $$#tcat_userprofile$$ "
            + "ON $$tcat_auth$$.userid = $$tcat_userprofile$$.id "
            + "LEFT OUTER JOIN $$#tcat_claims$$ "
            + "ON $$tcat_auth$$.userid = $$tcat_claims$$.userid "
            + "LEFT OUTER JOIN $$#tcat_usercatalogmap$$ "
            + "ON ($$tcat_auth$$.userid = $$tcat_usercatalogmap$$.userid AND $$tcat_claims$$.catalogid = $$tcat_usercatalogmap$$.catalogid)"
            + "LEFT OUTER JOIN $$#tcat_catalogs$$ "
            + "ON $$tcat_claims$$.catalogid= $$tcat_catalogs$$.id ",
            new TableAliases(
                new Dictionary<string, string>
                {
                    { "tcat_auth", "AUTH" },
                    { "tcat_claims", "CLAIMS" },
                    { "tcat_userprofile", "PROFILE" },
                    { "tcat_catalogs", "CATALOGS" },
                    { "tcat_usercatalogmap", "USERCATALOGMAP" }
                }));

    /*----------------------------------------------------------------------------
        %%Function: BuildAndExecuteUpdateValuesForId
        %%Qualified: Catfun.Database.Shared.CatFunSql.BuildAndExecuteUpdateValuesForId
    ----------------------------------------------------------------------------*/
    public static void BuildAndExecuteUpdateValuesForId(
        ISql sql,
        CorrelationID crid,
        string baseUpdate,
        string[] idFields,
        Guid[] idValues,
        Dictionary<string, object?> newValues)
    {
        if (newValues.Count == 0)
            return;

        System.Text.StringBuilder updateQuery = new System.Text.StringBuilder($"{baseUpdate} ");
        bool isFirst = true;
        foreach (string field in newValues.Keys)
        {
            if (!isFirst)
                updateQuery.Append(",");

            isFirst = false;
            updateQuery.Append($"{field} = @{field} ");
        }

        List<string> idMatches = new List<string>();
        foreach (string idField in idFields)
        {
            idMatches.Add($"{idField}=@{idField}");
        }

        updateQuery.Append($" WHERE {string.Join(" AND ", idMatches)}");

        sql.ExecuteNonQuery(
            updateQuery.ToString(),
            cmd =>
            {
                for (int i = 0; i < idFields.Length; i++)
                {
                    cmd.AddParameterWithValue($"@{idFields[i]}", idValues[i]);
                }

                foreach (string field in newValues.Keys)
                {
                    cmd.AddParameterWithValue($"@{field}", newValues[field]);
                }
            });
    }

    /*----------------------------------------------------------------------------
        %%Function: BuildAndExecuteUpdateValuesForId
        %%Qualified: Catfun.Database.Shared.CatFunSql.BuildAndExecuteUpdateValuesForId
    ----------------------------------------------------------------------------*/
    public static void BuildAndExecuteUpdateValuesForId(
        ISql sql,
        CorrelationID crid,
        string baseUpdate,
        string idField,
        Guid idValue,
        Dictionary<string, object?> newValues)
    {
        BuildAndExecuteUpdateValuesForId(sql, crid, baseUpdate, [idField], [idValue], newValues);
    }

    /*----------------------------------------------------------------------------
        %%Class: PartedLineAndParams
        %%Qualified: Catfun.Database.Shared.CatFunSql.PartedLineAndParams
    ----------------------------------------------------------------------------*/
    public struct PartedLineAndParams
    {
        public string Line;
        public Tuple<string, object>[] Params;
    }

    /*----------------------------------------------------------------------------
        %%Function: ExecutePartedCommands
        %%Qualified: Catfun.Database.Shared.CatFunSql.ExecutePartedCommands

        Execute a large command in bounded parts by batching generated SQL lines and parameters.
    ----------------------------------------------------------------------------*/
    public static int ExecutePartedCommands<T>(
        ISql sql,
        string commandBase,
        IEnumerable<T> items,
        Func<T, int, PartedLineAndParams> buildLineAndParams,
        int partLimit,
        string joinString,
        TableAliases? aliases)
    {
        System.Text.StringBuilder commandBuilder = new System.Text.StringBuilder();
        int current = 0;
        int totalCount = 0;

        commandBuilder.Clear();
        commandBuilder.Append(commandBase);

        List<Tuple<string, object>> parameters = new List<Tuple<string, object>>();

        foreach (T item in items)
        {
            if (current == partLimit)
            {
                string command = commandBuilder.ToString();

                if (!string.IsNullOrWhiteSpace(command))
                {
                    sql.ExecuteNonQuery(
                        new SqlCommandTextInit(commandBuilder.ToString(), aliases),
                        cmd =>
                        {
                            foreach (Tuple<string, object> param in parameters)
                            {
                                cmd.AddParameterWithValue(param.Item1, param.Item2);
                            }
                        });
                    current = 0;
                }

                commandBuilder.Clear();
                commandBuilder.Append(commandBase);
                parameters.Clear();
            }

            if (current > 0)
                commandBuilder.Append(joinString);

            PartedLineAndParams lineAndParams = buildLineAndParams(item, current);
            commandBuilder.Append(lineAndParams.Line);
            parameters.AddRange(lineAndParams.Params);

            current++;
            totalCount++;
        }

        if (current > 0)
        {
            string command = commandBuilder.ToString();

            if (!string.IsNullOrWhiteSpace(command))
            {
                sql.ExecuteNonQuery(
                    new SqlCommandTextInit(commandBuilder.ToString(), aliases),
                    cmd =>
                    {
                        foreach (Tuple<string, object> param in parameters)
                        {
                            cmd.AddParameterWithValue(param.Item1, param.Item2);
                        }
                    });
            }
        }

        return totalCount;
    }

    /*----------------------------------------------------------------------------
        %%Function: DoGenericPartedCommands
        %%Qualified: Catfun.Database.Shared.CatFunSql.DoGenericPartedCommands

        Execute parted commands in a transaction and rollback the full batch on any failure.
    ----------------------------------------------------------------------------*/
    public static int DoGenericPartedCommands<T>(
        ISql sql,
        string commandBase,
        IEnumerable<T> items,
        Func<T, int, PartedLineAndParams> buildLineAndParams,
        int partLimit,
        string joinString,
        TableAliases? aliases)
    {
        sql.BeginTransaction();

        try
        {
            int count = ExecutePartedCommands(
                sql,
                commandBase,
                items,
                buildLineAndParams,
                partLimit,
                joinString,
                aliases);

            sql.Commit();
            return count;
        }
        catch (Exception)
        {
            sql.Rollback();
            throw;
        }
    }
}

using FluentMigrator;
using FluentMigrator.Expressions;
using FluentMigrator.Infrastructure;

#pragma warning disable SA1649

namespace ATM.System.Infrastructure.Persistence.Migrations;

[Migration(1772994285, "Initial DB Migration")]
public class Initial : IMigration
{
    public void GetUpExpressions(IMigrationContext context)
    {
        context.Expressions.Add(new ExecuteSqlStatementExpression
        {
            SqlStatement = """
            create table accounts
            (
                account_id bigint not null primary key generated always as identity,
                account_number varchar(6) not null,
                account_pin_code varchar(6) not null,
                account_balance decimal not null
            );
            
            create table sessions
            (
                session_id uuid not null primary key,
                info jsonb not null
            );
            
            create type operation_type as enum
                (
                    'deposit',
                    'withdraw'
                    );
            
            create table operations
            (
                operation_id bigint not null primary key generated always as identity,
                account_id bigint not null references accounts(account_id),
                type operation_type not null,
                amount decimal not null,
                created_at timestamp not null
            );
            """,
        });
    }

    public void GetDownExpressions(IMigrationContext context)
    {
        context.Expressions.Add(new ExecuteSqlStatementExpression
        {
            SqlStatement = """
            drop table operations;
            drop table sessions;
            drop table accounts;
            """,
        });
    }

    public string ConnectionString => throw new NotSupportedException();
}
using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Library.Migrations;

[Migration(202510091937)]

internal class Initial : Migration
{
    public override void Up()
    {
        Create.
            Table("Books")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("Title").AsString()
            .WithColumn("Author").AsString()
            .WithColumn("Format").AsString();

        Create.
            Table("Category")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("Title").AsString()
            .WithColumn("AgeLimit").AsInt32().WithDefaultValue(0);

        Create.
            Table("BooksCategory")
            .WithColumn("BookId").AsGuid()
            .WithColumn("CategoryId").AsString();

        Create.
            ForeignKey()
            .FromTable("Category").ForeignColumn("BookId")
            .ToTable("Books").PrimaryColumn("CategoryId");

        Create.
            ForeignKey()
            .FromTable("Books").ForeignColumn("CategoryId")
            .ToTable("Category").PrimaryColumn("BookId");

        Create.
            PrimaryKey()
            .OnTable("BooksCategory")
            .Columns(["BookId", "CategoryId"]);

        Create.
            Table("Clients")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("Surname").AsString()
            .WithColumn("Name").AsString()
            .WithColumn("Lastname").AsString()
            .WithColumn("Phone").AsInt32().WithDefaultValue(0)
            .WithColumn("Mail").AsString()
            .WithColumn("DateOfBirth").AsDateTime();

        Create.
            Table("BookLoanManagement")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("Client").AsGuid()
            .WithColumn("Book").AsGuid()
            .WithColumn("DateOfIssue").AsDateTime()
            .WithColumn("ReturnDate").AsDateTime()
            .WithColumn("State").AsString();
    }

public override void Down()
    {
        Delete.Table("Books").IfExists();
        Delete.Table("Category").IfExists();
        Delete.Table("Clients").IfExists();
        Delete.Table("BookLoanManagement").IfExists();
    }
}
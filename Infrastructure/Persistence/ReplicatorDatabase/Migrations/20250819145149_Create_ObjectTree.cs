using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReplicatorDatabase.Migrations
{
    /// <inheritdoc />
    public partial class Create_ObjectTree : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "VersionInfo",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "sitetype",
                schema: "Replicator",
                table: "VersionInfo",
                type: "numeric(7)",
                precision: 7,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(7,0)",
                oldPrecision: 7);

            migrationBuilder.AlterColumn<decimal>(
                name: "pkmultiplier",
                schema: "Replicator",
                table: "VersionInfo",
                type: "numeric(7)",
                precision: 7,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(7,0)",
                oldPrecision: 7);

            migrationBuilder.AlterColumn<decimal>(
                name: "licensetype",
                schema: "Replicator",
                table: "VersionInfo",
                type: "numeric(1)",
                precision: 1,
                nullable: false,
                defaultValueSql: "'-1'::integer",
                oldClrType: typeof(decimal),
                oldType: "numeric(1,0)",
                oldPrecision: 1,
                oldDefaultValueSql: "'-1'::integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "Site",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "SettingType",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "applicable",
                schema: "Replicator",
                table: "SettingType",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "SettingSection",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "sectiontype",
                schema: "Replicator",
                table: "SettingSection",
                type: "numeric(1)",
                precision: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(1,0)",
                oldPrecision: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "SettingPreference",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "sectiontype",
                schema: "Replicator",
                table: "SettingPreference",
                type: "numeric(1)",
                precision: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(1,0)",
                oldPrecision: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "Setting",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ReplUser",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ProcessRunLog",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "logtype",
                schema: "Replicator",
                table: "ProcessRunLog",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "loggedoffset",
                schema: "Replicator",
                table: "ProcessRunLog",
                type: "numeric(5)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,0)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ProcessRunCounter",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "countertype",
                schema: "Replicator",
                table: "ProcessRunCounter",
                type: "numeric(6)",
                precision: 6,
                nullable: false,
                defaultValueSql: "'-1'::integer",
                oldClrType: typeof(decimal),
                oldType: "numeric(6,0)",
                oldPrecision: 6,
                oldDefaultValueSql: "'-1'::integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "counter",
                schema: "Replicator",
                table: "ProcessRunCounter",
                type: "numeric(38)",
                precision: 38,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(38,0)",
                oldPrecision: 38);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ProcessRun",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "startedoffset",
                schema: "Replicator",
                table: "ProcessRun",
                type: "numeric(5)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,0)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "processtype",
                schema: "Replicator",
                table: "ProcessRun",
                type: "numeric(4)",
                precision: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(4,0)",
                oldPrecision: 4);

            migrationBuilder.AlterColumn<decimal>(
                name: "processtiming",
                schema: "Replicator",
                table: "ProcessRun",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "overallresult",
                schema: "Replicator",
                table: "ProcessRun",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "finishedoffset",
                schema: "Replicator",
                table: "ProcessRun",
                type: "numeric(5)",
                precision: 5,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,0)",
                oldPrecision: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "PkSequence",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "lastsequence",
                schema: "Replicator",
                table: "PkSequence",
                type: "numeric(15)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ObjectTypeItem",
                type: "numeric(2)",
                precision: 2,
                nullable: true,
                defaultValueSql: "0",
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2,
                oldNullable: true,
                oldDefaultValueSql: "0");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ObjectType",
                type: "numeric(2)",
                precision: 2,
                nullable: true,
                defaultValueSql: "0",
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2,
                oldNullable: true,
                oldDefaultValueSql: "0");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "LastImportRunDate",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "rundateoffset",
                schema: "Replicator",
                table: "LastImportRunDate",
                type: "numeric(5)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,0)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "LastExportRunDate",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "rundateoffset",
                schema: "Replicator",
                table: "LastExportRunDate",
                type: "numeric(5)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,0)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "dftype",
                schema: "Replicator",
                table: "LastExportRunDate",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "InstallationInfo",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "CurrentSite",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppSendMessage",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "msgtype",
                schema: "Replicator",
                table: "AppSendMessage",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppRcvMessage",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "msgtype",
                schema: "Replicator",
                table: "AppRcvMessage",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppPackageImportDataFile",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppPackageExportDataFile",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjImportTargetLog",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "rownumber",
                schema: "Replicator",
                table: "AppObjImportTargetLog",
                type: "numeric(15)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "updated",
                schema: "Replicator",
                table: "AppObjImportTarget",
                type: "numeric(15)",
                precision: 15,
                nullable: true,
                defaultValueSql: "0",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15,
                oldNullable: true,
                oldDefaultValueSql: "0");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjImportTarget",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "orderno",
                schema: "Replicator",
                table: "AppObjImportTarget",
                type: "numeric(10)",
                precision: 10,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,0)",
                oldPrecision: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "inserted",
                schema: "Replicator",
                table: "AppObjImportTarget",
                type: "numeric(15)",
                precision: 15,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "failed",
                schema: "Replicator",
                table: "AppObjImportTarget",
                type: "numeric(15)",
                precision: 15,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectInstallation",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "direction",
                schema: "Replicator",
                table: "AppObjectInstallation",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "behaviour",
                schema: "Replicator",
                table: "AppObjectInstallation",
                type: "numeric(1)",
                precision: 1,
                nullable: false,
                defaultValueSql: "4",
                oldClrType: typeof(decimal),
                oldType: "numeric(1,0)",
                oldPrecision: 1,
                oldDefaultValueSql: "4");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "rundateoffset",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                type: "numeric(5)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,0)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "items",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                type: "numeric(15)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "filesize",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                type: "numeric(15)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "dftype",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                defaultValueSql: "'-1'::integer",
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2,
                oldDefaultValueSql: "'-1'::integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "rundateoffset",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                type: "numeric(5)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,0)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "items",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                type: "numeric(15)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "filesize",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                type: "numeric(15)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "dftype",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                defaultValueSql: "'-1'::integer",
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2,
                oldDefaultValueSql: "'-1'::integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "checksum",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                type: "numeric(15)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectDefItemAttributes",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectDefItem",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectDefAttributes",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectDef",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "parentveraodefid",
                schema: "Replicator",
                table: "AppObjectDef",
                type: "numeric(15)",
                precision: 15,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "orderno",
                schema: "Replicator",
                table: "AppObjectDef",
                type: "numeric(10)",
                precision: 10,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,0)",
                oldPrecision: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "deftype",
                schema: "Replicator",
                table: "AppObjectDef",
                type: "numeric(1)",
                precision: 1,
                nullable: false,
                defaultValueSql: "1",
                oldClrType: typeof(decimal),
                oldType: "numeric(1,0)",
                oldPrecision: 1,
                oldDefaultValueSql: "1");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectAttributes",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObject",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "objstatus",
                schema: "Replicator",
                table: "AppObject",
                type: "numeric(1)",
                precision: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(1,0)",
                oldPrecision: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "datetimekind",
                schema: "Replicator",
                table: "AppObject",
                type: "numeric(1)",
                precision: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(1,0)",
                oldPrecision: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ApplicationSite",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "Application",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "impexpwarningperc",
                schema: "Replicator",
                table: "Application",
                type: "numeric(3)",
                precision: 3,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(3,0)",
                oldPrecision: 3,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "impexpthreshold",
                schema: "Replicator",
                table: "Application",
                type: "numeric(8)",
                precision: 8,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(8,0)",
                oldPrecision: 8,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "impexpcolorset",
                schema: "Replicator",
                table: "Application",
                type: "numeric(1)",
                precision: 1,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(1,0)",
                oldPrecision: 1,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "datetimekind",
                schema: "Replicator",
                table: "Application",
                type: "numeric(1)",
                precision: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(1,0)",
                oldPrecision: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "apptype",
                schema: "Replicator",
                table: "Application",
                type: "numeric(1)",
                precision: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(1,0)",
                oldPrecision: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppImportPackage",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "sequenceno",
                schema: "Replicator",
                table: "AppImportPackage",
                type: "numeric(15)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "prevpkgno",
                schema: "Replicator",
                table: "AppImportPackage",
                type: "numeric(15)",
                precision: 15,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "pkgtype",
                schema: "Replicator",
                table: "AppImportPackage",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                defaultValueSql: "'-1'::integer",
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2,
                oldDefaultValueSql: "'-1'::integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "filesize",
                schema: "Replicator",
                table: "AppImportPackage",
                type: "numeric(15)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppImportFilePackageMessage",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppImportFilePackage",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "positionno",
                schema: "Replicator",
                table: "AppImportFilePackage",
                type: "numeric(5)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,0)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppExportPackage",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "prevpkgno",
                schema: "Replicator",
                table: "AppExportPackage",
                type: "numeric(15)",
                precision: 15,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(15,0)",
                oldPrecision: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "pkgtype",
                schema: "Replicator",
                table: "AppExportPackage",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                defaultValueSql: "'-1'::integer",
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2,
                oldDefaultValueSql: "'-1'::integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppExportFilePackageMessage",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppExportFilePackage",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2,0)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "positionno",
                schema: "Replicator",
                table: "AppExportFilePackage",
                type: "numeric(5)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,0)",
                oldPrecision: 5);

            migrationBuilder.CreateTable(
                name: "ObjectTree",
                schema: "Replicator",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Label = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    AltLabel = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    RefObject = table.Column<short>(type: "smallint", nullable: true),
                    RefObjectType = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ObjectTree", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ObjectTree_ObjectTree_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "Replicator",
                        principalTable: "ObjectTree",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ObjectTree_ParentId",
                schema: "Replicator",
                table: "ObjectTree",
                column: "ParentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ObjectTree",
                schema: "Replicator");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "VersionInfo",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "sitetype",
                schema: "Replicator",
                table: "VersionInfo",
                type: "numeric(7,0)",
                precision: 7,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(7)",
                oldPrecision: 7);

            migrationBuilder.AlterColumn<decimal>(
                name: "pkmultiplier",
                schema: "Replicator",
                table: "VersionInfo",
                type: "numeric(7,0)",
                precision: 7,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(7)",
                oldPrecision: 7);

            migrationBuilder.AlterColumn<decimal>(
                name: "licensetype",
                schema: "Replicator",
                table: "VersionInfo",
                type: "numeric(1,0)",
                precision: 1,
                nullable: false,
                defaultValueSql: "'-1'::integer",
                oldClrType: typeof(decimal),
                oldType: "numeric(1)",
                oldPrecision: 1,
                oldDefaultValueSql: "'-1'::integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "Site",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "SettingType",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "applicable",
                schema: "Replicator",
                table: "SettingType",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "SettingSection",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "sectiontype",
                schema: "Replicator",
                table: "SettingSection",
                type: "numeric(1,0)",
                precision: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(1)",
                oldPrecision: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "SettingPreference",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "sectiontype",
                schema: "Replicator",
                table: "SettingPreference",
                type: "numeric(1,0)",
                precision: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(1)",
                oldPrecision: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "Setting",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ReplUser",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ProcessRunLog",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "logtype",
                schema: "Replicator",
                table: "ProcessRunLog",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "loggedoffset",
                schema: "Replicator",
                table: "ProcessRunLog",
                type: "numeric(5,0)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ProcessRunCounter",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "countertype",
                schema: "Replicator",
                table: "ProcessRunCounter",
                type: "numeric(6,0)",
                precision: 6,
                nullable: false,
                defaultValueSql: "'-1'::integer",
                oldClrType: typeof(decimal),
                oldType: "numeric(6)",
                oldPrecision: 6,
                oldDefaultValueSql: "'-1'::integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "counter",
                schema: "Replicator",
                table: "ProcessRunCounter",
                type: "numeric(38,0)",
                precision: 38,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(38)",
                oldPrecision: 38);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ProcessRun",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "startedoffset",
                schema: "Replicator",
                table: "ProcessRun",
                type: "numeric(5,0)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "processtype",
                schema: "Replicator",
                table: "ProcessRun",
                type: "numeric(4,0)",
                precision: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(4)",
                oldPrecision: 4);

            migrationBuilder.AlterColumn<decimal>(
                name: "processtiming",
                schema: "Replicator",
                table: "ProcessRun",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "overallresult",
                schema: "Replicator",
                table: "ProcessRun",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "finishedoffset",
                schema: "Replicator",
                table: "ProcessRun",
                type: "numeric(5,0)",
                precision: 5,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(5)",
                oldPrecision: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "PkSequence",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "lastsequence",
                schema: "Replicator",
                table: "PkSequence",
                type: "numeric(15,0)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ObjectTypeItem",
                type: "numeric(2,0)",
                precision: 2,
                nullable: true,
                defaultValueSql: "0",
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2,
                oldNullable: true,
                oldDefaultValueSql: "0");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ObjectType",
                type: "numeric(2,0)",
                precision: 2,
                nullable: true,
                defaultValueSql: "0",
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2,
                oldNullable: true,
                oldDefaultValueSql: "0");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "LastImportRunDate",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "rundateoffset",
                schema: "Replicator",
                table: "LastImportRunDate",
                type: "numeric(5,0)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "LastExportRunDate",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "rundateoffset",
                schema: "Replicator",
                table: "LastExportRunDate",
                type: "numeric(5,0)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "dftype",
                schema: "Replicator",
                table: "LastExportRunDate",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "InstallationInfo",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "CurrentSite",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppSendMessage",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "msgtype",
                schema: "Replicator",
                table: "AppSendMessage",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppRcvMessage",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "msgtype",
                schema: "Replicator",
                table: "AppRcvMessage",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppPackageImportDataFile",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppPackageExportDataFile",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjImportTargetLog",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "rownumber",
                schema: "Replicator",
                table: "AppObjImportTargetLog",
                type: "numeric(15,0)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "updated",
                schema: "Replicator",
                table: "AppObjImportTarget",
                type: "numeric(15,0)",
                precision: 15,
                nullable: true,
                defaultValueSql: "0",
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15,
                oldNullable: true,
                oldDefaultValueSql: "0");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjImportTarget",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "orderno",
                schema: "Replicator",
                table: "AppObjImportTarget",
                type: "numeric(10,0)",
                precision: 10,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10)",
                oldPrecision: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "inserted",
                schema: "Replicator",
                table: "AppObjImportTarget",
                type: "numeric(15,0)",
                precision: 15,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "failed",
                schema: "Replicator",
                table: "AppObjImportTarget",
                type: "numeric(15,0)",
                precision: 15,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectInstallation",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "direction",
                schema: "Replicator",
                table: "AppObjectInstallation",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "behaviour",
                schema: "Replicator",
                table: "AppObjectInstallation",
                type: "numeric(1,0)",
                precision: 1,
                nullable: false,
                defaultValueSql: "4",
                oldClrType: typeof(decimal),
                oldType: "numeric(1)",
                oldPrecision: 1,
                oldDefaultValueSql: "4");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "rundateoffset",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                type: "numeric(5,0)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "items",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                type: "numeric(15,0)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "filesize",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                type: "numeric(15,0)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "dftype",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                defaultValueSql: "'-1'::integer",
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2,
                oldDefaultValueSql: "'-1'::integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "rundateoffset",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                type: "numeric(5,0)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "items",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                type: "numeric(15,0)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "filesize",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                type: "numeric(15,0)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "dftype",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                defaultValueSql: "'-1'::integer",
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2,
                oldDefaultValueSql: "'-1'::integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "checksum",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                type: "numeric(15,0)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectDefItemAttributes",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectDefItem",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectDefAttributes",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectDef",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "parentveraodefid",
                schema: "Replicator",
                table: "AppObjectDef",
                type: "numeric(15,0)",
                precision: 15,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "orderno",
                schema: "Replicator",
                table: "AppObjectDef",
                type: "numeric(10,0)",
                precision: 10,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10)",
                oldPrecision: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "deftype",
                schema: "Replicator",
                table: "AppObjectDef",
                type: "numeric(1,0)",
                precision: 1,
                nullable: false,
                defaultValueSql: "1",
                oldClrType: typeof(decimal),
                oldType: "numeric(1)",
                oldPrecision: 1,
                oldDefaultValueSql: "1");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObjectAttributes",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppObject",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "objstatus",
                schema: "Replicator",
                table: "AppObject",
                type: "numeric(1,0)",
                precision: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(1)",
                oldPrecision: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "datetimekind",
                schema: "Replicator",
                table: "AppObject",
                type: "numeric(1,0)",
                precision: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(1)",
                oldPrecision: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "ApplicationSite",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "Application",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "impexpwarningperc",
                schema: "Replicator",
                table: "Application",
                type: "numeric(3,0)",
                precision: 3,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(3)",
                oldPrecision: 3,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "impexpthreshold",
                schema: "Replicator",
                table: "Application",
                type: "numeric(8,0)",
                precision: 8,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(8)",
                oldPrecision: 8,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "impexpcolorset",
                schema: "Replicator",
                table: "Application",
                type: "numeric(1,0)",
                precision: 1,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(1)",
                oldPrecision: 1,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "datetimekind",
                schema: "Replicator",
                table: "Application",
                type: "numeric(1,0)",
                precision: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(1)",
                oldPrecision: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "apptype",
                schema: "Replicator",
                table: "Application",
                type: "numeric(1,0)",
                precision: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(1)",
                oldPrecision: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppImportPackage",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "sequenceno",
                schema: "Replicator",
                table: "AppImportPackage",
                type: "numeric(15,0)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "prevpkgno",
                schema: "Replicator",
                table: "AppImportPackage",
                type: "numeric(15,0)",
                precision: 15,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "pkgtype",
                schema: "Replicator",
                table: "AppImportPackage",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                defaultValueSql: "'-1'::integer",
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2,
                oldDefaultValueSql: "'-1'::integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "filesize",
                schema: "Replicator",
                table: "AppImportPackage",
                type: "numeric(15,0)",
                precision: 15,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppImportFilePackageMessage",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppImportFilePackage",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "positionno",
                schema: "Replicator",
                table: "AppImportFilePackage",
                type: "numeric(5,0)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5)",
                oldPrecision: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppExportPackage",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "prevpkgno",
                schema: "Replicator",
                table: "AppExportPackage",
                type: "numeric(15,0)",
                precision: 15,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(15)",
                oldPrecision: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "pkgtype",
                schema: "Replicator",
                table: "AppExportPackage",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                defaultValueSql: "'-1'::integer",
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2,
                oldDefaultValueSql: "'-1'::integer");

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppExportFilePackageMessage",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "status",
                schema: "Replicator",
                table: "AppExportFilePackage",
                type: "numeric(2,0)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "positionno",
                schema: "Replicator",
                table: "AppExportFilePackage",
                type: "numeric(5,0)",
                precision: 5,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5)",
                oldPrecision: 5);
        }
    }
}

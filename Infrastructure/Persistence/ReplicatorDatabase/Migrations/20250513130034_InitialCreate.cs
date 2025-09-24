using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReplicatorDatabase.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create the functions
            migrationBuilder.Sql(@"
                -- Based off IETF draft, https://datatracker.ietf.org/doc/draft-peabody-dispatch-new-uuid-format/

                CREATE OR REPLACE FUNCTION pg_uuid_v7()
                RETURNS uuid
                AS $$
                BEGIN
                  -- use random v4 uuid as starting point (which has the same variant we need)
                  -- then overlay timestamp
                  -- then set version 7 by flipping the 2 and 1 bit in the version 4 string
                  RETURN encode(
                    set_bit(
                      set_bit(
                        overlay(uuid_send(gen_random_uuid())
                                PLACING substring(int8send(floor(extract(epoch from clock_timestamp()) * 1000)::bigint) from 3)
                                FROM 1 FOR 6
                        ),
                        52, 1
                      ),
                      53, 1
                    ),
                    'hex')::uuid;
                END
                $$
                LANGUAGE plpgsql
                VOLATILE;

                -- Generate a custom UUID v8 with microsecond precision
                CREATE OR REPLACE FUNCTION pg_uuid_v8()
                RETURNS uuid
                AS $$
                DECLARE
                  timestamp    timestamptz;
                  microseconds int;
                BEGIN
                  timestamp    := clock_timestamp();
                  microseconds := (cast(extract(microseconds from timestamp)::int - (floor(extract(milliseconds from timestamp))::int * 1000) as double precision) * 4.096)::int;

                  -- use random v4 uuid as starting point (which has the same variant we need)
                  -- then overlay timestamp
                  -- then set version 8 and add microseconds
                  RETURN encode(
                    set_byte(
                      set_byte(
                        overlay(uuid_send(gen_random_uuid())
                                PLACING substring(int8send(floor(extract(epoch from timestamp) * 1000)::bigint) from 3)
                                FROM 1 FOR 6
                        ),
                        6, (b'1000' || (microseconds >> 8)::bit(4))::bit(8)::int
                      ),
                      7, microseconds::bit(8)::int
                    ),
                    'hex')::uuid;
                END
                $$
                LANGUAGE plpgsql
                VOLATILE;
            ");
            
            migrationBuilder.EnsureSchema(
                name: "Replicator");

            migrationBuilder.CreateTable(
                name: "Site",
                schema: "Replicator",
                columns: table => new
                {
                    siteid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    sitename = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    defmailaddress = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    initialized = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true),
                    quarantinedate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Site", x => x.siteid);
                    table.ForeignKey(
                        name: "FK_Site_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "Application",
                schema: "Replicator",
                columns: table => new
                {
                    applicationid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    appdriverguid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    company = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    apptype = table.Column<decimal>(type: "numeric(1)", precision: 1, nullable: false),
                    datetimekind = table.Column<decimal>(type: "numeric(1)", precision: 1, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    impexpthreshold = table.Column<decimal>(type: "numeric(8)", precision: 8, nullable: true),
                    impexpwarningperc = table.Column<decimal>(type: "numeric(3)", precision: 3, nullable: true),
                    impexpcolorset = table.Column<decimal>(type: "numeric(1)", precision: 1, nullable: true),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", precision: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application", x => x.applicationid);
                    table.ForeignKey(
                        name: "FK_Application_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "CurrentSite",
                schema: "Replicator",
                columns: table => new
                {
                    siteid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    installed = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurrentSite", x => x.siteid);
                    table.ForeignKey(
                        name: "FK_CurrentSite_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_SiteToSite",
                        column: x => x.siteid,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "InstallationInfo",
                schema: "Replicator",
                columns: table => new
                {
                    appguid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    appname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    dbversion = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    minappversionreq = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    upgradedfromversion = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    installed = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true),
                    usid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    assignedusid = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    resetdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstallationInfo", x => x.appguid);
                    table.ForeignKey(
                        name: "FK_InstallationInfo_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "ObjectType",
                schema: "Replicator",
                columns: table => new
                {
                    objecttypeid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    typecode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    typename = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: true, defaultValueSql: "0"),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ObjectType", x => x.objecttypeid);
                    table.ForeignKey(
                        name: "FK_ObjectType_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "PkSequence",
                schema: "Replicator",
                columns: table => new
                {
                    objectname = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    lastsequence = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PkSequence", x => x.objectname);
                    table.ForeignKey(
                        name: "FK_PkSequence_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "ReplUser",
                schema: "Replicator",
                columns: table => new
                {
                    userid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    logonid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    password = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true),
                    isrunner = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    changepasswordonlogon = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReplUser", x => x.userid);
                    table.ForeignKey(
                        name: "FK_ReplUser_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "SettingType",
                schema: "Replicator",
                columns: table => new
                {
                    settingtypeid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    typecode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    typename = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    applicable = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingType", x => x.settingtypeid);
                    table.ForeignKey(
                        name: "FK_SettingType_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "VersionInfo",
                schema: "Replicator",
                columns: table => new
                {
                    siteid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    dbversion = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    upgradedfromversion = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true),
                    sitetype = table.Column<decimal>(type: "numeric(7)", precision: 7, nullable: false),
                    licensetype = table.Column<decimal>(type: "numeric(1)", precision: 1, nullable: false, defaultValueSql: "'-1'::integer"),
                    expirydate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    pkmultiplier = table.Column<decimal>(type: "numeric(7)", precision: 7, nullable: false),
                    currentusid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    nextusid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    assignedusid = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    resetdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VersionInfo", x => x.siteid);
                    table.ForeignKey(
                        name: "FK_SiteForVI",
                        column: x => x.siteid,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_VersionInfo_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "ApplicationSite",
                schema: "Replicator",
                columns: table => new
                {
                    appsiteid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    applicationid = table.Column<Guid>(type: "uuid", nullable: false),
                    siteid = table.Column<Guid>(type: "uuid", nullable: false),
                    parentappsiteid = table.Column<Guid>(type: "uuid", nullable: true),
                    appsitecode = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    installed = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    nextrundate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    remotenextrundate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationSite", x => x.appsiteid);
                    table.ForeignKey(
                        name: "FK_ApplicationForAS",
                        column: x => x.applicationid,
                        principalSchema: "Replicator",
                        principalTable: "Application",
                        principalColumn: "applicationid");
                    table.ForeignKey(
                        name: "FK_ApplicationSiteHasParent",
                        column: x => x.parentappsiteid,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_ApplicationSite_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_SiteForApplicationSite",
                        column: x => x.siteid,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "AppObject",
                schema: "Replicator",
                columns: table => new
                {
                    objectid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    applicationid = table.Column<Guid>(type: "uuid", nullable: false),
                    objecttypeid = table.Column<Guid>(type: "uuid", nullable: false),
                    versionof = table.Column<Guid>(type: "uuid", nullable: true),
                    version = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    objstatus = table.Column<decimal>(type: "numeric(1)", precision: 1, nullable: false),
                    description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    datetimekind = table.Column<decimal>(type: "numeric(1)", precision: 1, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppObject", x => x.objectid);
                    table.ForeignKey(
                        name: "FK_AppObjectHasParent",
                        column: x => x.versionof,
                        principalSchema: "Replicator",
                        principalTable: "AppObject",
                        principalColumn: "objectid");
                    table.ForeignKey(
                        name: "FK_AppObjectIsOfType",
                        column: x => x.objecttypeid,
                        principalSchema: "Replicator",
                        principalTable: "ObjectType",
                        principalColumn: "objecttypeid");
                    table.ForeignKey(
                        name: "FK_AppObject_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_ApplicationForAppObject",
                        column: x => x.applicationid,
                        principalSchema: "Replicator",
                        principalTable: "Application",
                        principalColumn: "applicationid");
                });

            migrationBuilder.CreateTable(
                name: "ObjectTypeItem",
                schema: "Replicator",
                columns: table => new
                {
                    objtypeitemid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    objecttypeid = table.Column<Guid>(type: "uuid", nullable: false),
                    itemcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    itemname = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: true, defaultValueSql: "0"),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ObjectTypeItem", x => x.objtypeitemid);
                    table.ForeignKey(
                        name: "FK_ObjectTypeForOTI",
                        column: x => x.objecttypeid,
                        principalSchema: "Replicator",
                        principalTable: "ObjectType",
                        principalColumn: "objecttypeid");
                    table.ForeignKey(
                        name: "FK_ObjectTypeItem_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "SettingSection",
                schema: "Replicator",
                columns: table => new
                {
                    settingsectionid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    settingtypeid = table.Column<Guid>(type: "uuid", nullable: false),
                    sectiontype = table.Column<decimal>(type: "numeric(1)", precision: 1, nullable: false),
                    parentid = table.Column<decimal>(type: "numeric", nullable: true),
                    name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingSection", x => x.settingsectionid);
                    table.ForeignKey(
                        name: "FK_SettingSectionIsOfType",
                        column: x => x.settingtypeid,
                        principalSchema: "Replicator",
                        principalTable: "SettingType",
                        principalColumn: "settingtypeid");
                    table.ForeignKey(
                        name: "FK_SettingSection_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "AppExportPackage",
                schema: "Replicator",
                columns: table => new
                {
                    packageid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    sourcesite = table.Column<Guid>(type: "uuid", nullable: false),
                    destinationsite = table.Column<Guid>(type: "uuid", nullable: false),
                    guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    filename = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    sequenceno = table.Column<decimal>(type: "numeric", nullable: false),
                    prevguid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    postedby = table.Column<Guid>(type: "uuid", nullable: false),
                    created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    pkgtype = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false, defaultValueSql: "'-1'::integer"),
                    prevpkgno = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: true),
                    prevpkgfilename = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    filesize = table.Column<decimal>(type: "numeric", nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true),
                    processed = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    processedby = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppExportPackage", x => x.packageid);
                    table.ForeignKey(
                        name: "FK_AEP_DestinationSite",
                        column: x => x.destinationsite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_AEP_PostedBy",
                        column: x => x.postedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_AEP_ProcessedBy",
                        column: x => x.processedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_AEP_SourceSite",
                        column: x => x.sourcesite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_AppExportPackage_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "AppImportPackage",
                schema: "Replicator",
                columns: table => new
                {
                    packageid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    sourcesite = table.Column<Guid>(type: "uuid", nullable: false),
                    destinationsite = table.Column<Guid>(type: "uuid", nullable: false),
                    guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    filename = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    sequenceno = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: false),
                    prevguid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    posted = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    postedby = table.Column<Guid>(type: "uuid", nullable: false),
                    joined = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    joinedby = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    pkgtype = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false, defaultValueSql: "'-1'::integer"),
                    prevpkgno = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: true),
                    prevpkgfilename = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    filesize = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true),
                    processed = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    processedby = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppImportPackage", x => x.packageid);
                    table.ForeignKey(
                        name: "FK_AIP_DestinationSite",
                        column: x => x.destinationsite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_AIP_JoinedBy",
                        column: x => x.joinedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_AIP_PostedBy",
                        column: x => x.postedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_AIP_ProcessedBy",
                        column: x => x.processedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_AIP_SourceSite",
                        column: x => x.sourcesite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_AppImportPackage_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "AppRcvMessage",
                schema: "Replicator",
                columns: table => new
                {
                    msgid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    sourcesite = table.Column<Guid>(type: "uuid", nullable: false),
                    destinationsite = table.Column<Guid>(type: "uuid", nullable: false),
                    guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    subject = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    msgtype = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    receivedby = table.Column<Guid>(type: "uuid", nullable: false),
                    received = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    serilalizedfile = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true),
                    processed = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    processedby = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppRcvMessage", x => x.msgid);
                    table.ForeignKey(
                        name: "FK_ARM_DestinationSite",
                        column: x => x.destinationsite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_ARM_ProcessedBy",
                        column: x => x.processedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_ARM_ReceivedBy",
                        column: x => x.receivedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_ARM_SourceSite",
                        column: x => x.sourcesite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_AppRcvMessage_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "AppSendMessage",
                schema: "Replicator",
                columns: table => new
                {
                    msgid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    sourcesite = table.Column<Guid>(type: "uuid", nullable: false),
                    destinationsite = table.Column<Guid>(type: "uuid", nullable: false),
                    guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    subject = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    msgtype = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    postedby = table.Column<Guid>(type: "uuid", nullable: false),
                    posted = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    serilalizedfile = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true),
                    processed = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    processedby = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSendMessage", x => x.msgid);
                    table.ForeignKey(
                        name: "FK_ASM_DestinationSite",
                        column: x => x.destinationsite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_ASM_ProcessedBy",
                        column: x => x.processedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_ASM_ReceivedBy",
                        column: x => x.postedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_ASM_SourceSite",
                        column: x => x.sourcesite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_AppSendMessage_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "ProcessRun",
                schema: "Replicator",
                columns: table => new
                {
                    processrunid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    processtype = table.Column<decimal>(type: "numeric(4)", precision: 4, nullable: false),
                    processtiming = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    sourcesite = table.Column<Guid>(type: "uuid", nullable: false),
                    destinationsite = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    started = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    startedoffset = table.Column<decimal>(type: "numeric(5)", precision: 5, nullable: false),
                    finished = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    finishedoffset = table.Column<decimal>(type: "numeric(5)", precision: 5, nullable: true),
                    overallresult = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessRun", x => x.processrunid);
                    table.ForeignKey(
                        name: "FK_DestinationAppSiteForPR",
                        column: x => x.destinationsite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_ProcessRun_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_SourceAppSiteForPR",
                        column: x => x.sourcesite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                });

            migrationBuilder.CreateTable(
                name: "AppObjectAttributes",
                schema: "Replicator",
                columns: table => new
                {
                    appobjattrid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    objectid = table.Column<Guid>(type: "uuid", nullable: false),
                    attrcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    attrvalue = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    attrlongvalue = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppObjectAttributes", x => x.appobjattrid);
                    table.ForeignKey(
                        name: "FK_AppObjectAttributes_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_AppObjectHasAttrs",
                        column: x => x.objectid,
                        principalSchema: "Replicator",
                        principalTable: "AppObject",
                        principalColumn: "objectid");
                });

            migrationBuilder.CreateTable(
                name: "AppObjectDef",
                schema: "Replicator",
                columns: table => new
                {
                    appobjdefid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    objectid = table.Column<Guid>(type: "uuid", nullable: false),
                    parentappobjdefid = table.Column<Guid>(type: "uuid", nullable: true),
                    guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    deftype = table.Column<decimal>(type: "numeric(1)", precision: 1, nullable: false, defaultValueSql: "1"),
                    orderno = table.Column<decimal>(type: "numeric(10)", precision: 10, nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    parentveraodefid = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: true),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", precision: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppObjectDef", x => x.appobjdefid);
                    table.ForeignKey(
                        name: "FK_AppObjectDefHasParent",
                        column: x => x.parentappobjdefid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjectDef",
                        principalColumn: "appobjdefid");
                    table.ForeignKey(
                        name: "FK_AppObjectDef_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_AppObjectHasDefs",
                        column: x => x.objectid,
                        principalSchema: "Replicator",
                        principalTable: "AppObject",
                        principalColumn: "objectid");
                });

            migrationBuilder.CreateTable(
                name: "AppObjectInstallation",
                schema: "Replicator",
                columns: table => new
                {
                    appobjinstid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    sender = table.Column<Guid>(type: "uuid", nullable: false),
                    appsiteid = table.Column<Guid>(type: "uuid", nullable: false),
                    objectid = table.Column<Guid>(type: "uuid", nullable: false),
                    created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    behaviour = table.Column<decimal>(type: "numeric(1)", precision: 1, nullable: false, defaultValueSql: "4"),
                    direction = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    startupdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    installed = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    nextrundate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    remotenextrundate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppObjectInstallation", x => x.appobjinstid);
                    table.ForeignKey(
                        name: "FK_AppObjectForAOI",
                        column: x => x.objectid,
                        principalSchema: "Replicator",
                        principalTable: "AppObject",
                        principalColumn: "objectid");
                    table.ForeignKey(
                        name: "FK_AppObjectInstallation_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_ApplicationSiteForAOI",
                        column: x => x.appsiteid,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_SiteForAOI",
                        column: x => x.sender,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "Setting",
                schema: "Replicator",
                columns: table => new
                {
                    settingid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    settingsectionid = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    value = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    longvalue = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Setting", x => x.settingid);
                    table.ForeignKey(
                        name: "FK_SettingSessionForSession",
                        column: x => x.settingsectionid,
                        principalSchema: "Replicator",
                        principalTable: "SettingSection",
                        principalColumn: "settingsectionid");
                    table.ForeignKey(
                        name: "FK_Setting_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "SettingPreference",
                schema: "Replicator",
                columns: table => new
                {
                    settingpreferenceid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    settingtypeid = table.Column<Guid>(type: "uuid", nullable: false),
                    sectiontype = table.Column<decimal>(type: "numeric(1)", precision: 1, nullable: false),
                    settingsectionid = table.Column<Guid>(type: "uuid", nullable: true),
                    parentid = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingPreference", x => x.settingpreferenceid);
                    table.ForeignKey(
                        name: "FK_SettingPreferenceIsOfType",
                        column: x => x.settingtypeid,
                        principalSchema: "Replicator",
                        principalTable: "SettingType",
                        principalColumn: "settingtypeid");
                    table.ForeignKey(
                        name: "FK_SettingPreference_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_SettingSectionForSP",
                        column: x => x.settingsectionid,
                        principalSchema: "Replicator",
                        principalTable: "SettingSection",
                        principalColumn: "settingsectionid");
                });

            migrationBuilder.CreateTable(
                name: "AppExportFilePackage",
                schema: "Replicator",
                columns: table => new
                {
                    filepkgid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    packageid = table.Column<Guid>(type: "uuid", nullable: false),
                    guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    filename = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    positionno = table.Column<decimal>(type: "numeric(5)", precision: 5, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", precision: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppExportFilePackage", x => x.filepkgid);
                    table.ForeignKey(
                        name: "FK_AppExportFilePackage_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_AppExportPackageHasFiles",
                        column: x => x.packageid,
                        principalSchema: "Replicator",
                        principalTable: "AppExportPackage",
                        principalColumn: "packageid");
                });

            migrationBuilder.CreateTable(
                name: "AppImportFilePackage",
                schema: "Replicator",
                columns: table => new
                {
                    filepkgid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    packageid = table.Column<Guid>(type: "uuid", nullable: false),
                    guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    filename = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    positionno = table.Column<decimal>(type: "numeric(5)", precision: 5, nullable: false),
                    received = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    receivedby = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppImportFilePackage", x => x.filepkgid);
                    table.ForeignKey(
                        name: "FK_AIFP_ProcessedBy",
                        column: x => x.receivedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_AppImportFilePackage_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_AppImportPackageForAIFP",
                        column: x => x.packageid,
                        principalSchema: "Replicator",
                        principalTable: "AppImportPackage",
                        principalColumn: "packageid");
                });

            migrationBuilder.CreateTable(
                name: "ProcessRunCounter",
                schema: "Replicator",
                columns: table => new
                {
                    processruncounterid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    processrunid = table.Column<Guid>(type: "uuid", nullable: false),
                    countertype = table.Column<decimal>(type: "numeric(6)", precision: 6, nullable: false, defaultValueSql: "'-1'::integer"),
                    counter = table.Column<decimal>(type: "numeric(38)", precision: 38, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessRunCounter", x => x.processruncounterid);
                    table.ForeignKey(
                        name: "FK_ProcessRunCounter_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_ProcessRunForPRC",
                        column: x => x.processrunid,
                        principalSchema: "Replicator",
                        principalTable: "ProcessRun",
                        principalColumn: "processrunid");
                });

            migrationBuilder.CreateTable(
                name: "ProcessRunLog",
                schema: "Replicator",
                columns: table => new
                {
                    procrunlogid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    processrunid = table.Column<Guid>(type: "uuid", nullable: false),
                    logmessage = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    logtype = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    logged = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    loggedoffset = table.Column<decimal>(type: "numeric(5)", precision: 5, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true),
                    loggedby = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessRunLog", x => x.procrunlogid);
                    table.ForeignKey(
                        name: "FK_ProcessRunForPRL",
                        column: x => x.processrunid,
                        principalSchema: "Replicator",
                        principalTable: "ProcessRun",
                        principalColumn: "processrunid");
                    table.ForeignKey(
                        name: "FK_ProcessRunLog_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_ProcessRunLog_LoggedBy",
                        column: x => x.loggedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                });

            migrationBuilder.CreateTable(
                name: "AppObjectDefAttributes",
                schema: "Replicator",
                columns: table => new
                {
                    appobjdefattrid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    appobjdefid = table.Column<Guid>(type: "uuid", nullable: false),
                    attrcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    attrvalue = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    attrlongvalue = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppObjectDefAttr", x => x.appobjdefattrid);
                    table.ForeignKey(
                        name: "FK_AppObjectDefAttributes_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_AppObjectDefHasAttrs",
                        column: x => x.appobjdefid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjectDef",
                        principalColumn: "appobjdefid");
                });

            migrationBuilder.CreateTable(
                name: "AppObjectDefItem",
                schema: "Replicator",
                columns: table => new
                {
                    appobjdefitemid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    appobjdefid = table.Column<Guid>(type: "uuid", nullable: false),
                    objtypeitemid = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppObjectDefItem", x => x.appobjdefitemid);
                    table.ForeignKey(
                        name: "FK_AppObjectDefForAODI",
                        column: x => x.appobjdefid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjectDef",
                        principalColumn: "appobjdefid");
                    table.ForeignKey(
                        name: "FK_AppObjectDefItem_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_ObjectTypeItemForAODI",
                        column: x => x.objtypeitemid,
                        principalSchema: "Replicator",
                        principalTable: "ObjectTypeItem",
                        principalColumn: "objtypeitemid");
                });

            migrationBuilder.CreateTable(
                name: "AppObjectExportDataFile",
                schema: "Replicator",
                columns: table => new
                {
                    datafileid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    appobjdefid = table.Column<Guid>(type: "uuid", nullable: false),
                    sourcesite = table.Column<Guid>(type: "uuid", nullable: false),
                    destinationsite = table.Column<Guid>(type: "uuid", nullable: false),
                    guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    datafile = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    postedby = table.Column<Guid>(type: "uuid", nullable: false),
                    rundate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    rundateoffset = table.Column<decimal>(type: "numeric(5)", precision: 5, nullable: false),
                    created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    items = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: false),
                    checksum = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    dftype = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false, defaultValueSql: "'-1'::integer"),
                    filesize = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: false),
                    finished = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true),
                    processed = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    processedby = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppObjectExportDataFile", x => x.datafileid);
                    table.ForeignKey(
                        name: "FK_AOEDF_DestinationSite",
                        column: x => x.destinationsite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_AOEDF_PostedBy",
                        column: x => x.postedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_AOEDF_ProcessedBy",
                        column: x => x.processedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_AOEDF_SourceSite",
                        column: x => x.sourcesite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_AppObjectDefForAOEDF",
                        column: x => x.appobjdefid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjectDef",
                        principalColumn: "appobjdefid");
                    table.ForeignKey(
                        name: "FK_AppObjectExportDataFile_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "AppObjectImportDataFile",
                schema: "Replicator",
                columns: table => new
                {
                    datafileid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    appobjdefid = table.Column<Guid>(type: "uuid", nullable: false),
                    sourcesite = table.Column<Guid>(type: "uuid", nullable: false),
                    destinationsite = table.Column<Guid>(type: "uuid", nullable: false),
                    guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    datafile = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    rundate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    rundateoffset = table.Column<decimal>(type: "numeric(5)", precision: 5, nullable: false),
                    created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    postedby = table.Column<Guid>(type: "uuid", nullable: false),
                    posted = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    items = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    dftype = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false, defaultValueSql: "'-1'::integer"),
                    filesize = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: false),
                    finished = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppObjectImportDataFile", x => x.datafileid);
                    table.ForeignKey(
                        name: "FK_AOIDF_DestinationSite",
                        column: x => x.destinationsite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_AOIDF_PostedBy",
                        column: x => x.postedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_AOIDF_SourceSite",
                        column: x => x.sourcesite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_AppObjectDefForAOIDF",
                        column: x => x.appobjdefid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjectDef",
                        principalColumn: "appobjdefid");
                    table.ForeignKey(
                        name: "FK_AppObjectImportDataFile_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "LastExportRunDate",
                schema: "Replicator",
                columns: table => new
                {
                    lastexprundateid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    appobjdefid = table.Column<Guid>(type: "uuid", nullable: false),
                    sourcesite = table.Column<Guid>(type: "uuid", nullable: false),
                    destinationsite = table.Column<Guid>(type: "uuid", nullable: false),
                    dftype = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    rundate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    rundateoffset = table.Column<decimal>(type: "numeric(5)", precision: 5, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true),
                    finished = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LastExportRunDate", x => x.lastexprundateid);
                    table.ForeignKey(
                        name: "FK_AppObjectDefForLERD",
                        column: x => x.appobjdefid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjectDef",
                        principalColumn: "appobjdefid");
                    table.ForeignKey(
                        name: "FK_DestinationAppSiteForLERD",
                        column: x => x.destinationsite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_LastExportRunDate_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_SourceAppSiteForLERD",
                        column: x => x.sourcesite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                });

            migrationBuilder.CreateTable(
                name: "LastImportRunDate",
                schema: "Replicator",
                columns: table => new
                {
                    lastimportrundateid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    appobjdefid = table.Column<Guid>(type: "uuid", nullable: false),
                    sourcesite = table.Column<Guid>(type: "uuid", nullable: false),
                    destinationsite = table.Column<Guid>(type: "uuid", nullable: false),
                    rundate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    rundateoffset = table.Column<decimal>(type: "numeric(5)", precision: 5, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LastImportRunDate", x => x.lastimportrundateid);
                    table.ForeignKey(
                        name: "FK_AppObjectDefForLIRD",
                        column: x => x.appobjdefid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjectDef",
                        principalColumn: "appobjdefid");
                    table.ForeignKey(
                        name: "FK_DestinationAppSiteForLIRD",
                        column: x => x.destinationsite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                    table.ForeignKey(
                        name: "FK_LastImportRunDate_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_SourceAppSiteForLIRD",
                        column: x => x.sourcesite,
                        principalSchema: "Replicator",
                        principalTable: "ApplicationSite",
                        principalColumn: "appsiteid");
                });

            migrationBuilder.CreateTable(
                name: "AppExportFilePackageMessage",
                schema: "Replicator",
                columns: table => new
                {
                    filepackagemsgid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    filepkgid = table.Column<Guid>(type: "uuid", nullable: false),
                    postedby = table.Column<Guid>(type: "uuid", nullable: false),
                    posted = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    msgid = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true),
                    processed = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    processedby = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppExportFilePackageMessage", x => x.filepackagemsgid);
                    table.ForeignKey(
                        name: "FK_AEFPM_PostedBy",
                        column: x => x.postedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_AEFPM_ProcessedBy",
                        column: x => x.processedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_AppExportFilePackageHasMSGS",
                        column: x => x.filepkgid,
                        principalSchema: "Replicator",
                        principalTable: "AppExportFilePackage",
                        principalColumn: "filepkgid");
                    table.ForeignKey(
                        name: "FK_AppExportFilePackageMessage_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_AppSendMessageForAEFPM",
                        column: x => x.msgid,
                        principalSchema: "Replicator",
                        principalTable: "AppSendMessage",
                        principalColumn: "msgid");
                });

            migrationBuilder.CreateTable(
                name: "AppImportFilePackageMessage",
                schema: "Replicator",
                columns: table => new
                {
                    filepackagemsgid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    filepkgid = table.Column<Guid>(type: "uuid", nullable: false),
                    msgid = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppImportFilePackageMessage", x => x.filepackagemsgid);
                    table.ForeignKey(
                        name: "FK_AppImportFilePackageMessage_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_AppImportPackageForAIFPM",
                        column: x => x.filepkgid,
                        principalSchema: "Replicator",
                        principalTable: "AppImportFilePackage",
                        principalColumn: "filepkgid");
                    table.ForeignKey(
                        name: "FK_AppRcvMessageForAIFPM",
                        column: x => x.msgid,
                        principalSchema: "Replicator",
                        principalTable: "AppRcvMessage",
                        principalColumn: "msgid");
                });

            migrationBuilder.CreateTable(
                name: "AppObjectDefItemAttributes",
                schema: "Replicator",
                columns: table => new
                {
                    appobjdefitemattrid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    appobjdefitemid = table.Column<Guid>(type: "uuid", nullable: false),
                    attrcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    attrvalue = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    attrlongvalue = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppObjectDefItemAttributes", x => x.appobjdefitemattrid);
                    table.ForeignKey(
                        name: "FK_AppObjectDefItemAttributes_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_AppObjectDefItemHasAttrs",
                        column: x => x.appobjdefitemid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjectDefItem",
                        principalColumn: "appobjdefitemid");
                });

            migrationBuilder.CreateTable(
                name: "AppPackageExportDataFile",
                schema: "Replicator",
                columns: table => new
                {
                    pkgdatafileid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    packageid = table.Column<Guid>(type: "uuid", nullable: false),
                    datafileid = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppPackageExportDataFile", x => x.pkgdatafileid);
                    table.ForeignKey(
                        name: "FK_AOEDFForAPEDF",
                        column: x => x.datafileid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjectExportDataFile",
                        principalColumn: "datafileid");
                    table.ForeignKey(
                        name: "FK_AppExportPackageForAPEDF",
                        column: x => x.packageid,
                        principalSchema: "Replicator",
                        principalTable: "AppExportPackage",
                        principalColumn: "packageid");
                    table.ForeignKey(
                        name: "FK_AppPackageExportDataFile_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "AppObjImportTarget",
                schema: "Replicator",
                columns: table => new
                {
                    appobjimptrgid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    appobjdefid = table.Column<Guid>(type: "uuid", nullable: false),
                    datafileid = table.Column<Guid>(type: "uuid", nullable: false),
                    orderno = table.Column<decimal>(type: "numeric(10)", precision: 10, nullable: false),
                    updated = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: true, defaultValueSql: "0"),
                    inserted = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: true),
                    failed = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    started = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    finished = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", precision: 15, nullable: true),
                    processed = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    processedby = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppObjImportTarget", x => x.appobjimptrgid);
                    table.ForeignKey(
                        name: "FK_AOIDFAOIT",
                        column: x => x.datafileid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjectImportDataFile",
                        principalColumn: "datafileid");
                    table.ForeignKey(
                        name: "FK_AOIT_ProcBy",
                        column: x => x.processedby,
                        principalSchema: "Replicator",
                        principalTable: "ReplUser",
                        principalColumn: "userid");
                    table.ForeignKey(
                        name: "FK_AppObjIm_FK_AppObj_AppObjEC",
                        column: x => x.appobjdefid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjectDef",
                        principalColumn: "appobjdefid");
                    table.ForeignKey(
                        name: "FK_AppObjImportTarget_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "AppPackageImportDataFile",
                schema: "Replicator",
                columns: table => new
                {
                    pkgdatafileid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    packageid = table.Column<Guid>(type: "uuid", nullable: false),
                    datafileid = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppPackageImportDataFile", x => x.pkgdatafileid);
                    table.ForeignKey(
                        name: "FK_AOIDFForAPIDF",
                        column: x => x.datafileid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjectImportDataFile",
                        principalColumn: "datafileid");
                    table.ForeignKey(
                        name: "FK_AppImportPackageForAPIDF",
                        column: x => x.packageid,
                        principalSchema: "Replicator",
                        principalTable: "AppImportPackage",
                        principalColumn: "packageid");
                    table.ForeignKey(
                        name: "FK_AppPackageImportDataFile_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                });

            migrationBuilder.CreateTable(
                name: "AppObjImportTargetLog",
                schema: "Replicator",
                columns: table => new
                {
                    appobjimptrglogid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "pg_uuid_v7()"),
                    appobjimptrgid = table.Column<Guid>(type: "uuid", nullable: false),
                    procrunlogid = table.Column<Guid>(type: "uuid", nullable: false),
                    rownumber = table.Column<decimal>(type: "numeric(15)", precision: 15, nullable: false),
                    rowcontent = table.Column<string>(type: "text", nullable: true),
                    errtype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    status = table.Column<decimal>(type: "numeric(2)", precision: 2, nullable: false),
                    deleted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    lastupdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "(now() AT TIME ZONE 'utc'::text)"),
                    updatesite = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppObjImportTargetLog", x => x.appobjimptrglogid);
                    table.ForeignKey(
                        name: "FK_AppObjImportTargetForAOITE",
                        column: x => x.appobjimptrgid,
                        principalSchema: "Replicator",
                        principalTable: "AppObjImportTarget",
                        principalColumn: "appobjimptrgid");
                    table.ForeignKey(
                        name: "FK_AppObjImportTargetLog_",
                        column: x => x.updatesite,
                        principalSchema: "Replicator",
                        principalTable: "Site",
                        principalColumn: "siteid");
                    table.ForeignKey(
                        name: "FK_ProcessRunLogForAOITE",
                        column: x => x.procrunlogid,
                        principalSchema: "Replicator",
                        principalTable: "ProcessRunLog",
                        principalColumn: "procrunlogid");
                });

            migrationBuilder.CreateIndex(
                name: "FK_AppExportFilePackage_",
                schema: "Replicator",
                table: "AppExportFilePackage",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppExportPackageHasFiles",
                schema: "Replicator",
                table: "AppExportFilePackage",
                column: "packageid");

            migrationBuilder.CreateIndex(
                name: "IDX_AppExportFilePackage",
                schema: "Replicator",
                table: "AppExportFilePackage",
                column: "filename");

            migrationBuilder.CreateIndex(
                name: "IDX_Surv_AEFP_AEP",
                schema: "Replicator",
                table: "AppExportFilePackage",
                columns: new[] { "packageid", "deleted" });

            migrationBuilder.CreateIndex(
                name: "FK_AEFPM_PostedBy",
                schema: "Replicator",
                table: "AppExportFilePackageMessage",
                column: "postedby");

            migrationBuilder.CreateIndex(
                name: "FK_AppExportFilePackageHasMSGS",
                schema: "Replicator",
                table: "AppExportFilePackageMessage",
                column: "filepkgid");

            migrationBuilder.CreateIndex(
                name: "FK_AppExportFilePackageMessage_",
                schema: "Replicator",
                table: "AppExportFilePackageMessage",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppSendMessageForAEFPM",
                schema: "Replicator",
                table: "AppExportFilePackageMessage",
                column: "msgid");

            migrationBuilder.CreateIndex(
                name: "IX_AppExportFilePackageMessage_processedby",
                schema: "Replicator",
                table: "AppExportFilePackageMessage",
                column: "processedby");

            migrationBuilder.CreateIndex(
                name: "FK_AEP_DestinationSite",
                schema: "Replicator",
                table: "AppExportPackage",
                column: "destinationsite");

            migrationBuilder.CreateIndex(
                name: "FK_AEP_PostedBy",
                schema: "Replicator",
                table: "AppExportPackage",
                column: "postedby");

            migrationBuilder.CreateIndex(
                name: "FK_AEP_ProcessedBy",
                schema: "Replicator",
                table: "AppExportPackage",
                column: "processedby");

            migrationBuilder.CreateIndex(
                name: "FK_AEP_SourceSite",
                schema: "Replicator",
                table: "AppExportPackage",
                column: "sourcesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppExportPackage_",
                schema: "Replicator",
                table: "AppExportPackage",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "IDX_AEP_SSDSSN",
                schema: "Replicator",
                table: "AppExportPackage",
                columns: new[] { "sourcesite", "destinationsite", "sequenceno" },
                descending: new[] { false, false, true })
                .Annotation("Npgsql:IndexNullSortOrder", new[] { NullSortOrder.NullsLast, NullSortOrder.NullsLast, NullSortOrder.NullsLast });

            migrationBuilder.CreateIndex(
                name: "IX_AEP_SourceSite",
                schema: "Replicator",
                table: "AppExportPackage",
                column: "sourcesite");

            migrationBuilder.CreateIndex(
                name: "IX_PERF_AEP",
                schema: "Replicator",
                table: "AppExportPackage",
                columns: new[] { "lastupdated", "updatesite", "sourcesite", "destinationsite" },
                descending: new[] { true, false, false, false })
                .Annotation("Npgsql:IndexNullSortOrder", new[] { NullSortOrder.NullsLast, NullSortOrder.NullsLast, NullSortOrder.NullsLast, NullSortOrder.NullsLast });

            migrationBuilder.CreateIndex(
                name: "FK_AIFP_ProcessedBy",
                schema: "Replicator",
                table: "AppImportFilePackage",
                column: "receivedby");

            migrationBuilder.CreateIndex(
                name: "FK_AppImportFilePackage_",
                schema: "Replicator",
                table: "AppImportFilePackage",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppImportPackageForAIFP",
                schema: "Replicator",
                table: "AppImportFilePackage",
                column: "packageid");

            migrationBuilder.CreateIndex(
                name: "IDX_Surv_AIFP_AIP",
                schema: "Replicator",
                table: "AppImportFilePackage",
                columns: new[] { "packageid", "deleted" });

            migrationBuilder.CreateIndex(
                name: "FK_AppImportFilePackageMessage_",
                schema: "Replicator",
                table: "AppImportFilePackageMessage",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppImportPackageForAIFPM",
                schema: "Replicator",
                table: "AppImportFilePackageMessage",
                column: "filepkgid");

            migrationBuilder.CreateIndex(
                name: "FK_AppRcvMessageForAIFPM",
                schema: "Replicator",
                table: "AppImportFilePackageMessage",
                column: "msgid");

            migrationBuilder.CreateIndex(
                name: "FK_AIP_DestinationSite",
                schema: "Replicator",
                table: "AppImportPackage",
                column: "destinationsite");

            migrationBuilder.CreateIndex(
                name: "FK_AIP_JoinedBy",
                schema: "Replicator",
                table: "AppImportPackage",
                column: "joinedby");

            migrationBuilder.CreateIndex(
                name: "FK_AIP_PostedBy",
                schema: "Replicator",
                table: "AppImportPackage",
                column: "postedby");

            migrationBuilder.CreateIndex(
                name: "FK_AIP_ProcessedBy",
                schema: "Replicator",
                table: "AppImportPackage",
                column: "processedby");

            migrationBuilder.CreateIndex(
                name: "FK_AIP_SourceSite",
                schema: "Replicator",
                table: "AppImportPackage",
                column: "sourcesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppImportPackage_",
                schema: "Replicator",
                table: "AppImportPackage",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "IDX_AIP_SSDSSN",
                schema: "Replicator",
                table: "AppImportPackage",
                columns: new[] { "sourcesite", "destinationsite", "sequenceno" },
                descending: new[] { false, false, true })
                .Annotation("Npgsql:IndexNullSortOrder", new[] { NullSortOrder.NullsLast, NullSortOrder.NullsLast, NullSortOrder.NullsLast });

            migrationBuilder.CreateIndex(
                name: "FK_Application_",
                schema: "Replicator",
                table: "Application",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_ApplicationForAS",
                schema: "Replicator",
                table: "ApplicationSite",
                column: "applicationid");

            migrationBuilder.CreateIndex(
                name: "FK_ApplicationSite_",
                schema: "Replicator",
                table: "ApplicationSite",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_ApplicationSiteHasParent",
                schema: "Replicator",
                table: "ApplicationSite",
                column: "parentappsiteid");

            migrationBuilder.CreateIndex(
                name: "FK_SiteForApplicationSite",
                schema: "Replicator",
                table: "ApplicationSite",
                column: "siteid");

            migrationBuilder.CreateIndex(
                name: "FK_ApplicationForAppObject",
                schema: "Replicator",
                table: "AppObject",
                column: "applicationid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObject_",
                schema: "Replicator",
                table: "AppObject",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectHasParent",
                schema: "Replicator",
                table: "AppObject",
                column: "versionof");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectIsOfType",
                schema: "Replicator",
                table: "AppObject",
                column: "objecttypeid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectAttributes_",
                schema: "Replicator",
                table: "AppObjectAttributes",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectHasAttrs",
                schema: "Replicator",
                table: "AppObjectAttributes",
                column: "objectid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectDef_",
                schema: "Replicator",
                table: "AppObjectDef",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectDefHasParent",
                schema: "Replicator",
                table: "AppObjectDef",
                column: "parentappobjdefid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectHasDefs",
                schema: "Replicator",
                table: "AppObjectDef",
                column: "objectid");

            migrationBuilder.CreateIndex(
                name: "IX_AppObjectDef_appobjdefid",
                schema: "Replicator",
                table: "AppObjectDef",
                column: "appobjdefid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectDefAttributes_",
                schema: "Replicator",
                table: "AppObjectDefAttributes",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectDefHasAttrs",
                schema: "Replicator",
                table: "AppObjectDefAttributes",
                column: "appobjdefid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectDefForAODI",
                schema: "Replicator",
                table: "AppObjectDefItem",
                column: "appobjdefid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectDefItem_",
                schema: "Replicator",
                table: "AppObjectDefItem",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_ObjectTypeItemForAODI",
                schema: "Replicator",
                table: "AppObjectDefItem",
                column: "objtypeitemid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectDefItemAttributes_",
                schema: "Replicator",
                table: "AppObjectDefItemAttributes",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectDefItemHasAttrs",
                schema: "Replicator",
                table: "AppObjectDefItemAttributes",
                column: "appobjdefitemid");

            migrationBuilder.CreateIndex(
                name: "FK_AOEDF_DestinationSite",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                column: "destinationsite");

            migrationBuilder.CreateIndex(
                name: "FK_AOEDF_PostedBy",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                column: "postedby");

            migrationBuilder.CreateIndex(
                name: "FK_AOEDF_ProcessedBy",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                column: "processedby");

            migrationBuilder.CreateIndex(
                name: "FK_AOEDF_SourceSite",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                column: "sourcesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectDefForAOEDF",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                column: "appobjdefid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectExportDataFile_",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "IDX_AppObjectExportDataFile",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                columns: new[] { "appobjdefid", "sourcesite", "destinationsite", "rundate", "dftype" });

            migrationBuilder.CreateIndex(
                name: "IX_Dashboard_2",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                columns: new[] { "processed", "sourcesite", "destinationsite", "guid", "rundate" });

            migrationBuilder.CreateIndex(
                name: "IX_Dashboard_3",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                columns: new[] { "deleted", "created", "status", "sourcesite" });

            migrationBuilder.CreateIndex(
                name: "IX_Perf_AppObjectExportDataFile",
                schema: "Replicator",
                table: "AppObjectExportDataFile",
                columns: new[] { "lastupdated", "updatesite", "appobjdefid", "sourcesite", "destinationsite", "status", "deleted" });

            migrationBuilder.CreateIndex(
                name: "FK_AOIDF_DestinationSite",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                column: "destinationsite");

            migrationBuilder.CreateIndex(
                name: "FK_AOIDF_PostedBy",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                column: "postedby");

            migrationBuilder.CreateIndex(
                name: "FK_AOIDF_SourceSite",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                column: "sourcesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectDefForAOIDF",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                column: "appobjdefid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectImportDataFile_",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "IX_Perf_AppObjectImportDataFile",
                schema: "Replicator",
                table: "AppObjectImportDataFile",
                columns: new[] { "lastupdated", "updatesite", "appobjdefid", "sourcesite", "destinationsite", "status", "deleted" });

            migrationBuilder.CreateIndex(
                name: "FK_ApplicationSiteForAOI",
                schema: "Replicator",
                table: "AppObjectInstallation",
                column: "appsiteid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectForAOI",
                schema: "Replicator",
                table: "AppObjectInstallation",
                column: "objectid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectInstallation_",
                schema: "Replicator",
                table: "AppObjectInstallation",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_SiteForAOI",
                schema: "Replicator",
                table: "AppObjectInstallation",
                column: "sender");

            migrationBuilder.CreateIndex(
                name: "FK_AOIDFAOIT",
                schema: "Replicator",
                table: "AppObjImportTarget",
                column: "datafileid");

            migrationBuilder.CreateIndex(
                name: "FK_AOIT_ProcBy",
                schema: "Replicator",
                table: "AppObjImportTarget",
                column: "processedby");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjIm_FK_AppObj_AppObjEC",
                schema: "Replicator",
                table: "AppObjImportTarget",
                column: "appobjdefid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjImportTarget_",
                schema: "Replicator",
                table: "AppObjImportTarget",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "IDX_Surv_AOIT_AOIDF",
                schema: "Replicator",
                table: "AppObjImportTarget",
                columns: new[] { "datafileid", "deleted" });

            migrationBuilder.CreateIndex(
                name: "IX_AOIDFAOIT",
                schema: "Replicator",
                table: "AppObjImportTarget",
                column: "datafileid");

            migrationBuilder.CreateIndex(
                name: "IX_AOIT_UpdateSite",
                schema: "Replicator",
                table: "AppObjImportTarget",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "IX_Dashboard_1",
                schema: "Replicator",
                table: "AppObjImportTarget",
                columns: new[] { "processed", "deleted", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_Perf_AOIT",
                schema: "Replicator",
                table: "AppObjImportTarget",
                columns: new[] { "lastupdated", "updatesite", "appobjdefid", "datafileid", "status", "deleted" });

            migrationBuilder.CreateIndex(
                name: "FK_AppObjImportTargetForAOITE",
                schema: "Replicator",
                table: "AppObjImportTargetLog",
                column: "appobjimptrgid");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjImportTargetLog_",
                schema: "Replicator",
                table: "AppObjImportTargetLog",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_ProcessRunLogForAOITE",
                schema: "Replicator",
                table: "AppObjImportTargetLog",
                column: "procrunlogid");

            migrationBuilder.CreateIndex(
                name: "FK_AOEDFForAPEDF",
                schema: "Replicator",
                table: "AppPackageExportDataFile",
                column: "datafileid");

            migrationBuilder.CreateIndex(
                name: "FK_AppExportPackageForAPEDF",
                schema: "Replicator",
                table: "AppPackageExportDataFile",
                column: "packageid");

            migrationBuilder.CreateIndex(
                name: "FK_AppPackageExportDataFile_",
                schema: "Replicator",
                table: "AppPackageExportDataFile",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "IDX_Surv_APEDF_AEP",
                schema: "Replicator",
                table: "AppPackageExportDataFile",
                columns: new[] { "packageid", "deleted" });

            migrationBuilder.CreateIndex(
                name: "IDX_Surv_APEDF_AOEDF",
                schema: "Replicator",
                table: "AppPackageExportDataFile",
                columns: new[] { "datafileid", "deleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Perf_AppPackageExportDataFile",
                schema: "Replicator",
                table: "AppPackageExportDataFile",
                columns: new[] { "lastupdated", "updatesite", "packageid", "datafileid", "status", "deleted" });

            migrationBuilder.CreateIndex(
                name: "FK_AOIDFForAPIDF",
                schema: "Replicator",
                table: "AppPackageImportDataFile",
                column: "datafileid");

            migrationBuilder.CreateIndex(
                name: "FK_AppImportPackageForAPIDF",
                schema: "Replicator",
                table: "AppPackageImportDataFile",
                column: "packageid");

            migrationBuilder.CreateIndex(
                name: "FK_AppPackageImportDataFile_",
                schema: "Replicator",
                table: "AppPackageImportDataFile",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "IDX_Surv_APIDF_AIP",
                schema: "Replicator",
                table: "AppPackageImportDataFile",
                columns: new[] { "packageid", "deleted" });

            migrationBuilder.CreateIndex(
                name: "IDX_Surv_APIDF_AOIDF",
                schema: "Replicator",
                table: "AppPackageImportDataFile",
                columns: new[] { "datafileid", "deleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Perf_AppPackageImportDataFile",
                schema: "Replicator",
                table: "AppPackageImportDataFile",
                columns: new[] { "lastupdated", "updatesite", "packageid", "datafileid", "status", "deleted" });

            migrationBuilder.CreateIndex(
                name: "FK_AppRcvMessage_",
                schema: "Replicator",
                table: "AppRcvMessage",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_ARM_DestinationSite",
                schema: "Replicator",
                table: "AppRcvMessage",
                column: "destinationsite");

            migrationBuilder.CreateIndex(
                name: "FK_ARM_ProcessedBy",
                schema: "Replicator",
                table: "AppRcvMessage",
                column: "processedby");

            migrationBuilder.CreateIndex(
                name: "FK_ARM_ReceivedBy",
                schema: "Replicator",
                table: "AppRcvMessage",
                column: "receivedby");

            migrationBuilder.CreateIndex(
                name: "FK_ARM_SourceSite",
                schema: "Replicator",
                table: "AppRcvMessage",
                column: "sourcesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppSendMessage_",
                schema: "Replicator",
                table: "AppSendMessage",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_ASM_DestinationSite",
                schema: "Replicator",
                table: "AppSendMessage",
                column: "destinationsite");

            migrationBuilder.CreateIndex(
                name: "FK_ASM_ProcessedBy",
                schema: "Replicator",
                table: "AppSendMessage",
                column: "processedby");

            migrationBuilder.CreateIndex(
                name: "FK_ASM_ReceivedBy",
                schema: "Replicator",
                table: "AppSendMessage",
                column: "postedby");

            migrationBuilder.CreateIndex(
                name: "FK_ASM_SourceSite",
                schema: "Replicator",
                table: "AppSendMessage",
                column: "sourcesite");

            migrationBuilder.CreateIndex(
                name: "FK_CurrentSite_",
                schema: "Replicator",
                table: "CurrentSite",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_SiteToSite",
                schema: "Replicator",
                table: "CurrentSite",
                column: "siteid");

            migrationBuilder.CreateIndex(
                name: "FK_InstallationInfo_",
                schema: "Replicator",
                table: "InstallationInfo",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectDefForLERD",
                schema: "Replicator",
                table: "LastExportRunDate",
                column: "appobjdefid");

            migrationBuilder.CreateIndex(
                name: "FK_DestinationAppSiteForLERD",
                schema: "Replicator",
                table: "LastExportRunDate",
                column: "destinationsite");

            migrationBuilder.CreateIndex(
                name: "FK_LastExportRunDate_",
                schema: "Replicator",
                table: "LastExportRunDate",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_SourceAppSiteForLERD",
                schema: "Replicator",
                table: "LastExportRunDate",
                column: "sourcesite");

            migrationBuilder.CreateIndex(
                name: "FK_AppObjectDefForLIRD",
                schema: "Replicator",
                table: "LastImportRunDate",
                column: "appobjdefid");

            migrationBuilder.CreateIndex(
                name: "FK_DestinationAppSiteForLIRD",
                schema: "Replicator",
                table: "LastImportRunDate",
                column: "destinationsite");

            migrationBuilder.CreateIndex(
                name: "FK_LastImportRunDate_",
                schema: "Replicator",
                table: "LastImportRunDate",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_SourceAppSiteForLIRD",
                schema: "Replicator",
                table: "LastImportRunDate",
                column: "sourcesite");

            migrationBuilder.CreateIndex(
                name: "FK_ObjectType_",
                schema: "Replicator",
                table: "ObjectType",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "IDX_ObjectType",
                schema: "Replicator",
                table: "ObjectType",
                column: "typecode");

            migrationBuilder.CreateIndex(
                name: "FK_ObjectTypeForOTI",
                schema: "Replicator",
                table: "ObjectTypeItem",
                column: "objecttypeid");

            migrationBuilder.CreateIndex(
                name: "FK_ObjectTypeItem_",
                schema: "Replicator",
                table: "ObjectTypeItem",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "IDX_ObjectTypeItem",
                schema: "Replicator",
                table: "ObjectTypeItem",
                column: "itemcode");

            migrationBuilder.CreateIndex(
                name: "FK_PkSequence_",
                schema: "Replicator",
                table: "PkSequence",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_DestinationAppSiteForPR",
                schema: "Replicator",
                table: "ProcessRun",
                column: "destinationsite");

            migrationBuilder.CreateIndex(
                name: "FK_ProcessRun_",
                schema: "Replicator",
                table: "ProcessRun",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_SourceAppSiteForPR",
                schema: "Replicator",
                table: "ProcessRun",
                column: "sourcesite");

            migrationBuilder.CreateIndex(
                name: "FK_ProcessRunCounter_",
                schema: "Replicator",
                table: "ProcessRunCounter",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_ProcessRunForPRC",
                schema: "Replicator",
                table: "ProcessRunCounter",
                column: "processrunid");

            migrationBuilder.CreateIndex(
                name: "FK_ProcessRunForPRL",
                schema: "Replicator",
                table: "ProcessRunLog",
                column: "processrunid");

            migrationBuilder.CreateIndex(
                name: "FK_ProcessRunLog_",
                schema: "Replicator",
                table: "ProcessRunLog",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_ProcessRunLog_LoggedBy",
                schema: "Replicator",
                table: "ProcessRunLog",
                column: "loggedby");

            migrationBuilder.CreateIndex(
                name: "IDX_Surv_ProcessRunLog",
                schema: "Replicator",
                table: "ProcessRunLog",
                columns: new[] { "processrunid", "logged", "deleted", "logtype" });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessRunLog_LoggedBy",
                schema: "Replicator",
                table: "ProcessRunLog",
                column: "loggedby");

            migrationBuilder.CreateIndex(
                name: "FK_ReplUser_",
                schema: "Replicator",
                table: "ReplUser",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "IDX_ReplUser",
                schema: "Replicator",
                table: "ReplUser",
                columns: new[] { "logonid", "status", "deleted" });

            migrationBuilder.CreateIndex(
                name: "FK_Setting_",
                schema: "Replicator",
                table: "Setting",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_SettingSessionForSession",
                schema: "Replicator",
                table: "Setting",
                column: "settingsectionid");

            migrationBuilder.CreateIndex(
                name: "FK_SettingPreference_",
                schema: "Replicator",
                table: "SettingPreference",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_SettingPreferenceIsOfType",
                schema: "Replicator",
                table: "SettingPreference",
                column: "settingtypeid");

            migrationBuilder.CreateIndex(
                name: "FK_SettingSectionForSP",
                schema: "Replicator",
                table: "SettingPreference",
                column: "settingsectionid");

            migrationBuilder.CreateIndex(
                name: "FK_SettingSection_",
                schema: "Replicator",
                table: "SettingSection",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_SettingSectionIsOfType",
                schema: "Replicator",
                table: "SettingSection",
                column: "settingtypeid");

            migrationBuilder.CreateIndex(
                name: "FK_SettingType_",
                schema: "Replicator",
                table: "SettingType",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "IDX_SettingType",
                schema: "Replicator",
                table: "SettingType",
                column: "typecode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_Site_",
                schema: "Replicator",
                table: "Site",
                column: "updatesite");

            migrationBuilder.CreateIndex(
                name: "FK_SiteForVI",
                schema: "Replicator",
                table: "VersionInfo",
                column: "siteid");

            migrationBuilder.CreateIndex(
                name: "FK_VersionInfo_",
                schema: "Replicator",
                table: "VersionInfo",
                column: "updatesite");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppExportFilePackageMessage",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppImportFilePackageMessage",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppObjectAttributes",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppObjectDefAttributes",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppObjectDefItemAttributes",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppObjectInstallation",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppObjImportTargetLog",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppPackageExportDataFile",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppPackageImportDataFile",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "CurrentSite",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "InstallationInfo",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "LastExportRunDate",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "LastImportRunDate",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "PkSequence",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "ProcessRunCounter",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "Setting",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "SettingPreference",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "VersionInfo",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppExportFilePackage",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppSendMessage",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppImportFilePackage",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppRcvMessage",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppObjectDefItem",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppObjImportTarget",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "ProcessRunLog",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppObjectExportDataFile",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "SettingSection",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppExportPackage",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppImportPackage",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "ObjectTypeItem",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppObjectImportDataFile",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "ProcessRun",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "SettingType",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "ReplUser",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppObjectDef",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "ApplicationSite",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "AppObject",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "ObjectType",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "Application",
                schema: "Replicator");

            migrationBuilder.DropTable(
                name: "Site",
                schema: "Replicator");
            
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS pg_uuid_v7();");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS pg_uuid_v8();");
        }
    }
}

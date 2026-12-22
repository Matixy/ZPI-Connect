using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using ZpiConnect.Domain.Enums;

#nullable disable

namespace ZpiConnect.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:interface_language", "Polish,English")
                .Annotation("Npgsql:Enum:material_type", "ProjectSummary,ProjectPoster,MultimediaPresentation");

            migrationBuilder.CreateTable(
                name: "file_formats",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    extension = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    max_size_mb = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ffm_id_pk", x => x.id);
                    table.CheckConstraint("ffm_max_size_mb_ck", "max_size_mb > 0");
                });

            migrationBuilder.CreateTable(
                name: "presentation_rooms",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    building = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    room_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("prm_id_pk", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("rol_id_pk", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "technologies",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tch_id_pk", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    interface_language = table.Column<InterfaceLanguage>(type: "interface_language", nullable: false, defaultValue: InterfaceLanguage.Polish)
                },
                constraints: table =>
                {
                    table.PrimaryKey("usr_id_pk", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "zpi_editions",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    academic_year = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    materials_deadline = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    grades_deadline = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_zpi_editions", x => x.id);
                    table.CheckConstraint("zed_deadlines_ck", "grades_deadline > materials_deadline");
                });

            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    role_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("uro_id_pk", x => x.id);
                    table.ForeignKey(
                        name: "uro_role_id_fk",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "uro_user_id_fk",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "event_schedules",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    edition_id = table.Column<int>(type: "integer", nullable: false),
                    is_published = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    published_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("esc_id_pk", x => x.id);
                    table.ForeignKey(
                        name: "esc_edition_id_fk",
                        column: x => x.edition_id,
                        principalTable: "zpi_editions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "evaluation_committees",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    edition_id = table.Column<int>(type: "integer", nullable: false),
                    chair_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ecm_id_pk", x => x.id);
                    table.ForeignKey(
                        name: "ecm_chair_id_fk",
                        column: x => x.chair_id,
                        principalTable: "user_roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "ecm_edition_id_fk",
                        column: x => x.edition_id,
                        principalTable: "zpi_editions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "project_teams",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    edition_id = table.Column<int>(type: "integer", nullable: false),
                    supervisor_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ptm_id_pk", x => x.id);
                    table.ForeignKey(
                        name: "ptm_edition_id_fk",
                        column: x => x.edition_id,
                        principalTable: "zpi_editions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "ptm_supervisor_id_fk",
                        column: x => x.supervisor_id,
                        principalTable: "user_roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "committee_members",
                columns: table => new
                {
                    committee_id = table.Column<int>(type: "integer", nullable: false),
                    commission_member_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("cmm_pk", x => new { x.committee_id, x.commission_member_id });
                    table.ForeignKey(
                        name: "cmm_committee_id_fk",
                        column: x => x.committee_id,
                        principalTable: "evaluation_committees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "cmm_member_id_fk",
                        column: x => x.commission_member_id,
                        principalTable: "user_roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "presentation_slots",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    schedule_id = table.Column<int>(type: "integer", nullable: false),
                    room_id = table.Column<int>(type: "integer", nullable: false),
                    team_id = table.Column<int>(type: "integer", nullable: true),
                    start_time = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    end_time = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("psl_id_pk", x => x.id);
                    table.CheckConstraint("psl_times_ck", "end_time > start_time");
                    table.ForeignKey(
                        name: "psl_room_id_fk",
                        column: x => x.room_id,
                        principalTable: "presentation_rooms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "psl_schedule_id_fk",
                        column: x => x.schedule_id,
                        principalTable: "event_schedules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "psl_team_id_fk",
                        column: x => x.team_id,
                        principalTable: "project_teams",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "projects",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    team_id = table.Column<int>(type: "integer", nullable: false),
                    topic = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("prj_id_pk", x => x.id);
                    table.ForeignKey(
                        name: "prj_team_id_fk",
                        column: x => x.team_id,
                        principalTable: "project_teams",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "team_members",
                columns: table => new
                {
                    user_role_id = table.Column<int>(type: "integer", nullable: false),
                    team_id = table.Column<int>(type: "integer", nullable: false),
                    student_index = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tmb_user_role_id_pk", x => x.user_role_id);
                    table.ForeignKey(
                        name: "tmb_team_id_fk",
                        column: x => x.team_id,
                        principalTable: "project_teams",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "tmb_user_role_id_fk",
                        column: x => x.user_role_id,
                        principalTable: "user_roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "presentation_slot_jury_members",
                columns: table => new
                {
                    slot_id = table.Column<int>(type: "integer", nullable: false),
                    commission_member_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("sjm_pk", x => new { x.slot_id, x.commission_member_id });
                    table.ForeignKey(
                        name: "sjm_member_id_fk",
                        column: x => x.commission_member_id,
                        principalTable: "user_roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "sjm_slot_id_fk",
                        column: x => x.slot_id,
                        principalTable: "presentation_slots",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "project_materials",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    project_id = table.Column<int>(type: "integer", nullable: false),
                    material_type = table.Column<MaterialType>(type: "material_type", nullable: false),
                    uploaded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_materials", x => x.id);
                    table.ForeignKey(
                        name: "pmt_project_id_fk",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "project_files",
                columns: table => new
                {
                    material_id = table.Column<int>(type: "integer", nullable: false),
                    file_format_id = table.Column<int>(type: "integer", nullable: false),
                    size_mb = table.Column<double>(type: "double precision", nullable: false),
                    file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    file_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_files", x => x.material_id);
                    table.CheckConstraint("pfl_size_mb_ck", "size_mb > 0");
                    table.ForeignKey(
                        name: "FK_project_files_project_materials_material_id",
                        column: x => x.material_id,
                        principalTable: "project_materials",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "pfl_file_format_id_fk",
                        column: x => x.file_format_id,
                        principalTable: "file_formats",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "project_summaries",
                columns: table => new
                {
                    material_id = table.Column<int>(type: "integer", nullable: false),
                    assumptions_en = table.Column<string>(type: "text", nullable: false),
                    assumptions_pl = table.Column<string>(type: "text", nullable: false),
                    objectives_en = table.Column<string>(type: "text", nullable: false),
                    objectives_pl = table.Column<string>(type: "text", nullable: false),
                    results_en = table.Column<string>(type: "text", nullable: false),
                    results_pl = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_summaries", x => x.material_id);
                    table.ForeignKey(
                        name: "FK_project_summaries_project_materials_material_id",
                        column: x => x.material_id,
                        principalTable: "project_materials",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "multimedia_presentations",
                columns: table => new
                {
                    material_id = table.Column<int>(type: "integer", nullable: false),
                    share_consent = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_multimedia_presentations", x => x.material_id);
                    table.ForeignKey(
                        name: "FK_multimedia_presentations_project_files_material_id",
                        column: x => x.material_id,
                        principalTable: "project_files",
                        principalColumn: "material_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "project_summary_technologies",
                columns: table => new
                {
                    summary_id = table.Column<int>(type: "integer", nullable: false),
                    technology_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pst_pk", x => new { x.summary_id, x.technology_id });
                    table.ForeignKey(
                        name: "pst_summary_id_fk",
                        column: x => x.summary_id,
                        principalTable: "project_summaries",
                        principalColumn: "material_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "pst_technology_id_fk",
                        column: x => x.technology_id,
                        principalTable: "technologies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_committee_members_commission_member_id",
                table: "committee_members",
                column: "commission_member_id");

            migrationBuilder.CreateIndex(
                name: "ecm_edition_id_uk",
                table: "evaluation_committees",
                column: "edition_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_evaluation_committees_chair_id",
                table: "evaluation_committees",
                column: "chair_id");

            migrationBuilder.CreateIndex(
                name: "esc_edition_id_uk",
                table: "event_schedules",
                column: "edition_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ffm_extension_uk",
                table: "file_formats",
                column: "extension",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "prm_building_room_uk",
                table: "presentation_rooms",
                columns: new[] { "building", "room_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_presentation_slot_jury_members_commission_member_id",
                table: "presentation_slot_jury_members",
                column: "commission_member_id");

            migrationBuilder.CreateIndex(
                name: "idx_presentation_slots_schedule_id",
                table: "presentation_slots",
                column: "schedule_id");

            migrationBuilder.CreateIndex(
                name: "IX_presentation_slots_room_id",
                table: "presentation_slots",
                column: "room_id");

            migrationBuilder.CreateIndex(
                name: "psl_team_id_uk",
                table: "presentation_slots",
                column: "team_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_project_files_file_format_id",
                table: "project_files",
                column: "file_format_id");

            migrationBuilder.CreateIndex(
                name: "idx_project_materials_project_id",
                table: "project_materials",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "pmt_project_type_uk",
                table: "project_materials",
                columns: new[] { "project_id", "material_type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_project_summary_technologies_technology_id",
                table: "project_summary_technologies",
                column: "technology_id");

            migrationBuilder.CreateIndex(
                name: "idx_project_teams_edition_id",
                table: "project_teams",
                column: "edition_id");

            migrationBuilder.CreateIndex(
                name: "idx_project_teams_supervisor_id",
                table: "project_teams",
                column: "supervisor_id");

            migrationBuilder.CreateIndex(
                name: "ptm_edition_name_uk",
                table: "project_teams",
                columns: new[] { "edition_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "prj_team_id_uk",
                table: "projects",
                column: "team_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "rol_name_uk",
                table: "roles",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_team_members_team_id",
                table: "team_members",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "tmb_student_index_uk",
                table: "team_members",
                column: "student_index",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "tch_name_uk",
                table: "technologies",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_user_roles_user_id",
                table: "user_roles",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_user_roles_role_id",
                table: "user_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "uro_user_role_uk",
                table: "user_roles",
                columns: new[] { "user_id", "role_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "usr_email_uk",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "zed_academic_year_uk",
                table: "zpi_editions",
                column: "academic_year",
                unique: true);

            migrationBuilder.Sql("CREATE UNIQUE INDEX uq_technologies_name_lower ON technologies (LOWER(name));");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "committee_members");

            migrationBuilder.DropTable(
                name: "multimedia_presentations");

            migrationBuilder.DropTable(
                name: "presentation_slot_jury_members");

            migrationBuilder.DropTable(
                name: "project_summary_technologies");

            migrationBuilder.DropTable(
                name: "team_members");

            migrationBuilder.DropTable(
                name: "evaluation_committees");

            migrationBuilder.DropTable(
                name: "project_files");

            migrationBuilder.DropTable(
                name: "presentation_slots");

            migrationBuilder.DropTable(
                name: "project_summaries");

            migrationBuilder.DropTable(
                name: "technologies");

            migrationBuilder.DropTable(
                name: "file_formats");

            migrationBuilder.DropTable(
                name: "presentation_rooms");

            migrationBuilder.DropTable(
                name: "event_schedules");

            migrationBuilder.DropTable(
                name: "project_materials");

            migrationBuilder.DropTable(
                name: "projects");

            migrationBuilder.DropTable(
                name: "project_teams");

            migrationBuilder.DropTable(
                name: "zpi_editions");

            migrationBuilder.DropTable(
                name: "user_roles");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.Sql("DROP INDEX IF EXISTS uq_technologies_name_lower;");
        }
    }
}

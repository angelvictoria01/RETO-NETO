using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VsafeMonitor.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AlarmWorkflowV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Activities",
                table: "tickets",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ArrivalDate",
                table: "tickets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CompletionDate",
                table: "tickets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Diagnosis",
                table: "tickets",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ScheduledDate",
                table: "tickets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServiceType",
                table: "tickets",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "AcknowledgedAt",
                table: "incidents",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Diagnosis",
                table: "incidents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FirstResponseAt",
                table: "incidents",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FolioNumber",
                table: "incidents",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "PausedMinutesTotal",
                table: "incidents",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "Priority",
                table: "incidents",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RootCause",
                table: "incidents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Solution",
                table: "incidents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SourceAlarmId",
                table: "incidents",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "SupportGroup",
                table: "incidents",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastMaintenanceAt",
                table: "devices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "NextMaintenanceDueAt",
                table: "devices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "alarms",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedToUserId",
                table: "alarms",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "alarms",
                type: "character varying(60)",
                maxLength: 60,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "ComponentId",
                table: "alarms",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DuplicateOfAlarmId",
                table: "alarms",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Priority",
                table: "alarms",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SilencedUntil",
                table: "alarms",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AutoCloseAfterMinutes",
                table: "alarm_rules",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "alarm_rules",
                type: "character varying(60)",
                maxLength: 60,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ConditionsJson",
                table: "alarm_rules",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CooldownMinutes",
                table: "alarm_rules",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DefaultPriority",
                table: "alarm_rules",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DurationMinutes",
                table: "alarm_rules",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HeartbeatAbsenceMinutes",
                table: "alarm_rules",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RepetitionCount",
                table: "alarm_rules",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RepetitionWindowMinutes",
                table: "alarm_rules",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ScopeBranchId",
                table: "alarm_rules",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ScopeClientId",
                table: "alarm_rules",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScopeComponentType",
                table: "alarm_rules",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ScopeDeviceId",
                table: "alarm_rules",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ScopeDeviceModelId",
                table: "alarm_rules",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SuppressDuringMaintenance",
                table: "alarm_rules",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "alarm_state_transitions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AlarmId = table.Column<Guid>(type: "uuid", nullable: false),
                    FromStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ToStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PerformedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    PerformedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Comment = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EvidenceUrl = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_alarm_state_transitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_alarm_state_transitions_alarms_AlarmId",
                        column: x => x.AlarmId,
                        principalTable: "alarms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_alarm_state_transitions_users_PerformedByUserId",
                        column: x => x.PerformedByUserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "incident_comments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Comment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_incident_comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_incident_comments_incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalTable: "incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_incident_comments_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "incident_evidence",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_incident_evidence", x => x.Id);
                    table.ForeignKey(
                        name: "FK_incident_evidence_incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalTable: "incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_incident_evidence_users_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "rule_runtime_states",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AlarmRuleId = table.Column<Guid>(type: "uuid", nullable: false),
                    DeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConditionActiveSince = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    OccurrenceTimestampsJson = table.Column<string>(type: "text", nullable: true),
                    LastFiredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rule_runtime_states", x => x.Id);
                    table.ForeignKey(
                        name: "FK_rule_runtime_states_alarm_rules_AlarmRuleId",
                        column: x => x.AlarmRuleId,
                        principalTable: "alarm_rules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rule_runtime_states_devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sla_pauses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Reason = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Comment = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    StartedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    EndedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sla_pauses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_sla_pauses_incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalTable: "incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sla_pauses_users_EndedByUserId",
                        column: x => x.EndedByUserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sla_pauses_users_StartedByUserId",
                        column: x => x.StartedByUserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ticket_evidence",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_evidence", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ticket_evidence_tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ticket_evidence_users_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ticket_parts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    PartName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_parts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ticket_parts_tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_incidents_FolioNumber",
                table: "incidents",
                column: "FolioNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_incidents_SourceAlarmId",
                table: "incidents",
                column: "SourceAlarmId");

            migrationBuilder.CreateIndex(
                name: "IX_alarms_AssignedToUserId",
                table: "alarms",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_alarms_ComponentId",
                table: "alarms",
                column: "ComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_alarms_DuplicateOfAlarmId",
                table: "alarms",
                column: "DuplicateOfAlarmId");

            migrationBuilder.CreateIndex(
                name: "IX_alarm_rules_Code",
                table: "alarm_rules",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_alarm_state_transitions_AlarmId",
                table: "alarm_state_transitions",
                column: "AlarmId");

            migrationBuilder.CreateIndex(
                name: "IX_alarm_state_transitions_PerformedByUserId",
                table: "alarm_state_transitions",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_incident_comments_IncidentId",
                table: "incident_comments",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_incident_comments_UserId",
                table: "incident_comments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_incident_evidence_IncidentId",
                table: "incident_evidence",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_incident_evidence_UploadedByUserId",
                table: "incident_evidence",
                column: "UploadedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_rule_runtime_states_AlarmRuleId_DeviceId",
                table: "rule_runtime_states",
                columns: new[] { "AlarmRuleId", "DeviceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rule_runtime_states_DeviceId",
                table: "rule_runtime_states",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_sla_pauses_EndedByUserId",
                table: "sla_pauses",
                column: "EndedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_sla_pauses_IncidentId",
                table: "sla_pauses",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_sla_pauses_StartedByUserId",
                table: "sla_pauses",
                column: "StartedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_evidence_TicketId",
                table: "ticket_evidence",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_evidence_UploadedByUserId",
                table: "ticket_evidence",
                column: "UploadedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_parts_TicketId",
                table: "ticket_parts",
                column: "TicketId");

            migrationBuilder.AddForeignKey(
                name: "FK_alarms_alarms_DuplicateOfAlarmId",
                table: "alarms",
                column: "DuplicateOfAlarmId",
                principalTable: "alarms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_alarms_components_ComponentId",
                table: "alarms",
                column: "ComponentId",
                principalTable: "components",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_alarms_users_AssignedToUserId",
                table: "alarms",
                column: "AssignedToUserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_incidents_alarms_SourceAlarmId",
                table: "incidents",
                column: "SourceAlarmId",
                principalTable: "alarms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_alarms_alarms_DuplicateOfAlarmId",
                table: "alarms");

            migrationBuilder.DropForeignKey(
                name: "FK_alarms_components_ComponentId",
                table: "alarms");

            migrationBuilder.DropForeignKey(
                name: "FK_alarms_users_AssignedToUserId",
                table: "alarms");

            migrationBuilder.DropForeignKey(
                name: "FK_incidents_alarms_SourceAlarmId",
                table: "incidents");

            migrationBuilder.DropTable(
                name: "alarm_state_transitions");

            migrationBuilder.DropTable(
                name: "incident_comments");

            migrationBuilder.DropTable(
                name: "incident_evidence");

            migrationBuilder.DropTable(
                name: "rule_runtime_states");

            migrationBuilder.DropTable(
                name: "sla_pauses");

            migrationBuilder.DropTable(
                name: "ticket_evidence");

            migrationBuilder.DropTable(
                name: "ticket_parts");

            migrationBuilder.DropIndex(
                name: "IX_incidents_FolioNumber",
                table: "incidents");

            migrationBuilder.DropIndex(
                name: "IX_incidents_SourceAlarmId",
                table: "incidents");

            migrationBuilder.DropIndex(
                name: "IX_alarms_AssignedToUserId",
                table: "alarms");

            migrationBuilder.DropIndex(
                name: "IX_alarms_ComponentId",
                table: "alarms");

            migrationBuilder.DropIndex(
                name: "IX_alarms_DuplicateOfAlarmId",
                table: "alarms");

            migrationBuilder.DropIndex(
                name: "IX_alarm_rules_Code",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "Activities",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "ArrivalDate",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "CompletionDate",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "Diagnosis",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "ScheduledDate",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "ServiceType",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "AcknowledgedAt",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "Diagnosis",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "FirstResponseAt",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "FolioNumber",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "PausedMinutesTotal",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "RootCause",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "Solution",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "SourceAlarmId",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "SupportGroup",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "LastMaintenanceAt",
                table: "devices");

            migrationBuilder.DropColumn(
                name: "NextMaintenanceDueAt",
                table: "devices");

            migrationBuilder.DropColumn(
                name: "AssignedToUserId",
                table: "alarms");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "alarms");

            migrationBuilder.DropColumn(
                name: "ComponentId",
                table: "alarms");

            migrationBuilder.DropColumn(
                name: "DuplicateOfAlarmId",
                table: "alarms");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "alarms");

            migrationBuilder.DropColumn(
                name: "SilencedUntil",
                table: "alarms");

            migrationBuilder.DropColumn(
                name: "AutoCloseAfterMinutes",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "ConditionsJson",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "CooldownMinutes",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "DefaultPriority",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "DurationMinutes",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "HeartbeatAbsenceMinutes",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "RepetitionCount",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "RepetitionWindowMinutes",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "ScopeBranchId",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "ScopeClientId",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "ScopeComponentType",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "ScopeDeviceId",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "ScopeDeviceModelId",
                table: "alarm_rules");

            migrationBuilder.DropColumn(
                name: "SuppressDuringMaintenance",
                table: "alarm_rules");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "alarms",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);
        }
    }
}

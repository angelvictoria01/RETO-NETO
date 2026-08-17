export type DeviceStatus =
  | "ONLINE"
  | "ONLINE_WITH_WARNING"
  | "DEGRADED"
  | "PARTIAL_SERVICE"
  | "OUT_OF_SERVICE"
  | "OFFLINE"
  | "MAINTENANCE"
  | "SECURITY_LOCK"
  | "WAITING_FOR_PART"
  | "RETIRED"
  | "UNKNOWN";

export type Severity = "NORMAL" | "WARNING" | "DEGRADED" | "CRITICAL";

export type AlarmStatus =
  | "NEW"
  | "UNASSIGNED"
  | "ASSIGNED"
  | "ACKNOWLEDGED"
  | "DIAGNOSING"
  | "REMOTE_ATTENTION"
  | "WAITING_FOR_CUSTOMER"
  | "WAITING_FOR_PART"
  | "VISIT_SCHEDULED"
  | "TECHNICIAN_ON_SITE"
  | "RESOLVED"
  | "CLOSED"
  | "REOPENED"
  | "FALSE_POSITIVE"
  | "DUPLICATE"
  | "SUPPRESSED"
  | "MAINTENANCE";

export type AlarmPriority = "LOW" | "MEDIUM" | "HIGH" | "CRITICAL";
export type IncidentStatus = "OPEN" | "IN_PROGRESS" | "RESOLVED" | "CLOSED";
export type TicketStatus = "OPEN" | "IN_PROGRESS" | "PENDING" | "RESOLVED" | "CLOSED";
export type TicketPriority = "LOW" | "MEDIUM" | "HIGH" | "CRITICAL";
export type TicketServiceType = "REMOTE" | "ON_SITE" | "PREVENTIVE";
export type SlaPauseReason = "CUSTOMER_WAIT" | "NO_ACCESS" | "WAITING_FOR_PART" | "SCHEDULED_MAINTENANCE";
export type UserRole = "ADMIN" | "MONITORISTA" | "SOPORTE" | "SUPERVISOR" | "DIRECCION" | "CLIENTE";

export interface LoginResponse {
  token: string;
  expiresAt: string;
  userId: string;
  email: string;
  fullName: string;
  role: UserRole;
}

export interface DeviceListItem {
  id: string;
  serialNumber: string;
  name: string;
  clientName: string;
  branchName: string;
  modelName: string;
  category: string;
  status: DeviceStatus;
  isOnline: boolean;
  healthScore: number;
  lastHeartbeatAt: string | null;
  lastCpuPercent: number | null;
  lastMemoryPercent: number | null;
  lastDiskPercent: number | null;
  activeAlarmCount: number;
}

export interface ComponentDto {
  id: string;
  type: string;
  name: string;
  status: string;
  lastValue: string | null;
  lastUpdatedAt: string | null;
}

export interface TelemetryPoint {
  timestamp: string;
  cpuPercent: number;
  memoryPercent: number;
  diskPercent: number;
}

export interface DeviceDetail {
  id: string;
  serialNumber: string;
  name: string;
  clientId: string;
  clientName: string;
  branchId: string;
  branchName: string;
  city: string;
  state: string;
  deviceModelId: string;
  modelName: string;
  category: string;
  status: DeviceStatus;
  isOnline: boolean;
  healthScore: number;
  firmwareVersion: string;
  simulatedIpAddress: string;
  installedAt: string;
  lastHeartbeatAt: string | null;
  lastTelemetryAt: string | null;
  lastCpuPercent: number | null;
  lastMemoryPercent: number | null;
  lastDiskPercent: number | null;
  components: ComponentDto[];
  recentTelemetry: TelemetryPoint[];
}

export interface AlarmDto {
  id: string;
  deviceId: string;
  deviceName: string;
  deviceSerialNumber: string;
  clientName: string;
  branchName: string;
  componentName: string | null;
  code: string;
  severity: Severity;
  priority: AlarmPriority;
  status: AlarmStatus;
  message: string;
  raisedAt: string;
  assignedToUserName: string | null;
  acknowledgedByUserName: string | null;
  acknowledgedAt: string | null;
  resolvedAt: string | null;
  closedAt: string | null;
  silencedUntil: string | null;
  slaDueAt: string;
  correlationId: string;
}

export interface AlarmTransitionDto {
  performedAt: string;
  fromStatus: string;
  toStatus: string;
  performedByUserName: string | null;
  comment: string | null;
  reason: string | null;
  evidenceUrl: string | null;
}

export interface IncidentCommentDto {
  id: string;
  userName: string;
  comment: string;
  createdAt: string;
}

export interface IncidentEvidenceDto {
  id: string;
  userName: string;
  description: string;
  url: string | null;
  createdAt: string;
}

export interface SlaPauseDto {
  id: string;
  reason: SlaPauseReason;
  comment: string | null;
  startedByUserName: string;
  startedAt: string;
  endedByUserName: string | null;
  endedAt: string | null;
}

export interface IncidentDto {
  id: string;
  folioNumber: string;
  title: string;
  description: string | null;
  sourceAlarmId: string;
  deviceId: string;
  deviceName: string;
  clientName: string;
  branchName: string;
  severity: Severity;
  priority: AlarmPriority;
  status: IncidentStatus;
  assignedToUserName: string | null;
  supportGroup: string | null;
  diagnosis: string | null;
  rootCause: string | null;
  solution: string | null;
  openedAt: string;
  acknowledgedAt: string | null;
  firstResponseAt: string | null;
  resolvedAt: string | null;
  closedAt: string | null;
  slaTargetMinutes: number;
  slaDueAt: string;
  slaBreached: boolean;
  resolutionMinutes: number | null;
  pausedMinutesTotal: number;
  correlationId: string;
  alarmIds: string[];
  comments: IncidentCommentDto[];
  evidence: IncidentEvidenceDto[];
  slaPauses: SlaPauseDto[];
}

export interface TicketPartDto {
  id: string;
  partName: string;
  quantity: number;
}

export interface TicketEvidenceDto {
  id: string;
  userName: string;
  description: string;
  url: string | null;
  createdAt: string;
}

export interface TicketDto {
  id: string;
  ticketNumber: string;
  incidentId: string;
  subject: string;
  status: TicketStatus;
  priority: TicketPriority;
  serviceType: TicketServiceType;
  assignedToUserName: string | null;
  createdByUserName: string;
  createdAt: string;
  scheduledDate: string | null;
  arrivalDate: string | null;
  completionDate: string | null;
  closedAt: string | null;
  diagnosis: string | null;
  activities: string | null;
  resolutionNotes: string | null;
  parts: TicketPartDto[];
  evidence: TicketEvidenceDto[];
}

export interface RemoteActionDto {
  id: string;
  deviceId: string;
  deviceName: string;
  incidentId: string | null;
  actionType: string;
  status: string;
  requestedByUserName: string;
  requestedAt: string;
  sentAt: string | null;
  ackedAt: string | null;
  completedAt: string | null;
  resultMessage: string | null;
}

export interface TimelineEntry {
  timestamp: string;
  entityType: string;
  entityId: string;
  action: string;
  performedByUserName: string | null;
  detailsJson: string | null;
}

export interface DashboardSummary {
  totalDevices: number;
  onlineDevices: number;
  offlineDevices: number;
  devicesWithWarning: number;
  devicesDegraded: number;
  devicesOutOfService: number;
  devicesInMaintenance: number;
  activeAlarmsCritical: number;
  activeAlarmsDegraded: number;
  activeAlarmsWarning: number;
  openIncidents: number;
  openTickets: number;
  averageHealthScore: number;
  slaComplianceRatePercent: number;
  statusBreakdown: { status: DeviceStatus; count: number }[];
  clientHealth: { clientId: string; clientName: string; deviceCount: number; averageHealthScore: number; activeAlarms: number }[];
}

export interface ClientDto {
  id: string;
  name: string;
  taxId: string | null;
  contactName: string | null;
  contactEmail: string | null;
  isActive: boolean;
  branchCount: number;
  deviceCount: number;
}

export interface BranchDto {
  id: string;
  clientId: string;
  clientName: string;
  name: string;
  city: string;
  state: string;
  deviceCount: number;
}

export interface UserDto {
  id: string;
  email: string;
  fullName: string;
  role: UserRole;
  isActive: boolean;
  clientId: string | null;
}

export interface AlarmRuleDto {
  id: string;
  code: string;
  name: string;
  triggerEventType: string;
  conditionDescription: string | null;
  thresholdValue: number | null;
  durationMinutes: number | null;
  repetitionCount: number | null;
  repetitionWindowMinutes: number | null;
  heartbeatAbsenceMinutes: number | null;
  cooldownMinutes: number | null;
  autoCloseAfterMinutes: number | null;
  suppressDuringMaintenance: boolean;
  resultingSeverity: Severity;
  defaultPriority: AlarmPriority;
  slaTargetMinutes: number;
  isActive: boolean;
  autoCreateIncident: boolean;
}

export interface ScenarioCatalogItem {
  eventType: string;
  label: string;
  category: string;
  defaultSeverity: Severity;
}

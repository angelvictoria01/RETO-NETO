using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Application.Rules;

/// <summary>Determina si una AlarmRule aplica a un equipo dado su alcance configurado.</summary>
public static class RuleScopeMatcher
{
    public static bool Matches(AlarmRule rule, Guid clientId, Guid branchId, Guid deviceModelId, Guid deviceId, ComponentType? componentType)
    {
        if (rule.ScopeClientId.HasValue && rule.ScopeClientId != clientId) return false;
        if (rule.ScopeBranchId.HasValue && rule.ScopeBranchId != branchId) return false;
        if (rule.ScopeDeviceModelId.HasValue && rule.ScopeDeviceModelId != deviceModelId) return false;
        if (rule.ScopeDeviceId.HasValue && rule.ScopeDeviceId != deviceId) return false;
        if (rule.ScopeComponentType.HasValue && rule.ScopeComponentType != componentType) return false;
        return true;
    }
}

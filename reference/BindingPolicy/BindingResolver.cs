using System;
using System.Collections.Generic;
using System.Linq;

namespace ApplicationCapabilities.Reference;

// Provisional source-linked reference policy. This is not a stable public API.
public sealed record Slot(string Consumer, string Id, string Type, string Provider, string Role);
public sealed record Connection(string Id, string Scope, string Type, string Provider,
    string[] Roles, string Revision, string State, bool Authorized, bool ReferenceAvailable);
public sealed record Designation(string Id, string Scope, string Type, string Provider,
    string Role, string ConnectionId, string Revision);
public sealed record Result(string Status, string Source, string? ConnectionId, bool ReferenceResolved);
public static class BindingResolver
{
    public static Result Resolve(string scope, Slot slot, string? explicitId,
        IReadOnlyList<Designation> defaults, IReadOnlyList<Connection> connections)
    {
        // Null means the caller has no authored explicit assignment.
        // Reset must be an authored edit, not a recovery behavior.
        if (explicitId is not null)
            return Evaluate(explicitId, "explicit");

        var applicable = defaults.Where(d => d.Scope == scope &&
            d.Type == slot.Type && d.Provider == slot.Provider &&
            d.Role == slot.Role).ToArray();
        return applicable.Length switch
        {
            0 => new("unresolved", "none", null, false),
            1 => Evaluate(applicable[0].ConnectionId, "default"),
            _ => new("ambiguous", "default", null, false)
        };

        Result Evaluate(string id, string source)
        {
            var matches = connections.Where(c => c.Id == id).ToArray();
            if (matches.Length != 1)
                return new(matches.Length == 0 ? "missing" : "ambiguous-identity", source, null, false);
            var connection = matches[0];
            // Check visibility before reporting identity or state.
            if (!connection.Authorized || connection.Scope != scope)
                return new("refused", source, null, false);
            if (connection.State == "revoked")
                return new("revoked", source, connection.Id, false);
            if (connection.State != "available")
                return new("unverified", source, connection.Id, false);
            if (connection.Type != slot.Type || connection.Provider != slot.Provider ||
                !connection.Roles.Contains(slot.Role, StringComparer.Ordinal))
                return new("incompatible", source, connection.Id, false);
            if (!connection.ReferenceAvailable)
                return new("missing-reference", source, connection.Id, false);
            return new("resolved-reference", source, connection.Id, true);
        }
    }
}

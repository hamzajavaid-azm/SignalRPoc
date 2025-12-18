using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace SignaR_POC.Hubs;

/// <summary>
/// Resolves the SignalR UserIdentifier from the connection. This implementation prioritizes
/// a "userId" query string parameter, then the authenticated NameIdentifier claim, and
/// finally falls back to the connection id (not recommended for cross-connection identity).
/// </summary>
public class QueryStringUserIdProvider : IUserIdProvider
{
 public string? GetUserId(HubConnectionContext connection)
 {
 var httpContext = connection.GetHttpContext();
 if (httpContext is null)
 {
 return null;
 }

 if (httpContext.Request.Query.TryGetValue("userId", out var values))
 {
 var qsUserId = values.ToString();
 if (!string.IsNullOrWhiteSpace(qsUserId))
 {
 return qsUserId;
 }
 }

 // Fallback to claims-based identity if present
 var claimUserId = httpContext.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
 if (!string.IsNullOrWhiteSpace(claimUserId))
 {
 return claimUserId;
 }

 // As a last resort, you could return the connection id. Prefer explicit user ids.
 return connection.ConnectionId;
 }
}

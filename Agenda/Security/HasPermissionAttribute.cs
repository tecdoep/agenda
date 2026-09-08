using Microsoft.AspNetCore.Authorization;

namespace Agenda.Security;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class HasPermissionAttribute(string permiso) : AuthorizeAttribute(policy: permiso);

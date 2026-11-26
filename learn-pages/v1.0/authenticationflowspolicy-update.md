---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# Update authenticationFlowsPolicy - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Update the **selfServiceSignUp** property of an [authenticationFlowsPolicy](resources/authenticationflowspolicy) object. The properties **id**, **type**, and **description** cannot be modified.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Policy.ReadWrite.AuthenticationFlows | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Policy.ReadWrite.AuthenticationFlows | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *External ID User Flow Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /policies/authenticationFlowsPolicy
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, you can supply a JSON representation of the [authenticationFlowsPolicy](resources/authenticationflowspolicy) object.

The following table shows the properties that are required when you update the [authenticationFlowsPolicy](resources/authenticationflowspolicy).

| Property | Type | Description |
| --- | --- | --- |
| selfServiceSignUp | [selfServiceSignUpAuthenticationFlowConfiguration](resources/selfservicesignupauthenticationflowconfiguration) | Self-service sign-up configuration. |

## Response

If successful, this method returns a `204 No Content` response code and an empty response body.

## Example

### Request

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/policies/authenticationFlowsPolicy
Content-Type: application/json

{
  "selfServiceSignUp": {
    "isEnabled": true
  }
}
```

---

### Response

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/authenticationflowspolicy-update?view=graph-rest-beta&accept=text/markdown)

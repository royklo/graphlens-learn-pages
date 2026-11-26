---
ms.date: 2025-10-24T00:00:00.0000000Z
updated_at: 2026-08-03T15:31:00.0000000Z
git_commit_id: 8c35c6f6a5f28b95d654ade1c3f5af8dbfee2b3b
---

# List riskyAgents - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve the properties and relationships of a collection of [riskyAgent](resources/riskyagent) objects.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | IdentityRiskyAgent.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | IdentityRiskyAgent.Read.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Security Operator
- Security Reader
- Security Administrator

## HTTP request

```http
GET /identityProtection/riskyAgents
```

## Optional query parameters

This method supports the `$select`, `$count`, and `$filter` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [riskyAgent](resources/riskyagent) objects in the response body. The **odata.type** property indicates the type of risky agent which might be one of the following types: [riskyAgentIdentity](resources/riskyagentidentity), [riskyAgentIdentityBlueprintPrincipal](resources/riskyagentidentityblueprintprincipal), or [riskyAgentUser](resources/riskyagentuser).

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/identityProtection/riskyAgents
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.riskyAgentUser",
      "id": "ccdc88ee-d0bb-86b5-3500-1d38195c4d6f",
      "agentDisplayName": "RiskyUserFirstPartyApp2",
      "blueprintId": "b3390471-68c5-466a-9ac2-b93e2a454532",
      "identityType": "agentUser",
      "isDeleted": false,
      "isEnabled": true,
      "isProcessing": true,
      "riskLastModifiedDateTime": "2025-10-10T09:21:00.1031892Z",
      "riskState": "atRisk",
      "riskLevel": "high",
      "riskDetail": "none"
    },
    {
      "@odata.type": "#microsoft.graph.riskyAgentIdentity",
      "id": "ccdc88ee-d0bb-86b5-3500-1d38195c4d6f",
      "agentDisplayName": "AgentIdentityBot",
      "identityType": "agentIdentity",
      "isDeleted": false,
      "isEnabled": true,
      "isProcessing": true,
      "riskLastModifiedDateTime": "2025-10-10T22:40:15.7281572Z",
      "riskState": "atRisk",
      "riskLevel": "high",
      "riskDetail": "none"
    }
  ]
}
```
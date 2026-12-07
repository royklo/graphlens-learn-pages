---
ms.date: 2025-10-27T00:00:00.0000000Z
updated_at: 2026-11-19T00:47:00.0000000Z
git_commit_id: 06d79d35af25a4b12cbbdf58658bfe3bc8a8243f
---

# List agentIdentityBlueprintPrincipal objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve a list of [agentIdentityBlueprintPrincipal](resources/agentidentityblueprintprincipal) objects.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AgentIdentityBlueprintPrincipal.Read.All | AgentIdentityBlueprintPrincipal.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AgentIdentityBlueprintPrincipal.Read.All | AgentIdentityBlueprintPrincipal.ReadWrite.All |

Important

- A principal who creates an agent identity blueprint or blueprint principal is automatically assigned as the owner.
- Owners can create and modify agent identities associated with a blueprint they own without being assigned an Agent ID role.
- For nonowners to call this API in delegated scenarios using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference). This operation supports the following least-privileged built-in role:
    - [Agent ID Administrator](/en-us/entra/identity/role-based-access-control/permissions-reference#agent-id-administrator)

## HTTP request

```http
GET /servicePrincipals/microsoft.graph.agentIdentityBlueprintPrincipal
```

## Optional query parameters

This method supports the `$count`, `$expand`, `$filter`, `$orderby`, `$search`, `$select`, and `$top`[OData query parameters](/en-us/graph/query-parameters) to help customize the response. The default and maximum page size is 100 agent identity blueprint principal objects. Some queries are supported only when you use the **ConsistencyLevel** header set to `eventual` and `$count`. For more information, see [Advanced query capabilities on directory objects](/en-us/graph/aad-advanced-queries).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| ConsistencyLevel | eventual. This header and `$count` are required when using `$search`, or in specific usage of `$filter`. For more information about the use of **ConsistencyLevel** and `$count`, see [Advanced query capabilities on directory objects](/en-us/graph/aad-advanced-queries). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and collection of [agentIdentityBlueprintPrincipal](resources/agentidentityblueprintprincipal) objects in the response body.

## Example

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/servicePrincipals/microsoft.graph.agentIdentityBlueprintPrincipal?$select=id,appId,createdDateTime,createdByAppId,accountEnabled,appDisplayName,appOwnerOrganizationId,appRoleAssignmentRequired,appRoles,disabledByMicrosoftStatus,info,oauth2PermissionScopes,servicePrincipalType,tags,verifiedPublisher,lifecyclePolicyComplianceState,lifecyclePolicyComplianceStateReason,lifecyclePolicyComplianceStateLastModifiedDateTime,lifecyclePolicyNonComplianceDisablementDateTime
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.agentIdentityBlueprintPrincipal",
      "id": "f7c938db-8c3d-4d04-937b-456c3242ed95",
      "appId": "00001111-aaaa-2222-bbbb-3333cccc4444",
      "createdDateTime": "2019-09-17T19:10:35.2742618Z",
      "createdByAppId": "00000003-0000-0000-c000-000000000000",
      "accountEnabled": true,
      "appDisplayName": "My Sample App",
      "appOwnerOrganizationId": "aaaabbbb-0000-cccc-1111-dddd2222eeee",
      "appRoleAssignmentRequired": false,
      "appRoles": [],
      "disabledByMicrosoftStatus": null,
      "lifecyclePolicyComplianceState": "warning",
      "lifecyclePolicyComplianceStateReason": "Approaching policy renewal deadline",
      "lifecyclePolicyComplianceStateLastModifiedDateTime": "2026-04-01T10:30:00Z",
      "lifecyclePolicyNonComplianceDisablementDateTime": null,
      "info": {
        "termsOfServiceUrl": null,
        "supportUrl": null,
        "privacyStatementUrl": null,
        "marketingUrl": null,
        "logoUrl": null
      },
      "oauth2PermissionScopes": [],
      "servicePrincipalType": "Application",
      "tags": [],
      "verifiedPublisher": null
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/agentidentityblueprintprincipal-list?view=graph-rest-1.0&accept=text/markdown)

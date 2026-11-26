---
ms.date: 2025-10-27T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: fd4e2845db3c936648384403a19a91cd062687e1
---

# List agentIdentity objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve a list of [agentIdentity](resources/agentidentity) objects. Doesn't return other types of service principal objects.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AgentIdentity.Read.All | AgentIdentity.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AgentIdentity.Read.All | AgentIdentity.ReadWrite.All |

Important

- A principal who creates an agent identity blueprint or blueprint principal is automatically assigned as the owner.
- Owners can create and modify agent identities associated with a blueprint they own without being assigned an Agent ID role.
- For nonowners to call this API in delegated scenarios using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference). This operation supports the following least-privileged built-in role:
    - [Agent ID Administrator](/en-us/entra/identity/role-based-access-control/permissions-reference#agent-id-administrator)

## HTTP request

```http
GET /servicePrincipals/microsoft.graph.agentIdentity
```

## Optional query parameters

This method supports the `$count`, `$expand`, `$filter`, `$orderby`, `$search`, `$select`, and `$top`[OData query parameters](/en-us/graph/query-parameters) to help customize the response. The default and maximum page size is 100 agent identity objects. Some queries are supported only when you use the **ConsistencyLevel** header set to `eventual` and `$count`. For more information, see [Advanced query capabilities on directory objects](/en-us/graph/aad-advanced-queries).

Use `$filter` (`eq`) on **hasClientIdMetadataDocument** to list CIMD-backed agent identities, or on **clientIdMetadataDocumentUrl** to find an identity by its CIMD URL. Both filters require `$count=true` and the **ConsistencyLevel** header set to `eventual`. Use the canonical URL returned by the service when filtering by **clientIdMetadataDocumentUrl**.

Filtering on **instanceMode** with `$filter` (`eq`) requires the `ConsistencyLevel: eventual` header and `$count=true`.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| ConsistencyLevel | eventual. This header and `$count` are required when using `$search`, or in specific usage of `$filter`. For more information about the use of **ConsistencyLevel** and `$count`, see [Advanced query capabilities on directory objects](/en-us/graph/aad-advanced-queries). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and collection of [agentIdentity](resources/agentidentity) objects in the response body.

## Examples

### Example 1: List agent identities

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/servicePrincipals/microsoft.graph.agentIdentity?$select=id,displayName,createdDateTime,createdByAppId,agentIdentityBlueprintId,accountEnabled,disabledByMicrosoftStatus,servicePrincipalType,tags,lifecyclePolicyComplianceState,lifecyclePolicyComplianceStateReason,lifecyclePolicyComplianceStateLastModifiedDateTime,lifecyclePolicyNonComplianceDisablementDateTime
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
      "id": "1b7313c4-05d0-4a08-88e3-7b76c003a0a2",
      "displayName": "My Agent Identity",
      "instanceMode": "multiInstance",
      "createdDateTime": "2019-09-17T19:10:35.2742618Z",
      "createdByAppId": "00001111-aaaa-2222-bbbb-3333cccc4444",
      "agentIdentityBlueprintId": "00001111-aaaa-2222-bbbb-3333cccc4444",
      "accountEnabled": true,
      "disabledByMicrosoftStatus": null,
      "lifecyclePolicyComplianceState": "warning",
      "lifecyclePolicyComplianceStateReason": "Approaching policy renewal deadline",
      "lifecyclePolicyComplianceStateLastModifiedDateTime": "2026-04-01T10:30:00Z",
      "lifecyclePolicyNonComplianceDisablementDateTime": null,
      "servicePrincipalType": "ServiceIdentity",
      "tags": []
    }
  ]
}
```

### Example 2: List single-instance agent identities

#### Request

```http
GET https://graph.microsoft.com/beta/servicePrincipals/microsoft.graph.agentIdentity?$filter=instanceMode eq 'singleInstance'&$count=true&$select=id,displayName,instanceMode
ConsistencyLevel: eventual
```

#### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.count": 1,
  "value": [
    {
      "id": "59e617e5-e447-4adc-8b88-00af644d7c92",
      "displayName": "Contoso Single-Instance Agent",
      "instanceMode": "singleInstance"
    }
  ]
}
```

### Example 3: List CIMD-backed agent identities

#### Request

```http
GET https://graph.microsoft.com/beta/servicePrincipals/microsoft.graph.agentIdentity?$filter=hasClientIdMetadataDocument eq true&$select=id,clientIdMetadataDocumentUrl,hasClientIdMetadataDocument&$count=true
ConsistencyLevel: eventual
```

#### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.count": 1,
  "value": [
    {
      "id": "11111111-2222-3333-4444-555555555555",
      "clientIdMetadataDocumentUrl": "https://client.contoso.com/oauth/client-metadata.json",
      "hasClientIdMetadataDocument": true
    }
  ]
}
```

### Example 4: Find an agent identity by its CIMD URL

#### Request

```http
GET https://graph.microsoft.com/beta/servicePrincipals/microsoft.graph.agentIdentity?$filter=clientIdMetadataDocumentUrl eq 'https://client.contoso.com/oauth/client-metadata.json'&$select=id,clientIdMetadataDocumentUrl,hasClientIdMetadataDocument&$count=true
ConsistencyLevel: eventual
```

#### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.count": 1,
  "value": [
    {
      "id": "11111111-2222-3333-4444-555555555555",
      "clientIdMetadataDocumentUrl": "https://client.contoso.com/oauth/client-metadata.json",
      "hasClientIdMetadataDocument": true
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/agentidentity-list?view=graph-rest-1.0&accept=text/markdown)

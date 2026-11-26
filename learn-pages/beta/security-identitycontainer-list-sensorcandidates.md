---
ms.date: 2025-07-13T00:00:00.0000000Z
updated_at: 2026-08-26T00:36:00.0000000Z
git_commit_id: e6ab4c5dcebc245df6602f42b45c3413c5a5f91d
---

# List sensorCandidate objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [sensorCandidate](resources/security-sensorcandidate) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | SecurityIdentitiesSensors.Read.All | SecurityIdentitiesSensors.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | SecurityIdentitiesSensors.Read.All | SecurityIdentitiesSensors.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned the *Security Administrator*[Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role with supported permissions created through the Microsoft Defender XDR Unified Role-Based Access Control (RBAC).

## HTTP request

```http
GET /security/identities/sensorCandidates
```

## Optional query parameters

This method supports the `$filter`(filter by senseClientVersion) and `$count` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [sensorCandidate](resources/security-sensorcandidate) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/security/identities/sensorCandidates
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
      "@odata.type": "#microsoft.graph.security.sensorCandidate",
      "id": "c0633ebb-8cfb-f17a-0b9e-83aa661f53a3",
      "computerDnsName": "win-11.def.defensor.local",
      "senseClientVersion": "10.8780.27711.1000",
      "lastSeenDateTime": "2024-10-29T19:55:10.9452778Z",
      "domainName": "def.defensor.local",
      "sensorTypes": ["domainController", "adfs"]
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/security-identitycontainer-list-sensorcandidates?view=graph-rest-1.0&accept=text/markdown)

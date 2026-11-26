---
ms.date: 2025-05-07T00:00:00.0000000Z
updated_at: 2026-03-19T00:37:00.0000000Z
git_commit_id: 73bf211ffd3664cf871200461c72c04c292cf3a0
---

# List incidentTasks - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get incident tasks that Microsoft Defender Experts for XDR identified for remediation.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Security Reader
- Global Reader
- Security Operator
- Security Administrator

## HTTP request

```http
GET /security/incidentTasks
```

## Optional query parameters

This method supports these OData query parameters to customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

| Parameter | Type | Description |
| --- | --- | --- |
| $filter | string | Filter results by property values. Supported properties: **incidentId** (`eq`), **status** (`eq`), **type** (`eq`), **lastUpdateDateTime** (`eq`), **createdDateTime** (`eq`), **actionType** (`eq`). |
| $orderby | string | Sort results by property values. Supported property: **lastUpdateDateTime**. |
| $top | integer | Set the page size of results. The default page size is 500 results and the maximum is 500 results. |
| $select | string | Choose specific properties to include in results. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [security-incidentTask](resources/security-incidenttask) objects in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/security/incidentTasks
```

---

### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "collection(#microsoft.graph.security.incidentTask)",
  "value": [
    {
      "@odata.type": "#microsoft.graph.security.incidentTask",
      "id": "213213",
      "incident": {
        "@odata.type": "#microsoft.graph.security.incident",
        "id": "123"
      },
      "status": "open",
      "source": "defenderExpertsXDR",
      "displayName": "Isolate device testmachine20",
      "description": "This action will isolate device testmachine20 from the network.",
      "createdDateTime": "2023-06-26T19:07:39.7433333Z",
      "createdByDisplayName": "Defender Experts",
      "lastModifiedDateTime": "2023-06-27T10:49:33.98Z",
      "lastModifiedByDisplayName": "bealfasi",
      "actionType": "isolateDevice",
      "actionStatus": "notStarted",
      "responseAction": {
        "@odata.type": "#microsoft.graph.security.isolateDeviceResponseAction",
        "isolationType": "full",
        "identifierValue": "02851525-dc00-438b-83f5-3b2947bf4a48"
      }
    }
  ]
}
```
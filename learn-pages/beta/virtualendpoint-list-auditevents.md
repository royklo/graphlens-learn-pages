---
ms.date: 2024-06-03T00:00:00.0000000Z
updated_at: 2026-05-12T23:36:00.0000000Z
git_commit_id: 52fb07ddd31235d674ba39d3edd2a2dd0f4dde8c
---

# List auditEvents - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List all the [cloudPcAuditEvent](resources/cloudpcauditevent) objects for the tenant.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.Read.All | CloudPC.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.Read.All | CloudPC.ReadWrite.All |

## HTTP request

```http
GET /deviceManagement/virtualEndpoint/auditEvents
```

## Optional query parameters

This method supports `$skiptoken`, `$top` and `$filter` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [cloudPcAuditEvent](resources/cloudpcauditevent) objects in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/auditEvents
```

---

### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.cloudPcAuditEvent",
      "id": "250473f5-029f-4037-813d-ba4768201d61",
      "displayName": "Delete OnPremisesConnection",
      "componentName": "CloudPcOnPremisesConnectionsController",
      "activity": null,
      "activityDateTime": "2021-02-14T13:10:51.814636+08:00",
      "activityType": "Delete CloudPcOnPremisesConnection",
      "activityOperationType": "Delete",
      "activityResult": "Success",
      "correlationId": "a5c71cc6-2271-4d5c-9bfe-d94781e83fe6",
      "category": "Cloud PC",
      "actor": {
        "@odata.type": "microsoft.graph.cloudPcAuditActor",
        "type": "application",
        "userPermissions": [],
        "applicationId": "69cc3193-b6c4-4172-98e5-ed0f38ab3ff8",
        "applicationDisplayName": "Cloud PC Ibiza",
        "userPrincipalName": null,
        "servicePrincipalName": null,
        "ipAddress": null,
        "userId": "ccaf0214-2d5c-4c72-b23f-191ff2c87313",
        "userRoleScopeTags": [
          {
            "@odata.type": "microsoft.graph.cloudPcUserRoleScopeTagInfo",
            "displayName": "Europe",
            "roleScopeTagId": "8ad48104-cb5c-497c-b144-6fc9927354ab"
          }
        ],
        "remoteTenantId": "33c73c76-bf5d-45ba-ab4f-ee49c9a9be76",
        "remoteUserId": "ccaf0214-2d5c-4c72-b23f-191ff2c87313"
      },
      "resources": [
        {
          "@odata.type": "microsoft.graph.cloudPcAuditResource",
          "displayName": "ecmadao-test-azureconnection-1",
          "modifiedProperties": [
            {
              "@odata.type": "microsoft.graph.cloudPcAuditProperty",
              "displayName": "AdDomainUsername",
              "oldValue": "12312",
              "newValue": "new-adDomainUsername"
            }
          ],
          "resourceType": "CloudPcOnPremisesConnection",
          "resourceId": "a7508af8-d334-41ba-83a7-26cc88959724"
        }
      ]
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/virtualendpoint-list-auditevents?view=graph-rest-1.0&accept=text/markdown)

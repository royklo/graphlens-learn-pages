---
ms.date: 2024-07-22T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 41a8240c9e82349a6a695509e5b5cfd74e2a7fa5
---

# List permissionGrantPreApprovalPolicies - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve the list of permissionGrantPreApprovalPolicy objects in the tenant.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Policy.Read.PermissionGrant | Policy.ReadWrite.PermissionGrant |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Policy.Read.PermissionGrant | Policy.ReadWrite.PermissionGrant |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Application Administrator
- Cloud Application Administrator

## HTTP request

```http
GET /policies/permissionGrantPreApprovalPolicies
```

## Optional query parameters

This method doesn't support the OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [permissionGrantPreApprovalPolicy](resources/permissiongrantpreapprovalpolicy) objects in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/policies/permissionGrantPreApprovalPolicies
```

---

### Response

> 
> **Note:** The response object shown here might be shortened for readability.

In the following example:

- Policy ID `71ba13dc-5947-4e59-bcc5-0ad5c339a853` has the following settings:

    - The condition for the `chat`resource type:
        - Indicates that all chats regardless of sensitivity labels are in scope
        - Specifies that all application permissions for all APIs are preapproved
    - The condition for the `group`resource type:
        - Specifies two sensitivity labels that are in scope
        - Specifies **two** application permissions for the `00000003-0000-0000-c000-000000000000` resource app are preapproved
- Policy ID `bd4b701c-a54e-42b8-9f56-e4b4b229be3b` has the following settings:

    - The condition for the `group`resource type:
        - Indicates that all groups regardless of sensitivity labels are in scope
        - Specifies that **all** application permissions for the `00000003-0000-0000-c000-000000000000` resource app are preapproved

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#policies/permissionGrantPreApprovalPolicies",
    "value": [
        {
            "id": "71ba13dc-5947-4e59-bcc5-0ad5c339a853",
            "deletedDateTime": null,
            "conditions": [
                      {
                  "scopeType": "chat",
                  "sensitivityLabels": {
                      "@odata.type": "#microsoft.graph.allScopeSensitivityLabels",
                      "labelKind": "all"
                  },
                  "permissions": {
                      "@odata.type": "#microsoft.graph.allPreApprovedPermissions",
                      "permissionKind": "all",
                      "permissionType": "application"
                  }
              },
              {
                  "scopeType": "group",
                  "scopeSensitivityLabels": {
                      "@odata.type": "microsoft.graph.enumeratedScopeSensitivityLabels",
                      "labelKind": "enumerated",
                      "sensitivityLabels": [
                          "d9c43deb-f3e1-4422-9fd6-ccf22a3206b8",
                          "c99dade2-aa54-4890-ac1c-a146fa26bd1e"
                      ]
                  },
                  "permissions": {
                      "@odata.type": "#microsoft.graph.enumeratedPreApprovedPermissions",
                      "permissionKind": "enumerated",
                      "permissionType": "application",
                      "resourceApplicationId": "00000003-0000-0000-c000-000000000000",
                      "permissionIds": [
                          "134483aa-3dda-4d65-ac91-b8dda1417875",
                          "9d33613d-f855-483b-bca7-ea63ac9f5485"
                      ]
                  }
              }
            ]
        },
        {
            "id": "bd4b701c-a54e-42b8-9f56-e4b4b229be3b",
            "deletedDateTime": null,
            "conditions": [
                {
                    "scopeType": "group",
                    "sensitivityLabels": {
                        "@odata.type": "#microsoft.graph.allScopeSensitivityLabels",
                        "labelKind": "all"
                    },
                    "permissions": {
                        "@odata.type": "#microsoft.graph.allPermissionsOnResourceApp",
                        "permissionKind": "allPermissionsOnResourceApp",
                        "permissionType": "application",
                        "resourceApplicationId": "00000003-0000-0000-c000-000000000000"
                    }
                }
            ]
        }
    ]
}
```
---
ms.date: 2024-09-18T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# List openShifts - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

List [openShift](resources/openshift) objects in a team.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Schedule.Read.All | Schedule.ReadWrite.All, Group.Read.All, Group.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Schedule.Read.All | Schedule.ReadWrite.All |

> 
> **Note**: This API supports admin permissions. Users with admin roles can access groups that they are not a member of.

## HTTP request

```http
GET /teams/{id}/schedule/openShifts
```

## Optional query parameters

This method supports some of the OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| MS-APP-ACTS-AS (deprecated) | A user ID (GUID). Required only if the authorization token is an application token; otherwise, optional. The `MS-APP-ACTS-AS` header is deprecated and no longer required with application tokens. |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and all [openShift](resources/openshift) objects in the team in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/teams/{id}/schedule/openShifts
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "value": [
        {
           "id": "OPNSHFT_d8da84aa-0138-45f9-9ac7-5d06712211d3",
            "createdDateTime": "2024-11-08T22:11:18.091Z",
            "lastModifiedDateTime": "2024-11-08T22:11:18.091Z",
            "schedulingGroupId": "TAG_4ab7d329-1f7e-4eaf-ba93-63f1ff3f3c4a",
            "isStagedForDeletion": false,
            "draftOpenShift": null,
            "lastModifiedBy": {
                "application": null,
                "device": null,
                "user": {
                    "id": "366c0b19-49b1-41b5-a03f-9f3887bd0ed8",
                    "displayName": "John Doe",
                    "userIdentityType": "aadUser",
                    "tenantId": null
                }
            },
            "sharedOpenShift": {
                "displayName": null,
                "startDateTime": "2024-11-04T20:00:00Z",
                "endDateTime": "2024-11-04T21:00:00Z",
                "theme": "blue",
                "notes": null,
                "openSlotCount": 1,
                "activities": []
            },
            "schedulingGroupInfo": {
                "displayName": "",
                "schedulingGroupId": "TAG_4ab7d329-1f7e-4eaf-ba93-63f1ff3f3c4a",
                "code": null
            }
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/openshift-list?view=graph-rest-beta&accept=text/markdown)

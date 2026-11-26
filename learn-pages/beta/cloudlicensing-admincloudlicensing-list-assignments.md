---
ms.date: 2025-07-18T00:00:00.0000000Z
updated_at: 2026-11-03T00:35:00.0000000Z
git_commit_id: 1cb2961f010f8d6421ced4678dfa8ca9a61840e2
---

# List assignments - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.cloudLicensing

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of license [assignment](resources/cloudlicensing-assignment) objects within an organization.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

Permissions to get a list of **assignments** for an admin:

```http
GET /admin/cloudLicensing/assignments
```

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudLicensing.Read | CloudLicensing.Read.All, Directory.Read.All, Directory.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudLicensing.Read.All | Directory.Read.All, Directory.ReadWrite.All |

Permissions to get a list of **assignments** for a user:

```http
GET /users/{userId}/cloudLicensing/assignments
```

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudLicensing.Read | CloudLicensing.Read.All, User-CloudLicensing.Read.All, User.Read.All, User.ReadWrite.All, Directory.Read.All, Directory.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudLicensing.Read.All | User-CloudLicensing.Read.All, User.Read.All, User.ReadWrite.All, Directory.Read.All, Directory.ReadWrite.All |

Permissions to get a list of **assignments** for a group:

```http
GET /groups/{groupId}/cloudLicensing/assignments
```

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudLicensing.Read | CloudLicensing.Read.All, Group-CloudLicensing.Read.All, Group.Read.All, Group.ReadWrite.All, Directory.Read.All, Directory.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudLicensing.Read.All | Group-CloudLicensing.Read.All, Group.Read.All, Group.ReadWrite.All, Directory.Read.All, Directory.ReadWrite.All |

## HTTP request

```http
GET /admin/cloudLicensing/assignments
GET /users/{userId}/cloudLicensing/assignments
GET /groups/{groupId}/cloudLicensing/assignments
```

## Optional query parameters

This method supports the `$select`, `$top`, `$expand`, and `$filter` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.cloudLicensing.assignment](resources/cloudlicensing-assignment) objects in the response body.

## Examples

### Example 1: Get assignments

The following example shows how to get a list of [assignment](resources/cloudlicensing-assignment) objects.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/admin/cloudLicensing/assignments
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.cloudLicensing.assignment",
      "id": "405ee855-dd74-f695-8d7e-be35a6788fe8",
      "disabledServicePlanIds": [
        "5e62787c-c316-451f-b873-1d05acd4d12c"
      ]
    }
  ]
}
```

### Example 2: Get assignments with their allotments

The following example shows how to get a list of [assignment](resources/cloudlicensing-assignment) objects with their allotments using the `expand` query parameter.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/admin/cloudLicensing/assignments?$expand=assignedTo,allotment
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.cloudLicensing.assignment",
      "id": "405ee855-dd74-f695-8d7e-be35a6788fe8",
      "disabledServicePlanIds": [
        "5e62787c-c316-451f-b873-1d05acd4d12c"
      ],
      "assignedTo": {
        "@odata.type": "#microsoft.graph.user",
        "id": "a6c034b8-621b-dee3-6abb-52cbce801fe9",
        "displayName": "Steve Fred",
        "userPrincipalName": "stevefred@contoso.com"
      },
      "allotment": {
        "@odata.type": "#microsoft.graph.cloudLicensing.allotment",
        "id": "fde42873-30b6-436b-b361-21af5a6b84ae",
        "allottedUnits": 100,
        "assignableTo": "user,group",
        "consumedUnits": 84,
        "services": [
          {
            "@odata.type": "#microsoft.graph.cloudLicensing.service",
            "assignableTo": "user,group",
            "planId": "f4f2f6de-6830-442b-a433-e92249faebe2",
            "planName": "TeamsEss"
          }
        ],
        "skuId": "f245ecc8-75af-4f8e-b61f-27d8114de5f3",
        "skuPartNumber": "Teams_Ess"
      }
    }
  ]
}
```

### Example 3: Get assignments filtered by skuId

The following example shows how to get a list of [assignment](resources/cloudlicensing-assignment) objects filtered by the **skuId** property.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/admin/cloudLicensing/assignments?$expand=allotment($filter=skuId in (639dec6b-bb19-468b-871c-c5c441c4b0cb, a403ebcc-fae0-4ca2-8c8c-7a907fd6c235))
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.cloudLicensing.assignment",
      "id": "405ee855-dd74-f695-8d7e-be35a6788fe8",
      "disabledServicePlanIds": [
        "5e62787c-c316-451f-b873-1d05acd4d12c"
      ],
      "allotment": {
        "@odata.type": "#microsoft.graph.cloudLicensing.allotment",
        "id": "551f1755-0184-9e51-0bc7-f32bae5a1afb",
        "allottedUnits": 250,
        "assignableTo": "user,group",
        "consumedUnits": 224,
        "services": [
          {
            "@odata.type": "microsoft.graph.cloudLicensing.service",
            "assignableTo": "user,group",
            "planId": "9aaf7827-d63c-4b61-89c3-182f06f82e5c",
            "planName": "EXCHANGE_S_STANDARD"
          },
          {
            "@odata.type": "microsoft.graph.cloudLicensing.service",
            "assignableTo": "none",
            "planId": "6f23d6a9-adbf-481c-8538-b4c095654487",
            "planName": "M365_LIGHTHOUSE_CUSTOMER_PLAN1"
          },
          {
            "@odata.type": "microsoft.graph.cloudLicensing.service",
            "assignableTo": "none",
            "planId": "882e1d05-acd1-4ccb-8708-6ee03664b117",
            "planName": "INTUNE_O365"
          },
          {
            "@odata.type": "microsoft.graph.cloudLicensing.service",
            "assignableTo": "user,group",
            "planId": "5e62787c-c316-451f-b873-1d05acd4d12c",
            "planName": "BPOS_S_TODO_1"
          }
        ],
        "skuId": "a403ebcc-fae0-4ca2-8c8c-7a907fd6c235",
        "skuPartNumber": "EXCHANGESTANDARD"
      }
    }
  ]
}
```
---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 41a8240c9e82349a6a695509e5b5cfd74e2a7fa5
---

# Get shift - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve the properties and relationships of a [shift](resources/shift) object by ID.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Group.Read.All | Schedule.ReadWrite.All, Group.ReadWrite.All, Schedule.Read.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Schedule.Read.All | Schedule.ReadWrite.All |

## HTTP request

```http
GET /teams/{teamId}/schedule/shifts/{shiftId}
```

## Optional query parameters

This method doesn't support OData query parameters to customize the response.

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| MS-APP-ACTS-AS (deprecated) | A user ID (GUID). Required only if the authorization token is an application token; otherwise, optional. The `MS-APP-ACTS-AS` header is deprecated and no longer required with application tokens. |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [shift](resources/shift) object in the response body.

## Example

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/teams/{teamId}/schedule/shifts/{shiftId}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{"id": "SHFT_ca485cdd-a42c-4b93-9e6a-6fa54fd45fe1","createdDateTime": "2019-06-06T20:15:38.9Z","lastModifiedDateTime": "2019-11-18T01:12:08.318Z","schedulingGroupId": "TAG_d18fd675-3ac8-41b2-8038-d17fdac8b0d3","userId": "a7b0c8c4-3f5c-492f-ab13-40f0e0f0ffa8","draftShift": null,"lastModifiedBy": {	"application": null,	"device": null,	"conversation": null,	"user": {		"id": "1c717a55-febd-4850-b5f6-101f3a29972c",		"displayName": "Sumanth Lingom"	}}
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/shift-get?view=graph-rest-1.0&accept=text/markdown)

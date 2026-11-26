---
ms.date: 2025-12-10T00:00:00.0000000Z
updated_at: 2026-10-03T00:46:00.0000000Z
git_commit_id: fbe7ee229c390fedd2a2a1245b40b21221796c71
---

# Update workHoursAndLocationsSetting - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a user's [workHoursAndLocationsSetting](resources/workhoursandlocationssetting).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Calendars.ReadWrite | MailboxSettings.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

> 
> **Note:** Application permissions are supported only when using the `/users/{id}` endpoint.

## HTTP request

```http
PATCH /me/settings/workHoursAndLocations
```

Note

Calling the `/me` endpoint requires a signed-in user and therefore a delegated permission. Application permissions aren't supported when using the `/me` endpoint.

When using delegated permissions with the `/users/{id}` endpoint, the ID must be the signed-in user's ID.

```http
PATCH /users/{id | userPrincipalName}/settings/workHoursAndLocations
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| maxSharedWorkLocationDetails | [maxWorkLocationDetails](resources/workhoursandlocationssetting#maxworklocationdetails-values) | Controls the level of work location details that can be shared with colleagues. Supports a subset of the values of **maxSharedWorkLocationDetails**. The possible values are: `none`, `approximate`, `specific`. |

## Response

If successful, this method returns a `200 OK` response code and an updated [workHoursAndLocationsSetting](resources/workhoursandlocationssetting) object in the response body.

## Examples

### Request

The following example shows a request to update the maximum level of work location details that can be shared.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/me/settings/workHoursAndLocations
Content-Type: application/json

{
  "maxSharedWorkLocationDetails": "approximate"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#users('12345678-1234-1234-1234-123456789012')/settings/workHoursAndLocations/$entity",
  "maxSharedWorkLocationDetails": "approximate"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/workhoursandlocationssetting-update?view=graph-rest-1.0&accept=text/markdown)

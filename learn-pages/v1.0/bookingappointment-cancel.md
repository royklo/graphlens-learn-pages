---
ms.date: 2024-08-13T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# bookingAppointment: cancel - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Cancel the specified [bookingAppointment](resources/bookingappointment) in the specified [bookingBusiness](resources/bookingbusiness) and send a message to the involved customer and staff members.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | BookingsAppointment.ReadWrite.All | Bookings.Manage.All, Bookings.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Bookings.ReadWrite.All | Bookings.Manage.All |

## HTTP request

```http
POST /solutions/bookingBusinesses/{id}/appointments/{id}/cancel
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, provide a JSON object with the following parameter.

| Parameter | Type | Description |
| --- | --- | --- |
| cancellationMessage | String | A message to acknowledge with the customer that the **appointment** has been cancelled. |

## Response

If successful, this method returns a `204 No Content` response code. It doesn't return anything in the response body.

If you attempt to cancel an **appointment** that doesn't exist, this method returns `HTTP 404 Not Found`.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/solutions/bookingBusinesses/Contosolunchdelivery@contoso.com/appointments/AAMkADKoAAA=/cancel
Content-type: application/json

{
  "cancellationMessage": "Your appointment has been successfully cancelled. Please call us again."
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/bookingappointment-cancel?view=graph-rest-beta&accept=text/markdown)

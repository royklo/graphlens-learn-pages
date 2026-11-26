---
ms.date: 2024-08-02T00:00:00.0000000Z
updated_at: 2026-06-06T00:39:00.0000000Z
git_commit_id: 079340ab74ca3ef01af41b529b67f9840cfdf402
---

# Update bookingbusiness - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [bookingBusiness](resources/bookingbusiness) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Bookings.ReadWrite.All | Bookings.Manage.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Bookings.ReadWrite.All | Bookings.Manage.All |

## HTTP request

```http
PATCH /solutions/bookingbusinesses/{id}
```

## Optional request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, supply the values for relevant fields that should be updated. Existing properties that aren't included in the request body maintains their previous values or are recalculated based on changes to other property values. For best performance, you shouldn't include existing values that haven't changed.

| Property | Type | Description |
| --- | --- | --- |
| address | [physicalAddress](resources/physicaladdress) | The street address of the business. |
| businessHours | [bookingWorkHours](resources/bookingworkhours) collection | The hours of operation for the business. |
| businessType | String | The type of business. |
| defaultCurrencyIso | String | The code for the currency that the business operates in on Microsoft Bookings. |
| displayName | String | A name for the business that interfaces with customers. |
| email | String | The email address for the business. |
| languageTag | String | The language of the self service booking page. |
| phone | String | The telephone number for the business. |
| schedulingPolicy | [bookingSchedulingPolicy](resources/bookingschedulingpolicy) | Specifies how bookings can be created for this business. |
| webSiteUrl | String | The URL of the business web site. |

## Response

If successful, this method returns a `204, No Content` response code. It doesn't return anything in the response body.

## Example

### Request

The following example updates the business email address and scheduling policy, to change the business default booking time slot to an hour, and advance booking up to 30 days.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/solutions/bookingbusinesses/fabrikam@contoso.com
Content-type: application/json

{
  "email": "admin@fabrikam.com",
  "schedulingPolicy": {
      "timeSlotInterval": "PT60M",
      "minimumLeadTime": "P1D",
      "maximumAdvance": "P30D",
      "sendConfirmationsToOwner": true,
      "allowStaffSelection": true
  }
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/bookingbusiness-update?view=graph-rest-1.0&accept=text/markdown)

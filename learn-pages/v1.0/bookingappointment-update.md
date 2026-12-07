---
ms.date: 2024-07-30T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 41a8240c9e82349a6a695509e5b5cfd74e2a7fa5
---

# Update bookingAppointment - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Update the properties of a [bookingAppointment](resources/bookingappointment) object in the specified [bookingBusiness](resources/bookingbusiness).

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
| Application | BookingsAppointment.ReadWrite.All | Bookings.Manage.All, Bookings.Read.All, Bookings.ReadWrite.All |

Note

If you create a custom app using application permissions, you must follow the [Business rules validation](/en-us/graph/bookingsbusiness-business-rules).

## HTTP request

```http
PATCH /solutions/bookingBusinesses/{id}/appointments/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {code}. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| customerEmailAddress | String | The SMTP address of the [bookingCustomer](resources/bookingcustomer) who books the appointment. |
| customerName | String | The customer's name. |
| customerNotes | String | Notes from the customer associated with this appointment. You can get the value only when you read this **bookingAppointment** by its ID. You can set this property only when you initially create an appointment with a new customer. |
| customerPhone | String | The customer's phone number. |
| customers | [bookingCustomerInformation](resources/bookingcustomerinformation) collection | It lists down the customer properties for an appointment. An appointment contains a list of customer information and each unit indicates the properties of a customer who is part of that appointment. Optional. |
| customerTimeZone | String | The time zone of the customer. For a list of possible values, see [dateTimeTimeZone](resources/datetimetimezone). |
| duration | Duration | The length of the appointment, denoted in [ISO8601](https://www.iso.org/iso-8601-date-and-time-format.html) format. |
| end | [dateTimeTimeZone](resources/datetimetimezone) | The date, time, and time zone that the appointment ends. |
| invoiceStatus | string | The status of the invoice. The possible values are: `draft`, `reviewing`, `open`, `canceled`, `paid`, and `corrective`. |
| isCustomerAllowedToManageBooking | Boolean | Indicates that the customer can manage bookings created by the staff. The default value is `false`. |
| filledAttendeesCount | Int32 | The current number of customers in the appointment. Required. |
| isLocationOnline | Boolean | `True` indicates that the appointment is held online. The default value is `false`. |
| maximumAttendeesCount | Int32 | The maximum number of customers allowed in the appointment. Required. |
| optOutOfCustomerEmail | Boolean | `True` indicates that the [bookingCustomer](resources/bookingcustomer) for this appointment doesn't wish to receive a confirmation for this appointment. |
| postBuffer | Duration | The amount of time to reserve after the appointment ends, for cleaning up, as an example. The value is expressed in [ISO8601](https://www.iso.org/iso-8601-date-and-time-format.html) format. |
| preBuffer | Duration | The amount of time to reserve before the appointment begins, for preparation, as an example. The value is expressed in [ISO8601](https://www.iso.org/iso-8601-date-and-time-format.html) format. |
| price | Double | The regular price for an appointment for the specified [bookingService](resources/bookingservice). |
| priceType | bookingPriceType | A setting to provide flexibility for the pricing structure of services. The possible values are: `undefined`, `fixedPrice`, `startingAt`, `hourly`, `free`, `priceVaries`, `callUs`, `notSet`, `unknownFutureValue`. |
| reminders | [bookingReminder](resources/bookingreminder) collection | The collection of customer reminders sent for this appointment. The value of this property is available only when reading this **bookingAppointment** by its ID. |
| selfServiceAppointmentId | String | Another tracking ID for the appointment, if the appointment was created directly by the customer on the scheduling page, as opposed to by a staff member on behalf of the customer. |
| serviceId | String | The ID of the [bookingService](resources/bookingservice) associated with this appointment. |
| serviceLocation | [location](resources/location) | The location where the service is delivered. |
| serviceName | String | The name of the **bookingService** associated with this appointment.This property is optional when creating a new appointment. If not specified, it's computed from the service associated with the appointment by the **serviceId** property. |
| serviceNotes | String | Notes from a [bookingStaffMember](resources/bookingstaffmember). The value of this property is available only when reading this **bookingAppointment** by its ID. |
| smsNotificationsEnabled | Boolean | `True` indicates that SMS notifications are sent to the customers for the appointment. The default value is `false`. |
| staffMemberIds | String collection | The ID of each [bookingStaffMember](resources/bookingstaffmember) who is scheduled in this appointment. |
| start | [dateTimeTimeZone](resources/datetimetimezone) | The date, time, and time zone when the appointment begins. |

Note

If the maximum number of customers (**maximumAttedeesCount**) allowed in the [service](resources/bookingservice) is greater than 1:

- Make sure that the customers exist in the Booking Calendar. If they don’t, create using the [Create bookingCustomer](bookingbusiness-post-customers) operation.
- Pass valid customer IDs when you create or update the appointment. If the customer ID is invalid, that customer won't be included in the appointment object.

## Response

If successful, this method returns a `204 No Content` response code. It doesn't return anything in the response body.

## Examples

### Example 1: Change the date of service

#### Request

The following example changes the date of service by a day.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/solutions/bookingBusinesses/Contosolunchdelivery@contoso.com/appointments/AAMkADKnAAA=
Content-type: application/json

{
    "@odata.type":"#microsoft.graph.bookingAppointment",
    "end":{
        "@odata.type":"#microsoft.graph.dateTimeTimeZone",
        "dateTime":"2018-05-06T12:30:00.0000000+00:00",
        "timeZone":"UTC"
    },
    "start":{
        "@odata.type":"#microsoft.graph.dateTimeTimeZone",
        "dateTime":"2018-05-06T12:00:00.0000000+00:00",
        "timeZone":"UTC"
    }
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 2: Update the customers for an appointment

The following example updates the customers array for a multi-customer appointment. The **customers** property is a full replacement array — include all customers that should be part of the appointment, not just the new ones.

Note

- Each object in the **customers** array must include `@odata.type` set to `#microsoft.graph.bookingCustomerInformation`. Omitting this property causes the request to fail.
- Include customer details such as **name**, **emailAddress**, and **phone** for each entry. The API doesn't automatically populate these fields from the **customerId** — if omitted, they will be blank on the appointment.
- The **customerId** must reference a valid [bookingCustomer](resources/bookingcustomer) that exists in the Booking Calendar. If it doesn't exist, create one using the [Create bookingCustomer](bookingbusiness-post-customers) operation.
- The associated [bookingService](resources/bookingservice) must have **maximumAttendeesCount** greater than 1 to support multiple customers.

#### Request

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/solutions/bookingBusinesses/Contosolunchdelivery@contoso.com/appointments/AAMkADKoAAA=
Content-type: application/json

{
    "@odata.type":"#microsoft.graph.bookingAppointment",
    "customers": [
        {
            "@odata.type": "#microsoft.graph.bookingCustomerInformation",
            "customerId": "cd56bb19-c348-42c6-af5c-09818c87fb8c",
            "name": "John Doe",
            "emailAddress": "john.doe@example.com",
            "phone": "313-555-5555"
        },
        {
            "@odata.type": "#microsoft.graph.bookingCustomerInformation",
            "customerId": "72f148fa-9a86-4c59-b277-f5089d9ea0e7",
            "name": "Jane Smith",
            "emailAddress": "jane.smith@example.com",
            "phone": "248-555-5678"
        }
    ]
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/bookingappointment-update?view=graph-rest-beta&accept=text/markdown)

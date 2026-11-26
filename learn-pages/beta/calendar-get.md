---
ms.date: 2024-06-22T00:00:00.0000000Z
updated_at: 2026-11-20T00:41:00.0000000Z
git_commit_id: 10687a2461d85c87f00ea65b2a7d7385d3176800
---

# Get calendar - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the properties and relationships of a [calendar](resources/calendar) object. The calendar can be one for a [user](resources/user), or the default calendar of a Microsoft 365 [group](resources/group).

There are two scenarios where an app can get another user's calendar:

- If the app has application permissions, or,
- If the app has the appropriate delegated permissions from one user, and another user has shared a calendar with that user, or, has given delegated access to that user. See [details and an example](/en-us/graph/outlook-get-shared-events-calendars).

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Depending on the type of calendar that the event is in and the permission type (delegated or application) requested, one of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Calendar | Delegated (work or school account) | Delegated (personal Microsoft account) | Application |
| --- | --- | --- | --- |
| user calendar | Calendars.ReadBasic, Calendars.Read, Calendars.ReadWrite | Calendars.ReadBasic, Calendars.Read, Calendars.ReadWrite | Calendars.ReadBasic, Calendars.Read, Calendars.ReadWrite |
| group calendar | Group.Read.All, Group.ReadWrite.All | Not supported. | Not supported. |

## HTTP request

A user's or group's default [calendar](resources/calendar).

```http
GET /me/calendar
GET /users/{id | userPrincipalName}/calendar
GET /groups/{id}/calendar
```

A user's [calendar](resources/calendar) in the default [calendarGroup](resources/calendargroup).

```http
GET /me/calendars/{id}
GET /users/{id | userPrincipalName}/calendars/{id}
```

A user's [calendar](resources/calendar) in a specific [calendarGroup](resources/calendargroup).

```http
GET /me/calendarGroups/{id}/calendars/{id}
GET /users/{id | userPrincipalName}/calendarGroups/{id}/calendars/{id}
```

## Optional query parameters

This method supports the [OData Query Parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and [calendar](resources/calendar) object in the response body.

## Examples

### Example 1: Get the default calendar

The following example shows how to get the signed-in user's default calendar.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/me/calendar
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#me/calendars/$entity",
    "@odata.id": "https://graph.microsoft.com/beta/users('ddfcd489-628b-40d7-b48b-57002df800e5@1717622f-1d94-4d0c-9d74-709fad664b77')/calendars('AAMkAGI2TGuLAAA=')",
    "id": "AAMkAGI2TGuLAAA=",
    "name": "Calendar",
    "color": "auto",
    "isDefaultCalendar": false,
    "changeKey": "nfZyf7VcrEKLNoU37KWlkQAAA0x0+w==",
    "calendarGroupId":null,
    "canShare":true,
    "canViewPrivateItems":true,
    "hexColor": "",
    "isShared":false,
    "isSharedWithMe":false,
    "canEdit":true,
    "allowedOnlineMeetingProviders": [
                "teamsForBusiness"
            ],
    "defaultOnlineMeetingProvider": "teamsForBusiness",
    "isTallyingResponses": true,
    "isRemovable": false,
    "owner":{
        "name":"Samantha Booth",
        "address":"samanthab@contoso.com"
    }
}

```

### Example 2: Retrieve the sharing level for a calendar

The following example shows how to get the effective event-information visibility for the current share recipient. The **sharingLevel** property doesn't represent edit or delegate rights.

#### Request

The following example shows a request.

```msgraph
GET https://graph.microsoft.com/beta/users/9f4d2a7b-8c31-4e56-a102-7b6c4d8e9f20/calendars/AAMkAGI2TGuLAAA=?%24select=id,name,sharingLevel
```

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#users('9f4d2a7b-8c31-4e56-a102-7b6c4d8e9f20')/calendars(id,name,sharingLevel)/$entity",
  "id": "AAMkAGI2TGuLAAA=",
  "name": "Calendar",
  "sharingLevel": "limited"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/calendar-get?view=graph-rest-1.0&accept=text/markdown)

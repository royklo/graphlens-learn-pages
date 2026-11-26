---
ms.date: 2024-10-18T00:00:00.0000000Z
updated_at: 2026-07-01T00:38:00.0000000Z
git_commit_id: a8a19854e5872945f1385fd288c1b1b8f6d17087
---

# Create virtualEventTownhall - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [virtualEventTownhall](resources/virtualeventtownhall) object in draft mode.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | VirtualEvent.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
POST /solutions/virtualEvents/townhalls
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |
| Accept-Language | [Acceptable human languages for the response](/en-us/concepts/search-concept-acceptlanguage-header.md). Required. |

## Request body

In the request body, supply a JSON representation of the supported derived types of [virtualEventTownhall](resources/virtualeventtownhall) object.

You can specify the following properties when you create a [virtualEventTownhall](resources/virtualeventtownhall).

| Property | Type | Description |
| --- | --- | --- |
| audience | [meetingAudience](resources/virtualeventtownhall#meetingaudience-values) | The audience to whom the town hall is visible. |
| capacity | Integer | Represents the expected number of attendees for virtual events. |
| coOrganizers | [communicationsUserIdentity](resources/communicationsuseridentity) collection | The identity information of coorganizers of the town hall. |
| description | [itemBody](resources/itembody) | A description of the town hall. |
| displayName | String | Display name of the town hall. |
| endDateTime | [dateTimeTimeZone](resources/datetimetimezone) | The date and time when the town hall ends. |
| invitedAttendees | [identity](resources/identity) collection | The identities of the attendees invited to the town hall. The supported identities are: [communicationsGuestIdentity](resources/communicationsguestidentity) and [communicationsUserIdentity](resources/communicationsuseridentity). |
| isInviteOnly | Boolean | Indicates whether the town hall is only open to invited people and groups within your organization. The **isInviteOnly** property can only be `true` if the value of the **audience** property is set to `organization`. |
| isRegistrationRequired | Boolean | Indicates if the attendees must complete the registration flow before they can attend. Inherited from [virtualEvent](resources/virtualevent). Optional. |
| settings | [virtualEventSettings](resources/virtualeventsettings) | The town hall settings. |
| startDateTime | [dateTimeTimeZone](resources/datetimetimezone) | The date and time when the town hall starts. |

## Response

If successful, this method returns a `201 Created` response code and a [virtualEventTownhall](resources/virtualeventtownhall) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/solutions/virtualEvents/townhalls
Content-Type: application/json
Accept-Language: en-US

{     
    "displayName": "The Impact of Tech on Our Lives",
    "description": {
      "contentType": "text",
      "content": "Discusses how technology has changed the way we communicate."
    },
    "startDateTime": {
      "dateTime": "2023-03-30T10:00:00", 
      "timeZone": "Pacific Standard Time" 
    },
    "endDateTime": {
      "dateTime": "2023-03-30T17:00:00", 
      "timeZone": "Pacific Standard Time" 
    },
    "audience": "organization",
    "coOrganizers": [
      { 
        "id": "7b7e1acd-a3e0-4533-8c1d-c1a4ca0b2e2b", 
        "tenantId": "77229959-e479-4a73-b6e0-ddac27be315c" 
      }
    ],
    "isRegistrationRequired": false,
    "settings": {
      "isAttendeeEmailNotificationEnabled": false
    },
    "capacity": 5000
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json
Accept-Language: en-US

{ 
    "id": "bce9a3ca-a310-48fa-baf3-1cedcd04bb3f@4aa05bcc-1cac-4a83-a9ae-0db84b88f4ba",
    "status": "draft",
    "displayName": "The Impact of Tech on Our Lives",
    "description": {
      "contentType": "text",
      "content": "Discusses how technology has changed the way we communicate."
    },
    "startDateTime": {
      "dateTime": "2023-03-30T10:00:00", 
      "timeZone": "Pacific Standard Time" 
    },
    "endDateTime": {
      "dateTime": "2023-03-30T17:00:00", 
      "timeZone": "Pacific Standard Time" 
    },
    "audience": "organization",
    "capacity": 5000,
    "createdBy": {
      "application": null,
      "device": null,
      "user": {
        "id": "b7ef013a-c73c-4ec7-8ccb-e56290f45f68",
        "displayName": "Diane Demoss",
        "tenantId": "77229959-e479-4a73-b6e0-ddac27be315c"
      }
    },
    "coOrganizers": [
      { 
        "id": "7b7e1acd-a3e0-4533-8c1d-c1a4ca0b2e2b", 
        "displayName": "Kenneth Brown", 
        "tenantId": "77229959-e479-4a73-b6e0-ddac27be315c" 
      }
    ],
    "invitedAttendees": [],
    "settings": {
      "isAttendeeEmailNotificationEnabled": false
    },
    "isRegistrationRequired": false,
    "isInviteOnly": false,
    "externalEventInformation": []
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/virtualeventsroot-post-townhalls?view=graph-rest-1.0&accept=text/markdown)

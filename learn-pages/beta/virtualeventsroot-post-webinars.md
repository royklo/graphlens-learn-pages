---
ms.date: 2024-10-18T00:00:00.0000000Z
updated_at: 2026-07-01T00:38:00.0000000Z
git_commit_id: a8a19854e5872945f1385fd288c1b1b8f6d17087
---

# Create virtualEventWebinar - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [virtualEventWebinar](resources/virtualeventwebinar) object in draft mode.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | VirtualEvent.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
POST /solutions/virtualEvents/webinars
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |
| Accept-Language | [Acceptable human languages for the response](/en-us/concepts/search-concept-acceptlanguage-header.md). Required. |

## Request body

In the request body, supply a JSON representation of the supported derived types of [virtualEventWebinar](resources/virtualeventwebinar) object.

You can specify the following properties when you create a [virtualEventWebinar](resources/virtualeventwebinar).

| Property | Type | Description |
| --- | --- | --- |
| audience | [meetingAudience](resources/virtualeventwebinar#meetingaudience-values) | The audience to whom the webinar is visible. |
| coOrganizers | [communicationsUserIdentity](resources/communicationsuseridentity) collection | The identity information of coorganizers of the webinar. |
| description | [itemBody](resources/itembody) | A description of the webinar. |
| displayName | String | The display name of the webinar. |
| endDateTime | [dateTimeTimeZone](resources/datetimetimezone) | The date and time when the webinar ends. |
| isRegistrationRequired | Boolean | Indicates whether attendee registration is enabled for the webinar. Inherited from [virtualEvent](resources/virtualevent). Optional. |
| settings | [virtualEventSettings](resources/virtualeventsettings) | The webinar settings. |
| startDateTime | [dateTimeTimeZone](resources/datetimetimezone) | The date and time when the webinar starts. |

## Response

If successful, this method returns a `201 Created` response code and a [virtualEventWebinar](resources/virtualeventwebinar) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/solutions/virtualEvents/webinars
Content-Type: application/json
Accept-Language: en-US

{     
    "displayName": "The Impact of Tech on Our Lives",
    "description": {
      "contentType": "text",
      "content": "Discusses how technology has changed the way we communicate."
    },
    "startDateTime": {
      "dateTime": "2024-03-30T10:00:00", 
      "timeZone": "Pacific Standard Time" 
    },
    "endDateTime": {
      "dateTime": "2024-03-30T17:00:00", 
      "timeZone": "Pacific Standard Time" 
    },
    "audience": "organization",
    "coOrganizers": [
      {
        "id": "7b7e1acd-a3e0-4533-8c1d-c1a4ca0b2e2b", 
        "tenantId": "77229959-e479-4a73-b6e0-ddac27be315c" 
      }
    ],
    "isRegistrationRequired": true,
    "settings": {
      "isAttendeeEmailNotificationEnabled": false
    }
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
    "id": "a57082a9-7629-4f74-8da0-8d621aab4d2d@4aa05bcc-1cac-4a83-a9ae-0db84b88f4ba",
    "status": "draft",
    "displayName": "The Impact of Tech on Our Lives",
    "description": {
      "contentType": "text",
      "content": "Discusses how technology has changed the way we communicate."
    },
    "startDateTime": {
      "dateTime": "2024-03-30T10:00:00", 
      "timeZone": "Pacific Standard Time" 
    },
    "endDateTime": {
      "dateTime": "2024-03-30T17:00:00", 
      "timeZone": "Pacific Standard Time" 
    },
    "audience": "organization",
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
    "settings": {
      "isAttendeeEmailNotificationEnabled": false
    },
    "isRegistrationRequired": true,
    "externalEventInformation": []
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/virtualeventsroot-post-webinars?view=graph-rest-1.0&accept=text/markdown)

---
ms.date: 2024-11-22T00:00:00.0000000Z
updated_at: 2026-07-29T00:35:00.0000000Z
git_commit_id: 12a1a2fe692a496aac0bf67daad9ce97def96209
---

# Get virtualEventWebinar - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Read the properties and relationships of a [virtualEventWebinar](resources/virtualeventwebinar) object.

All roles can get the details of a webinar event.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | VirtualEvent.Read | VirtualEvent.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | VirtualEvent.Read.Chat | VirtualEvent.Read.All |

Note

- To use application permissions for this API, tenant administrators must create an [application access policy](/en-us/graph/cloud-communication-online-meeting-application-access-policy) and assign it to a user. This allows the authorized application to access registrants' information from virtual events created by that specific user.
- The `VirtualEvent.Read.Chat` permission uses [resource-specific consent](/en-us/microsoftteams/platform/graph-api/rsc/resource-specific-consent).

## HTTP request

```http
GET /solutions/virtualEvents/webinars/{webinarId}
```

## Optional query parameters

This method doesn't support the OData query parameters. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [virtualEventWebinar](resources/virtualeventwebinar) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/solutions/virtualEvents/webinars/88b245ac-b0b2-f1aa-e34a-c81c27abdac2@f9448ec4-804b-46af-b810-62085248da33
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": {
    "@odata.type": "#microsoft.graph.virtualEventWebinar",
    "id": "88b245ac-b0b2-f1aa-e34a-c81c27abdac2@f9448ec4-804b-46af-b810-62085248da33",
    "status": "published",
    "displayName": "The Impact of Tech on Our Lives",
    "description": "Discusses how technology has changed the way we communicate, work, and interact with each other.",
    "startDateTime": {
      "dateTime": "2023-03-30T10:00:00",
      "timeZone": "PacificSt"
    },
    "endDateTime": {
      "dateTime": "2023-03-30T17:00:00",
      "timeZone": "PacificSt"
    },
    "createdBy": {
      "application": null,
      "device": null,
      "user": {
        "@odata.type": "#microsoft.graph.communicationsUserIdentity",
        "id": "b7ef013a-c73c-4ec7-8ccb-e56290f45f68",
        "displayName": "Diane Demoss",
        "tenantId": "77229959-e479-4a73-b6e0-ddac27be315c"
      }
    },
    "audience": "everyone",
    "coOrganizers": [
      {
        "id": "7b7e1acd-a3e0-4533-8c1d-c1a4ca0b2e2b",
        "displayName": "Kenneth Brown",
        "tenantId": "77229959-e479-4a73-b6e0-ddac27be315c"
      }
    ],
    "settings": {
      "isAttendeeEmailNotificationEnabled": false
    },
    "externalEventInformation": [
      {
        "applicationId" : "67a527ba-ef0e-4ba2-88b6-4fa5e9711757",
        "externalEventId": "myExternalEventId"
      }
    ]
  }
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/virtualeventwebinar-get?view=graph-rest-beta&accept=text/markdown)

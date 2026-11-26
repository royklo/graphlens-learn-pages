---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2024-11-21T04:12:00.0000000Z
git_commit_id: 79e6b4f933bba141c1d14e6eeef769640e382d41
---

# Update dayNote - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [day note](resources/daynote).

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Schedule.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Schedule.ReadWrite.All | Not available. |

## HTTP request

```http
PUT /teams/{teamsId}/schedule/dayNotes/{dayNoteId}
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
| dayNoteDate | Date | The date for the day note. |
| sharedDayNote | [itemBody](resources/itembody) | The draft version of this **dayNote** that is viewable by managers. |
| draftDayNote | [itemBody](resources/itembody) | The shared version of this **dayNote** that is viewable by both employees and managers. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PUT https://graph.microsoft.com/beta/teams/{teamsId}/schedule/dayNotes/{dayNoteId}
Content-Type: application/json

{
    "dayNoteDate": "2023-10-08",
    "sharedDayNote": {
        "contentType": "text",
        "content": "updated note 08"
    }
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
Content-Type: application/json
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/daynote-update?view=graph-rest-1.0&accept=text/markdown)

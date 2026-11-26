---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-05-11T23:47:00.0000000Z
git_commit_id: 53adb336f94c204292156c8ea2b7114e1663b550
---

# Create programControl (deprecated) - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Caution

This version of the access review API is deprecated and will stop returning data on May 19, 2023. Please use [access reviews API](/en-us/graph/api/resources/accessreviewsv2-overview?view=graph-rest-beta&amp;preserve-view=true).

In the Microsoft Entra [access reviews](resources/accessreviews-root) feature, create a new [programControl](resources/programcontrol) object. This links an access review to a program.

Prior to making this request, the caller must have previously

- [created a program](program-create) or [retrieved a program](program-list), to have the value of `programId` to include in the request,
- [created an access review](accessreview-create) or [retrieved an access review](accessreview-get), to have the value of `controlId` to include in the request, and
- [retrieved the list of program control types](programcontroltype-list), to have the value of `controlTypeId` to include in the request.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ProgramControl.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ProgramControl.ReadWrite.All | Not available. |

The signed in user must also be in a directory role that permits them to create a **programControl**.

## HTTP request

```http
POST /programControls
```

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. |

## Request body

In the request body, supply a JSON representation of a [programControl](resources/programcontrol) object.

The following table shows the properties that are required when you create a program control.

| Property | Type | Description |
| --- | --- | --- |
| `programId` | `String` | The programId of the program this control is going to become a part of. |
| `controlId` | `String` | The controlId of the control, in particular the identifier of an access review. |
| `controlTypeId` | `String` | The programControlType identifies the type of program control - for example, a control linking to guest access reviews. |

## Response

If successful, this method returns a `201, Created` response code and a [programControl](resources/programcontrol) object in the response body.

## Example

### Request

In the request body, supply a JSON representation of the [programControl](resources/programcontrol) object.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/programControls
Content-type: application/json

{
    "controlId": "7e59d237-2fb0-4e5d-b7bb-d4f9f9129213",
    "controlTypeId": "6e4f3d20-c5c3-407f-9695-8460952bcc68",
    "programId": "7e59d237-2fb0-4e5d-b7bb-d4f9f9129213"
}
```

---

### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
  "id": "63b2302c-7e62-43b7-aefb-063ba5bdb853",
  "controlId": "7e59d237-2fb0-4e5d-b7bb-d4f9f9129213",
  "programId": "7e59d237-2fb0-4e5d-b7bb-d4f9f9129213",
  "controlTypeId": "6e4f3d20-c5c3-407f-9695-8460952bcc68",
  "displayName": "test",
  "status": "Active",
  "createdDateTime": "2018-05-18T20:26:05.2976279Z"
}
```
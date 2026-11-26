---
ms.date: 2025-10-09T00:00:00.0000000Z
updated_at: 2026-02-06T20:02:00.0000000Z
git_commit_id: 03491fdeaec9eddb8b85a4847a4d7dd29b02ad16
---

# Create site - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new SharePoint [site](resources/site).

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Sites.Create.All | Sites.FullControl.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Sites.Create.All | Sites.FullControl.All |

## HTTP request

```http
POST /sites
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [site](resources/site) object.

You can specify the following properties when you create a **site**.

| Property | Type | Description |
| --- | --- | --- |
| description | String | The descriptive text for the site. Inherited from [baseItem](resources/baseitem). |
| locale | String | The language settings of the site. |
| name | String | The name of the site. Inherited from [baseItem](resources/baseitem). Optional. |
| ownerIdentityToResolve | [identityInput](resources/identityinput) | The site owner to be provided at the time of site creation only. Optional. |
| shareByEmailEnabled | Boolean | Determines whether the site and its content can be shared via email. Optional. |
| template | siteTemplateType | Specifies the template applied to the site. The possible values are: `sitepagepublishing`, `sts`, `unknownFutureValue`. Optional. |
| webUrl | String | The URL for the site that can only be provided at the time of site creation. Inherited from [baseItem](resources/baseitem). Optional. |

## Response

If successful, this method returns a `202 Accepted` response code and a [site](resources/site) object in the response body. The response also contains a `Location` header, which contains the location of the [getOperationStatus](site-getoperationstatus) that was created to handle the site creation operation. Check the status of the creation operation by making a GET request to this location.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/sites
Content-Type: application/json

{
  "name": "Communication Site Test",
  "webUrl": "https://contoso.sharepoint.com/sites/commsite1",
  "locale": "en-US",
  "shareByEmailEnabled": false,
  "description": "Test Site Description",
  "template": "sitepagepublishing",
  "ownerIdentityToResolve": {
    "email": "ryan@contoso.com"
  }
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 202 Accepted
Location: https://graph.microsoft.com/beta/sites/getOperationStatus(operationId='JXMnaHR0cHMlM0ElMkYlMkZncmFwaC5taWNyb3NvZnQuY29tJTJGc2l0ZXMlMkZ0ZWFtc2l0ZTE=')
```
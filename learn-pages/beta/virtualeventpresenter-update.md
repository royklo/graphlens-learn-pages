---
ms.date: 2024-08-02T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Update virtualEventPresenter - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [virtualEventPresenter](resources/virtualeventpresenter) object.

Currently the supported virtual event type is [virtualEventWebinar](resources/virtualeventwebinar).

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
PATCH /solutions/virtualEvents/webinars/{webinarId}/presenters/{presenterId}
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
| presenterDetails | [virtualEventPresenterDetails](resources/virtualeventpresenterdetails) | Other detail information of the presenter. |

## Response

If successful, this method returns a `200 OK` response code and an updated [virtualEventPresenter](resources/virtualeventpresenter) object in the response body.

## Examples

### Request

The following example shows how to update a presenter on a **virtualEventWebinar**.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/solutions/virtualEvents/webinars/88b245ac-b0b2-f1aa-e34a-c81c27abdac2@f9448ec4-804b-46af-b810-62085248da33/presenters/831affc2-4c8a-9929-50e7-02964563b6e4
Content-Type: application/json

{
  "presenterDetails": {
    "bio": {
      "content": "Lead Product Manager of Contoso Sales department",
      "contentType": "text"
    },
    "company": "Contoso",
    "jobTitle": "Product Manager",
    "linkedInProfileWebUrl": "https://linkedin.com/in/DianeDemoss",
    "personalSiteWebUrl": "https://DianeDemoss.com"
  }
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "@odata.type": "#microsoft.graph.virtualEventPresenter",
  "id": "831affc2-4c8a-9929-50e7-02964563b6e4",
  "identity": {
    "@odata.type": "microsoft.graph.communicationsUserIdentity",
    "displayName": "Diane Demoss",
    "id": "831affc2-4c8a-9929-50e7-02964563b6e4",
    "tenantId": "77229959-e479-4a73-b6e0-ddac27be315c"
  },
  "email": "DianeDemoss@contoso.com",
  "presenterDetails": {
    "company": "Contoso",
    "jobTitle": "Product Manager",
    "personalSiteWebUrl": "https://DianeDemoss.com",
    "linkedInProfileWebUrl": "https://linkedin.com/in/DianeDemoss",
    "twitterProfileWebUrl": null,
    "bio": {
      "content": "Lead Product Manager of Contoso Sales department",
      "contentType": "text"
    }
  }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/virtualeventpresenter-update?view=graph-rest-1.0&accept=text/markdown)

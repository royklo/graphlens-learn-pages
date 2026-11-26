---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# Create accessReview (deprecated) - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Caution

This version of the access review API is deprecated and will stop returning data on May 19, 2023. Please use [access reviews API](/en-us/graph/api/resources/accessreviewsv2-overview?view=graph-rest-beta&amp;preserve-view=true).

In the Microsoft Entra [access reviews](resources/accessreviews-root) feature, create a new [accessReview](resources/accessreview) object.

Before making this request, the caller must have previously [retrieved the list of business flow templates](businessflowtemplate-list), to have the value of **businessFlowTemplateId** to include in the request.

After making this request, the caller should [create a programControl](programcontrol-create), to link the access review to a program.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AccessReview.ReadWrite.Membership | AccessReview.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AccessReview.ReadWrite.Membership | Not available. |

The caller should also have ProgramControl.ReadWrite.All permission, so that after creating an access review, the caller can create a [programControl](resources/programcontrol). In addition, the signed in user must also be in a directory role that permits them to create an access review. For more details, see the role and permission requirements for [access reviews](resources/accessreviews-root).

## HTTP request

```http
POST /accessReviews
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of an [accessReview](resources/accessreview) object.

The following table shows the properties that are required when you create an accessReview.

| Property | Type | Description |
| --- | --- | --- |
| displayName | String | The access review name. |
| startDateTime | DateTimeOffset | The DateTime when the review is scheduled to be start. This must be a date in the future. |
| endDateTime | DateTimeOffset | The DateTime when the review is scheduled to end. This must be at least one day later than the start date. |
| description | String | The description, to show to the reviewers. |
| businessFlowTemplateId | String | The business flow template identifier, obtained from a [businessFlowTemplate](resources/businessflowtemplate). |
| reviewerType | String | The relationship type of reviewer to the access rights of the reviewed object, one of `self`, `delegated`, or `entityOwners`. |
| reviewedEntity | [identity](resources/identity) | The object for which an access review is created, such as the membership of a group or the assignments of users to an application. |

If the **reviewerType** has the value `delegated`, then the caller must also include the **reviewers** property, with a collection of [userIdentity](resources/useridentity) objects representing the reviewers.

If your app is calling this API without a signed-in user, then the caller must also include the **createdBy** property, the value for which is a [userIdentity](resources/useridentity) of the user who will be identified as the creator of the review.

In addition, the caller can include **settings**, to create a recurring review series or to change from the default review behavior. In particular, to create a recurring review, the caller must include the [accessReviewRecurrenceSettings](resources/accessreviewrecurrencesettings) within the access review settings,

## Response

If successful, this method returns a `201 Created` response code and an [accessReview](resources/accessreview) object in the response body.

## Example

This is an example of creating a one-time (not recurring) access review, explicitly specifying two users as the reviewers.

### Request

In the request body, supply a JSON representation of the [accessReview](resources/accessreview) object.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/accessReviews
Content-type: application/json

{
    "displayName":"TestReview",
    "startDateTime":"2017-02-10T00:35:53.214Z",
    "endDateTime":"2017-03-12T00:35:53.214Z",
    "reviewedEntity": {
        "id": "99025615-a0b1-47ec-9117-35377b10998b"
    },
    "reviewerType" : "delegated",
    "businessFlowTemplateId": "6e4f3d20-c5c3-407f-9695-8460952bcc68",
    "description":"Sample description",
    "reviewers":
    [
        {
            "id":"f260246a-09b1-4fd5-8d18-daed736071ec"
        },
        {
            "id":"5a4e184c-4ee5-4883-96e9-b371f8da88e3"
        }
    ],
    "settings":
    {
        "mailNotificationsEnabled": true,
        "remindersEnabled": true,
        "justificationRequiredOnApproval":true,
        "autoReviewEnabled":false,
        "activityDurationInDays":30,
        "autoApplyReviewResultsEnabled":false,
        "accessRecommendationsEnabled":false,
        "recurrenceSettings":{
            "recurrenceType":"onetime",
            "recurrenceEndType":"endBy",
            "durationInDays":0,
            "recurrenceCount":0
        },
        "autoReviewSettings":{
            "notReviewedResult":"Deny"
        }
    }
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
    "id": "006111db-0810-4494-a6df-904d368bd81b",
    "displayName": "TestReview",
    "startDateTime": "2017-02-10T00:35:53.214Z",
    "endDateTime": "2017-03-12T00:35:53.214Z",
    "status": "Initializing",
    "businessFlowTemplateId": "6e4f3d20-c5c3-407f-9695-8460952bcc68",
    "reviewerType": "delegated",
    "description": "Sample description"
}
```
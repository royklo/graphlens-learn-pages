---
ms.date: 2024-08-13T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 41a8240c9e82349a6a695509e5b5cfd74e2a7fa5
---

# List questions - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of all [registration](resources/virtualeventregistration) questions for a [webinar](resources/virtualeventwebinar) or [town hall](resources/virtualeventtownhall).

The list can include either [predefined registration questions](resources/virtualeventregistrationpredefinedquestion) or [custom registration questions](resources/virtualeventregistrationcustomquestion).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | VirtualEvent.Read | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | VirtualEvent.Read.All | Not available. |

Note

To use application permissions for this API, tenant administrators must create an [application access policy](/en-us/graph/cloud-communication-online-meeting-application-access-policy) and assign it to a user. This allows the authorized application to access registration records from virtual events created by that specific user.

## HTTP request

To list the questions from the registration configuration of a webinar:

```http
GET /solutions/virtualEvents/webinars/{webinarId}/registrationConfiguration/questions
```

To list the questions from the registration configuration of a town hall:

```http
GET /solutions/virtualEvents/townhalls/{townhallId}/registrationConfiguration/questions
```

## Optional query parameters

This method doesn't support OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [virtualEventRegistrationCustomQuestion](resources/virtualeventregistrationcustomquestion) or [virtualEventRegistrationPredefinedQuestion](resources/virtualeventregistrationpredefinedquestion) objects, or both in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/solutions/virtualEvents/webinars/f4b39f1c-520e-4e75-805a-4b0f2016a0c6@a1a56d21-a8a6-4a6b-97f8-ced53d30f143/registrationConfiguration/questions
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
    "value": [
        {
            "@odata.type": "#microsoft.graph.virtualEventRegistrationPredefinedQuestion",
            "id": "630ce4da-6355-459e-81dc-541fd6b93375",
            "displayName": "Job title",
            "isRequired": true,
            "label": "jobTitle"
        },
        {
            "@odata.type": "#microsoft.graph.virtualEventRegistrationCustomQuestion",
            "id": "363dc852-452d-4e51-a1f8-a8dc72ce82cd",
            "displayName": "In what area do you work",
            "isRequired": false,
            "answerInputType": "text",
            "answerChoices": []
        },
        {
            "@odata.type": "#microsoft.graph.virtualEventRegistrationCustomQuestion",
            "id": "e4ef3e86-9137-4d24-8440-c674f1a3df7b",
            "displayName": "What is your primary reason for attending this webinar",
            "isRequired": true,
            "answerInputType": "singleChoice",
            "answerChoices": [
                "To gain knowledge on the topic",
                "To network with other professionals",
                "To earn continuing education credits"
            ]
        },
        {
            "@odata.type": "#microsoft.graph.virtualEventRegistrationCustomQuestion",
            "id": "e36b964f-2aed-43cf-a13e-2df4f8624652",
            "displayName": "Are you interested in webinars of the same topic in the future",
            "isRequired": true,
            "answerInputType": "boolean",
            "answerChoices": []
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/virtualeventregistrationconfiguration-list-questions?view=graph-rest-1.0&accept=text/markdown)

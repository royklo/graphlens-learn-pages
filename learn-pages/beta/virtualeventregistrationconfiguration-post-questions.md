---
ms.date: 2024-08-13T00:00:00.0000000Z
updated_at: 2026-12-01T00:42:00.0000000Z
git_commit_id: 83cd078ab3548175272d85374fc42b7e58c377bd
---

# Create question - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a [registration question](resources/virtualeventregistrationquestionbase) for a [webinar](resources/virtualeventwebinar) or [town hall](resources/virtualeventtownhall).

You can create either a [predefined registration question](resources/virtualeventregistrationpredefinedquestion) or a [custom registration question](resources/virtualeventregistrationcustomquestion).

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
POST /solutions/virtualEvents/webinars/{webinarId}/registrationConfiguration/questions

POST /solutions/virtualEvents/townhalls/{townhallId}/registrationConfiguration/questions
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of etiher a [virtualEventRegistrationCustomQuestion](resources/virtualeventregistrationcustomquestion) or a [virtualEventRegistrationPredefinedQuestion](resources/virtualeventregistrationpredefinedquestion) object.

You can specify the following properties when you create a **virtualEventRegistrationCustomQuestion**.

| Property | Type | Description |
| --- | --- | --- |
| answerChoices | String collection | Answer choices when **answerInputType** is `singleChoice` or `multiChoice`. |
| answerInputType | virtualEventRegistrationQuestionAnswerInputType | Input type of the registration question answer. The supported values are `text`, `multilineText`, `singleChoice`, `multiChoice`, and `boolean`. |
| displayName | String | Display name of the registration question. |
| isRequired | Boolean | Indicates whether an answer to the question is required. Default value is `false`. |

You can specify the following property when you create a **virtualEventRegistrationPredefinedQuestion**.

| Property | Type | Description |
| --- | --- | --- |
| label | virtualEventRegistrationPredefinedQuestionLabel | Label of the predefined registration question. The following label values accept a single line of text: `street`, `city`, `state`, `postalCode`, `countryOrRegion`, `industry`, `jobTitle`, and `organization`. `unknownFutureValue` is an evolvable enumeration sentinel value; don't use this label. |

## Response

If successful, this method returns a `201 Created` response code and either a [virtualEventRegistrationCustomQuestion](resources/virtualeventregistrationcustomquestion) or [virtualEventRegistrationPredefinedQuestion](resources/virtualeventregistrationpredefinedquestion) object in the response body.

## Examples

### Example 1: Add a custom registration question to a webinar registration

The following example shows how to add a custom registration question to a webinar registration.

#### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/solutions/virtualEvents/webinars/f4b39f1c-520e-4e75-805a-4b0f2016a0c6@a1a56d21-a8a6-4a6b-97f8-ced53d30f143/registrationConfiguration/questions
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.virtualEventRegistrationCustomQuestion",
  "displayName": "What's your job position?",
  "answerInputType": "multiChoice",
  "answerChoices": [
    "Software Engineer",
    "Engineer Manager",
    "Product Manager"
  ]
}
```

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
  "@odata.type": "#microsoft.graph.virtualEventRegistrationCustomQuestion",
  "id": "f3115d4c-9896-42fc-a649-8ca5e3c3a43f",
  "displayName": "What's your job position?",
  "answerInputType": "multiChoice",
  "answerChoices": [
    "Software Engineer",
    "Engineer Manager",
    "Product Manager"
  ],
  "isRequired": false
}
```

### Example 2: Add a predefined registration question to a webinar registration

The following example shows how to add a predefined registration question to a webinar registration.

#### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/solutions/virtualEvents/webinars/f4b39f1c-520e-4e75-805a-4b0f2016a0c6@a1a56d21-a8a6-4a6b-97f8-ced53d30f143/registrationConfiguration/questions
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.virtualEventRegistrationPredefinedQuestion",
  "label": "street"
}
```

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
  "@odata.type": "#microsoft.graph.virtualEventRegistrationPredefinedQuestion",
  "id": "7a852983-013a-4062-9e97-f784c6a57ec8",
  "label": "street",
  "displayName": "Address",
  "isRequired": false
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/virtualeventregistrationconfiguration-post-questions?view=graph-rest-1.0&accept=text/markdown)

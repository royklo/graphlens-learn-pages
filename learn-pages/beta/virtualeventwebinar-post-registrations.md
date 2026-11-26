---
ms.date: 2024-10-22T00:00:00.0000000Z
updated_at: 2026-05-23T00:38:00.0000000Z
git_commit_id: ac4ed20473425d40abaf4fb52c21cfc6c219901a
---

# Create virtualEventRegistration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a [registration record](resources/virtualeventregistration) for a registrant of a [webinar](resources/virtualeventwebinar) or [town hall](resources/virtualeventtownhall). This method registers the person for the webinar or town hall.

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
| Application | VirtualEventRegistration-Anon.ReadWrite.Chat | VirtualEventRegistration-Anon.ReadWrite.All |

## HTTP request

To create a registration of a webinar:

```http
POST /solutions/virtualEvents/webinars/{webinarId}/registrations
```

To create a registration of a town hall:

```http
POST /solutions/virtualEvents/townhalls/{townhallId}/registrations
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, supply a JSON representation of a [virtualEventRegistration](resources/virtualeventregistration) object.

You can specify the following properties when you create a **virtualEventRegistration** with delegated permission.

| Property | Type | Description |
| --- | --- | --- |
| externalRegistrationInformation | [virtualEventExternalRegistrationInformation](resources/virtualeventexternalregistrationinformation) | The external information for a virtual event registration. Optional. |
| preferredTimezone | String | The registrant's time zone details. Required. |
| preferredLanguage | String | The registrant's preferred language. Required. |
| registrationQuestionAnswers | [virtualEventRegistrationQuestionAnswer](resources/virtualeventregistrationquestionanswer) collection | The registrant's answer to the registration questions. Optional. |

You can specify the following properties when you create a **virtualEventRegistration** with application permission.

| Property | Type | Description |
| --- | --- | --- |
| firstName | String | The registrant's first name. Required. |
| lastName | String | The registrant's last name. Required. |
| email | String | The registrant's email address. Required. |
| externalRegistrationInformation | [virtualEventExternalRegistrationInformation](resources/virtualeventexternalregistrationinformation) | The external information for a virtual event registration. Optional. |
| preferredTimezone | String | The registrant's time zone details. Required. |
| preferredLanguage | String | The registrant's preferred language. Required. |
| registrationQuestionAnswers | [virtualEventRegistrationQuestionAnswer](resources/virtualeventregistrationquestionanswer) collection | The registrant's answer to the registration questions. Optional. |

## Response

If successful, this method returns one of the following results:

- A `201 Created` response code and a [virtualEventRegistration](resources/virtualeventregistration) object for delegated permissions.
- A `204 No Content` response code for application permissions.

## Examples

### Example 1: Creating registration record with delegated permission

Use delegated permission to create a registration record for a person who has a [Microsoft Entra ID](/en-us/entra/fundamentals/whatis) as a way to register a Microsoft Entra user to a virtual event (webinar or town hall).

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/solutions/virtualEvents/webinars/f4b39f1c-520e-4e75-805a-4b0f2016a0c6@a1a56d21-a8a6-4a6b-97f8-ced53d30f143/registrations
Content-Type: application/json

{
  "externalRegistrationInformation": {
    "referrer": "Fabrikam",
    "registrationId": "myExternalRegistrationId"
  },
  "preferredTimezone":"Pacific Standard Time",
  "preferredLanguage":"en-us",
  "registrationQuestionAnswers": [
    {
      "questionId": "95320781-96b3-4b8f-8cf8-e6561d23447a",
      "value": null,
      "booleanValue": null,
      "multiChoiceValues": [
        "Seattle"
      ]
    },
    {
      "questionId": "4577afdb-8bee-4219-b482-04b52c6b855c",
      "value": null,
      "booleanValue": true,
      "multiChoiceValues": []
    },
    {
      "questionId": "80fefcf1-caf7-4cd3-b8d7-159e17c47f20",
      "value": null,
      "booleanValue": null,
      "multiChoiceValues": [
        "Cancun",
        "Hoboken",
        "Beijing"
      ]
    }
  ]
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.virtualEventRegistration",
  "id": "127962bb-84e1-7b62-fd98-1c9d39def7b6",
  "userId": "String",
  "firstName": "Emilee",
  "lastName": "Pham",
  "email": "EmileeMPham@contoso.com",
  "externalRegistrationInformation": {
    "referrer": "Fabrikam",
    "registrationId": "myExternalRegistrationId"
  },
  "status": "registered",
  "registrationDateTime": "2023-03-07T22:04:17",
  "cancelationDateTime": null,
  "preferredTimezone":"Pacific Standard Time",
  "preferredLanguage":"en-us",
  "registrationQuestionAnswers": [
    {
      "questionId": "95320781-96b3-4b8f-8cf8-e6561d23447a",
      "displayName": "Which city do you currently work in?",
      "value": null,
      "booleanValue": null,
      "multiChoiceValues": [
        "Seattle"
      ]
    },
    {
      "questionId": "4577afdb-8bee-4219-b482-04b52c6b855c",
      "displayName": "Do you live in the same city where you work?",
      "value": null,
      "booleanValue": true,
      "multiChoiceValues": []
    },
    {
      "questionId": "80fefcf1-caf7-4cd3-b8d7-159e17c47f20",
      "displayName": "Which cities have you worked in?",
      "value": null,
      "booleanValue": null,
      "multiChoiceValues": [
        "Cancun",
        "Hoboken",
        "Beijing"
      ]
    }
  ]
}
```

### Example 2: Creating registration record with application permission

Use application permission to create a registration record for a person who doesn't have a [Microsoft Entra ID](/en-us/entra/fundamentals/whatis) as a way to register an anonymous user for a webinar.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/solutions/virtualEvents/webinars/f4b39f1c-520e-4e75-805a-4b0f2016a0c6@a1a56d21-a8a6-4a6b-97f8-ced53d30f143/registrations
Content-Type: application/json

{
  "firstName" : "Diane",
  "lastName" : "Demoss",
  "email" : "DianeDemoss@contoso.com",
  "externalRegistrationInformation": {
    "referrer": "Fabrikam",
    "registrationId": "myExternalRegistrationId"
  },
  "preferredTimezone":"Pacific Standard Time",
  "preferredLanguage":"en-us",
  "registrationQuestionAnswers": [
    {
      "questionId": "95320781-96b3-4b8f-8cf8-e6561d23447a",
      "value": null,
      "booleanValue": null,
      "multiChoiceValues": [
        "Seattle"
      ]
    },
    {
      "questionId": "4577afdb-8bee-4219-b482-04b52c6b855c",
      "value": null,
      "booleanValue": true,
      "multiChoiceValues": []
    },
    {
      "questionId": "80fefcf1-caf7-4cd3-b8d7-159e17c47f20",
      "value": null,
      "booleanValue": null,
      "multiChoiceValues": [
        "London",
        "New York City"
      ]
    }
  ]
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/virtualeventwebinar-post-registrations?view=graph-rest-1.0&accept=text/markdown)

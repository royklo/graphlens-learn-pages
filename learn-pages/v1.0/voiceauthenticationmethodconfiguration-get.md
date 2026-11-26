---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2026-10-31T00:35:00.0000000Z
git_commit_id: b5b5290096362d242f0e80842ade40f30f1ebc7e
---

# Get voiceAuthenticationMethodConfiguration - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Read the properties and relationships of a [voiceAuthenticationMethodConfiguration](resources/voiceauthenticationmethodconfiguration) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Policy.Read.AuthenticationMethod | Policy.ReadWrite.AuthenticationMethod |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Policy.Read.AuthenticationMethod | Policy.ReadWrite.AuthenticationMethod |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Authentication Policy Administrator

## HTTP request

```http
GET /policies/authenticationMethodsPolicy/authenticationMethodConfigurations/voice
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [voiceAuthenticationMethodConfiguration](resources/voiceauthenticationmethodconfiguration) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/policies/authenticationMethodsPolicy/authenticationMethodConfigurations/voice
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
    "@odata.type": "#microsoft.graph.voiceAuthenticationMethodConfiguration",
    "id": "Voice",
    "state": "enabled",
    "includeTargets": [
      {
          "targetType": "group",
          "id": "all_users",
          "isRegistrationRequired": false
      }
    ],
    "excludeTargets": [],
    "isOfficePhoneAllowed": "true",
    "telecomProviderSettings": {
      "url": "https://provider.contoso.com/voice",
      "appId": "b0e2c4d6-1a3b-4c5d-8e9f-0a1b2c3d4e5f",
      "isEvaluationModeEnabled": false,
      "migrationPercentage": 100
    }
  }
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/voiceauthenticationmethodconfiguration-get?view=graph-rest-beta&accept=text/markdown)

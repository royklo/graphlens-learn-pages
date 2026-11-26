---
ms.date: 2024-05-03T00:00:00.0000000Z
updated_at: 2026-10-22T00:39:00.0000000Z
git_commit_id: 1a41fe1d73e794ae4221c2a7293795d70f0674b3
---

# Get analyzedEmail - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read the properties and relationships of an [analyzedEmail](resources/security-analyzedemail) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | SecurityAnalyzedMessage.Read.All | SecurityAnalyzedMessage.ReadWrite.All |

## HTTP request

```http
GET /security/collaboration/analyzedEmails/{analyzedEmailId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [microsoft.graph.security.analyzedEmail](resources/security-analyzedemail) object in the response body.

## Examples

### Example 1: Get an analyzedEmail

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/security/collaboration/analyzedEmails/{analyzedEmailId}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": {
    "@odata.type": "#microsoft.graph.security.analyzedEmail",
    "id": "String",
    "loggedDateTime": "Datetime",
    "networkMessageId": "String",
    "internetMessageId": "String",
    "senderDetail": {
      "@odata.type": "microsoft.graph.security.analyzedEmailSenderDetail"
    },
    "recipientEmailAddress": "String",
    "distributionList": "String",
    "subject": "String",
    "returnPath": "String",
    "directionality": "microsoft.graph.security.antispamDirectionality",
    "originalDelivery": {
      "@odata.type": "microsoft.graph.security.analyzedEmailDeliveryDetail"
    },
    "latestDelivery": {
      "@odata.type": "microsoft.graph.security.analyzedEmailDeliveryDetail"
    },
    "attachments": [
      {
        "@odata.type": "microsoft.graph.security.analyzedEmailAttachment"
      }
    ],
    "urls": [
      {
        "@odata.type": "microsoft.graph.security.analyzedEmailUrl"
      }
    ],
    "language": "String",
    "sizeInBytes": "Integer",
    "alertIds": [
      "String"
    ],
    "exchangeTransportRules": [
      {
        "@odata.type": "microsoft.graph.security.analyzedEmailExchangeTransportRuleInfo"
      }
    ],
    "overrideSources": [
      "String"
    ],
    "threatTypes": [
      "microsoft.graph.security.threatType"
    ],
    "detectionMethods": [
      "String"
    ],
    "contexts": [
      "String"
    ],
    "authenticationDetails": {
      "@odata.type": "microsoft.graph.security.analyzedEmailAuthenticationDetail"
    },
    "phishConfidenceLevel": "String",
    "spamConfidenceLevel": "String",
    "bulkComplaintLevel": "String",
    "emailClusterId": "String",
    "policyAction": "String",
    "policy": "String",
    "timelineEvents": [
      {
        "@odata.type": "microsoft.graph.security.timelineEvent"
      }
    ],
    "threatDetectionDetails": [
      {
        "@odata.type": "microsoft.graph.security.threatDetectionDetail"
      }
    ],
    "primaryOverrideSource": "String",
    "inboundConnectorFormattedName": "String",
    "policyType": "String",
    "clientType": "String",
    "dlpRules": [
      {
        "@odata.type": "microsoft.graph.security.analyzedEmailDlpRuleInfo"
      }
    ],
    "forwardingDetail": "String",
    "recipientDetail": {
      "@odata.type": "microsoft.graph.security.analyzedEmailRecipientDetail"
    }
  }
}
```

### Example 2: Get the URLs from an analyzedEmail

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/security/collaboration/analyzedEmails/{analyzedEmailId}/Urls
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.security.analyzedEmailUrl",
      "url": "String",
      "threatType": "String",
      "detectionMethod": "String",
      "tenantAllowBlockListDetailInfo": "String",
      "detonationDetails": {
        "@odata.type": "microsoft.graph.security.detonationDetails"
      }
    }
  ]
}
```

### Example 3: Get the attachments of an analyzedEmail

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/security/collaboration/analyzedEmails/{analyzedEmailId}/attachments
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
      "@odata.type": "#microsoft.graph.security.analyzedEmailAttachment",
      "fileName": "String",
      "fileType": "String",
      "fileSize": "Integer",
      "fileExtension": "String",
      "threatType": "String",
      "malwareFamily": "String",
      "tenantAllowBlockListDetailInfo": "String",
      "sha256": "String",
      "detonationDetails": {
        "@odata.type": "microsoft.graph.security.detonationDetails"
      }
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/security-analyzedemail-get?view=graph-rest-1.0&accept=text/markdown)

---
ms.date: 2026-09-09T00:00:00.0000000Z
updated_at: 2026-11-13T00:36:00.0000000Z
git_commit_id: d782f34774c5355c5f102f3d51d42829671036aa
---

# Create policyRule - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a [webFilteringRule](resources/networkaccess-webfilteringrule) in a web filtering policy.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
POST /networkAccess/filteringProfiles/{filteringProfileId}/policies/{policyLinkId}/policy/policyRules
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [microsoft.graph.networkaccess.webFilteringRule](resources/networkaccess-webfilteringrule) object.

You can specify the following properties when creating a **webFilteringRule**.

| Property | Type | Description |
| --- | --- | --- |
| action | [microsoft.graph.networkaccess.webFilteringAction](resources/networkaccess-webfilteringaction) | The action to apply when the rule matches web traffic. Required. |
| description | String | The description of the rule. Optional. |
| matchingConditions | [microsoft.graph.networkaccess.webFilteringMatchingConditions](resources/networkaccess-webfilteringmatchingconditions) | The source and destination conditions that determine whether traffic matches the rule. Required. |
| name | String | The display name of the rule. Required. |
| priority | Int64 | The processing order of the rule. Rules with lower values are evaluated first. Required. |
| settings | [microsoft.graph.networkaccess.webFilteringRuleSettings](resources/networkaccess-webfilteringrulesettings) | The enforcement settings for the rule. Required. |

## Response

If successful, this method returns a `201 Created` response code and a [microsoft.graph.networkaccess.webFilteringRule](resources/networkaccess-webfilteringrule) object in the response body.

## Examples

### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/networkAccess/filteringProfiles/d734d2de-f2df-4b4a-8c4c-5111f8878275/policies/70405a6c-b823-4521-8981-de9d08a21f8f/policy/policyRules
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.networkaccess.webFilteringRule",
  "name": "Block social networking sites",
  "description": "Blocks access to selected social networking destinations",
  "action": {
    "@odata.type": "#microsoft.graph.networkaccess.webFilteringActionBlock"
  },
  "priority": 100,
  "settings": {
    "@odata.type": "#microsoft.graph.networkaccess.webFilteringRuleSettings",
    "status": "enabled"
  },
  "matchingConditions": {
    "@odata.type": "#microsoft.graph.networkaccess.webFilteringMatchingConditions",
    "destinations": {
      "@odata.type": "#microsoft.graph.networkaccess.webFilteringDestinationMatching",
      "httpRequestMethod": "get",
      "targets": [
        {
          "@odata.type": "#microsoft.graph.networkaccess.webFilteringWebCategoryDestination",
          "values": ["SocialNetworking"]
        }
      ]
    },
    "sources": {
      "@odata.type": "#microsoft.graph.networkaccess.webFilteringSourceMatching",
      "sessionType": "user"
    }
  }
}
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.networkaccess.webFilteringRule",
  "id": "92bc5f58-a28b-94ee-0caa-92c81e446163",
  "name": "Block social networking sites",
  "description": "Blocks access to selected social networking destinations",
  "action": {
    "@odata.type": "#microsoft.graph.networkaccess.webFilteringActionBlock"
  },
  "priority": 100,
  "settings": {
    "@odata.type": "#microsoft.graph.networkaccess.webFilteringRuleSettings",
    "status": "enabled"
  },
  "matchingConditions": {
    "@odata.type": "#microsoft.graph.networkaccess.webFilteringMatchingConditions",
    "destinations": {
      "@odata.type": "#microsoft.graph.networkaccess.webFilteringDestinationMatching",
      "httpRequestMethod": "get",
      "targets": [
        {
          "@odata.type": "#microsoft.graph.networkaccess.webFilteringWebCategoryDestination",
          "values": ["SocialNetworking"]
        }
      ]
    },
    "sources": {
      "@odata.type": "#microsoft.graph.networkaccess.webFilteringSourceMatching",
      "sessionType": "user"
    }
  }
}
```
---
ms.date: 2025-11-06T00:00:00.0000000Z
updated_at: 2026-04-28T10:37:00.0000000Z
git_commit_id: 4dc274c618ba19ac70bd335aa314b315221fe83e
---

# List agentCardManifest - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Important

**Upcoming change to Agent Registry APIs**

Starting May 2026, the Agent Registry APIs in Microsoft Graph will be replaced by the [Agent Registry APIs powered by Microsoft Agent 365](/en-us/microsoft-agent-365/admin/graph-api). This change consolidates agent management experiences to make it easier to observe, govern, and secure all agents in your tenant. We recommend that you plan to migrate to the new Agent 365-based APIs when they are released. Learn more about [Agent Registry convergence with Microsoft Agent 365](/en-us/entra/agent-id/agent-registry-convergence).

List the [agent card manifest](resources/agentcardmanifest) referenced by the [agent instance](resources/agentinstance).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AgentInstance.Read.All and AgentCardManifest.Read.All | AgentCardManifest.Read.All and AgentInstance.ReadWrite.All, AgentInstance.Read.All and AgentCardManifest.ReadWrite.All, AgentCardManifest.ReadWrite.All and AgentInstance.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AgentInstance.Read.All and AgentCardManifest.Read.All | AgentCardManifest.Read.All and AgentInstance.ReadWrite.All, AgentCardManifest.Read.All and AgentInstance.ReadWrite.ManagedBy, AgentInstance.Read.All and AgentCardManifest.ReadWrite.All, AgentCardManifest.ReadWrite.All and AgentInstance.ReadWrite.All, AgentCardManifest.ReadWrite.All and AgentInstance.ReadWrite.ManagedBy, AgentInstance.Read.All and AgentCardManifest.ReadWrite.ManagedBy, AgentCardManifest.ReadWrite.ManagedBy and AgentInstance.ReadWrite.All, AgentCardManifest.ReadWrite.ManagedBy and AgentInstance.ReadWrite.ManagedBy |

Important

When using delegated permissions, the authenticated user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation.

*Agent Registry Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
GET /agentRegistry/agentInstances/{agentInstanceId}/agentCardManifest
```

## Optional query parameters

This method supports the `$select` and `$filter` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [agentCardManifest](resources/agentcardmanifest) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/agentRegistry/agentInstances/{agentInstanceId}/agentCardManifest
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
      "id": "Security Copilot Platform Agent Card Manifest: 00223",
      "ownerIds": [
        "daf58b0e-44e1-433c-b6b0-ca70cae320b8",
        "b9108c41-d2d2-4e78-b073-92f57b752bd0"
      ],
      "managedBy": "719cc904-9700-4e08-9941-fd826cc84c60",
      "originatingStore": "Microsoft Security Copilot",
      "createdBy": "d47bffae-411a-4de9-8548-05e79bc01f0d",
      "protocolVersion": "0.2.9",
      "createdDateTime": "2025-01-01T00:00:00.1234567Z",
      "lastModifiedDateTime": "2025-01-01T00:00:00.1234567Z",
      "displayName": "Conditional Access Agent",
      "description": "The Conditional Access optimization agent helps you ensure all users and applications are protected by Conditional Access policies.",
      "iconUrl": "https://conditional-access-agent.example.com/icon",
      "provider": {
        "organization": "Microsoft Inc.",
        "url": "https://www.microsoft.com"
      },
      "version": "1.2.0",
      "documentationUrl": "https://learn.microsoft.com/en-us/entra/identity/conditional-access/agent-optimization",
      "capabilities": {
        "streaming": true,
        "pushNotifications": true,
        "stateTransitionHistory": false,
        "extensions": [
          {
            "uri": "https://contoso.example.com/a2a/capabilities/secureMessaging",
            "description": null,
            "required": false,
            "params": {
              "useHttps": true,
              "info": {
                "version": "1.0.0"
              }
            }
          }
        ]
      },
      "securitySchemes": {
        "google": {
          "@odata.type": "#microsoft.graph.apiKeySecurityScheme",
          "type": "apiKey",
          "description": "Use an api key",
          "name": "key",
          "in": "cookie"
        },
        "entra": {
          "@odata.type": "#microsoft.graph.oAuth2SecurityScheme",
          "type": "oauth2",
          "description": "Use oauth",
          "flows": {
            "clientCredentials": {
              "tokenUrl": "https://login.microsoftonline.com",
              "refreshUrl": null,
              "scopes": {
                "agent.run": "run the agent"
              }
            }
          }
        }
      },
      "security": [
        {
          "google": []
        },
        {
          "entra": []
        }
      ],
      "defaultInputModes": [
        "application/json"
      ],
      "defaultOutputModes": [
        "application/json",
        "text/html"
      ],
      "skills": [
        {
          "id": "analyze-conditional-access",
          "displayName": "CA Optimizer",
          "description": "The agent can recommend new policies and update existing conditional access policies.",
          "tags": [
            "security",
            "optimize",
            "conditional-access"
          ],
          "examples": [
            "Find policies that need updating."
          ],
          "inputModes": [
            "application/json",
            "text/plain"
          ],
          "outputModes": [
            "application/json",
            "application/vnd.geo+json",
            "text/html"
          ],
          "security": [
            {
              "entra": []
            }
          ]
        }
      ],
      "supportsAuthenticatedExtendedCard": false
    }
  ]
}
```
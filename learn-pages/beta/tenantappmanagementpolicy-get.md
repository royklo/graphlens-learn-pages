---
updated_at: 2026-12-17T00:35:00.0000000Z
---

# Get tenantAppManagementPolicy - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read the properties of a [tenantAppManagementPolicy](resources/tenantappmanagementpolicy) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Policy.Read.All | Policy.ReadWrite.ApplicationConfiguration |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Policy.Read.All | Policy.ReadWrite.ApplicationConfiguration |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Global Reader* is the least privileged role supported for this operation.

## HTTP request

```http
GET /policies/defaultAppManagementPolicy
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and the requested [defaultAppManagementPolicy](resources/tenantappmanagementpolicy) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/policies/defaultAppManagementPolicy
```

---

### Response

The following is an example of the response that shows the default tenant app management policy.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#policies/defaultAppManagementPolicy/$entity",
    "@odata.id": "https://graph.microsoft.com/v2/927c6607-8060-4f4a-a5f8-34964ac78d70/defaultAppManagementPolicy/00000000-0000-0000-0000-000000000000",
    "id": "00000000-0000-0000-0000-000000000000",
    "displayName": "Default app management tenant policy",
    "description": "Default tenant policy that enforces app management restrictions on applications and service principals. To apply policy to targeted resources, create a new policy under appManagementPolicies collection.",
    "isEnabled": true,
    "applicationRestrictions": {
        "passwordCredentials": [],
        "keyCredentials": [],
        "identifierUris": {
          "nonDefaultUriAddition": null
        },
        "redirectUris": {
          "uriWithBlockedScheme": {
            "state": "enabled",
            "blockedSchemes": [
              "http",
              "ftp"
            ],
            "exemptFormats": [
              "http://example.com/login"
            ],
            "web": {
              "blockedSchemes": [
                "custom-ftps"
              ]
            },
            "spa": {
              "blockedSchemes": [
                "myapp"
              ],
              "exemptFormats": [
                "https://spa.example.com/auth"
              ]
            },
            "publicClient": {
              "blockedSchemes": [
                "msauth"
              ],
              "exemptFormats": [
                "https://public.example.com/auth"
              ]
            }
          },
          "uriWithoutAllowedScheme": {
            "state": "enabled",
            "allowedSchemes": [
              "https"
            ],
            "web": {
              "allowedSchemes": [
                "https"
              ]
            },
            "spa": {
              "allowedSchemes": [
                "https",
                "msal"
              ]
            },
            "publicClient": {
              "allowedSchemes": [
                "myapp"
              ]
            }
          },
          "uriWithBlockedDomain": {
            "state": "enabled",
            "blockedDomains": [
              "contoso-short.com",
              "tempuri.org"
            ],
            "web": {
              "blockedDomains": [
                "short.contoso.com"
              ]
            },
            "spa": {
              "blockedDomains": [
                "contoso.dev"
              ]
            },
            "publicClient": {
              "blockedDomains": [
                "mspreview.contoso.com"
              ]
            }
          },
          "uriWithoutAllowedDomain": {
            "state": "enabled",
            "allowedDomains": [
              "contoso.com",
              "login.microsoftonline.com"
            ],
            "web": {
              "allowedDomains": [
                "app.contoso.com"
              ]
            },
            "spa": {
              "allowedDomains": [
                "spa.contoso.com"
              ]
            },
            "publicClient": {
              "allowedDomains": [
                "app://contoso"
              ]
            }
          },
          "uriWithWildcard": {
            "state": "enabled",
            "excludeFormats": {
              "excludeWildcardsInPath": true,
              "excludeWildcardsInPathWithDomains": [
                "contoso.com",
                "fabrikam.com"
              ]
            }
          }
        }
    },
    "servicePrincipalRestrictions": {
        "passwordCredentials": [],
        "keyCredentials": [],
        "credentials": {
            "credentialAddition": {
                "state": "enabled",
                "isStateSetByMicrosoft": false,
                "restrictForServicePrincipalsCreatedAfterDateTime": "2026-07-01T00:00:00Z",
                "excludePasswordCredentials": true,
                "excludeKeyCredentials": false,
                "excludeSaml": true,
                "excludeActors": {
                    "customSecurityAttributes": []
                }
            },
            "foreignServicePrincipalCredentialAddition": {
                "state": "enabled",
                "isStateSetByMicrosoft": false,
                "restrictForServicePrincipalsCreatedAfterDateTime": "2026-07-01T00:00:00Z",
                "excludeActors": {
                    "customSecurityAttributes": []
                }
            }
        }
    }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/tenantappmanagementpolicy-get?view=graph-rest-1.0&accept=text/markdown)

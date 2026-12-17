---
updated_at: 2026-12-17T00:35:00.0000000Z
---

# Update appManagementPolicy - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update an [appManagementPolicy](resources/appmanagementpolicy) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Policy.ReadWrite.ApplicationConfiguration | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Policy.ReadWrite.ApplicationConfiguration | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Cloud Application Administrator
- Application Administrator

## HTTP request

```http
PATCH /policies/appManagementPolicies/{id}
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
| description | String | The description of the policy. Inherited from [policyBase](resources/policybase). |
| displayName | String | The display name of the policy. Inherited from [policyBase](resources/policybase). |
| isEnabled | Boolean | Denotes whether the policy is enabled. |
| restrictions | [customAppManagementConfiguration](resources/customappmanagementconfiguration) | Restrictions that apply to an application or service principal object. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request that configures password credentials, key credentials, identifier URIs, redirect URI, credential addition, and foreign service principal credential addition restrictions.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/policies/appManagementPolicies/{id}
Content-Type: application/json

{
    "isEnabled": true,
    "restrictions": {
        "passwordCredentials": [
            {
                "restrictionType": "passwordAddition",
                "maxLifetime": null,
                "restrictForAppsCreatedAfterDateTime": "2021-01-01T10:37:00Z"
            },
            {
                "restrictionType": "passwordLifetime",
                "maxLifetime": "P90D",
                "restrictForAppsCreatedAfterDateTime": "2017-01-01T10:37:00Z"
            },
            {
                "restrictionType": "symmetricKeyAddition",
                "maxLifetime": null,
                "restrictForAppsCreatedAfterDateTime": "2021-01-01T10:37:00Z"
            },
            {
                "restrictionType": "customPasswordAddition",
                "maxLifetime": null,
                "restrictForAppsCreatedAfterDateTime": "2015-01-01T10:37:00Z"
            },
            {
                "restrictionType": "symmetricKeyLifetime",
                "maxLifetime": "P30D",
                "restrictForAppsCreatedAfterDateTime": "2015-01-01T10:37:00Z"
            }
        ],
        "keyCredentials": [
            {
                "restrictionType": "asymmetricKeyLifetime",
                "maxLifetime": "P30D",
                "restrictForAppsCreatedAfterDateTime": "2015-01-01T10:37:00Z"
            },
            {
                "restrictionType": "trustedCertificateAuthority",
                "restrictForAppsCreatedAfterDateTime": "2019-10-19T10:37:00Z",
                "certificateBasedApplicationConfigurationIds": [
                    "eec5ba11-2fc0-4113-83a2-ed986ed13743",
                    "bb8e164b-f9ed-4b98-bc45-65eddc14f4c1"
                ],
                "maxLifetime": null
            }
        ],
        "applicationRestrictions": {
            "identifierUris": {
                "nonDefaultUriAddition": {
                    "restrictForAppsCreatedAfterDateTime": "2024-01-01T10:37:00Z",
                    "excludeAppsReceivingV2Tokens": true,
                    "excludeSaml": true,
                    "excludeActors": {
                        "customSecurityAttributes": [
                            {
                                "@odata.type": "#microsoft.graph.customSecurityAttributeStringValueExemption",
                                "id": "PolicyExemptions_AppManagementExemption",
                                "operator": "equals",
                                "value": "ExemptFromIdentifierUriAdditionRestriction"
                            }
                        ]
                    }
                }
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
            "credentials": {
                "credentialAddition": {
                    "state": "audit",
                    "restrictForServicePrincipalsCreatedAfterDateTime": "2026-07-01T00:00:00Z",
                    "excludePasswordCredentials": true,
                    "excludeKeyCredentials": false,
                    "excludeSaml": true,
                    "excludeActors": {
                        "customSecurityAttributes": [
                            {
                                "@odata.type": "#microsoft.graph.customSecurityAttributeStringValueExemption",
                                "id": "PolicyExemptions_CredentialAddition",
                                "operator": "equals",
                                "value": "Exempt"
                            }
                        ]
                    }
                },
                "foreignServicePrincipalCredentialAddition": {
                    "state": "enabled",
                    "restrictForServicePrincipalsCreatedAfterDateTime": "2026-07-01T00:00:00Z",
                    "excludeActors": {
                        "customSecurityAttributes": []
                    }
                }
            }
        }
    }
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/appmanagementpolicy-update?view=graph-rest-1.0&accept=text/markdown)

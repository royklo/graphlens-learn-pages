---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List hostSslCertificates - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Note

The Microsoft Threat Intelligence APIs are available to all customers with a Microsoft Defender XDR or Microsoft Sentinel license. No separate license is required to access these APIs.

Get a list of [hostSslCertificate](resources/security-hostsslcertificate) objects from the [host](resources/security-host) navigation property.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ThreatIntelligence.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ThreatIntelligence.Read.All | Not available. |

## HTTP request

```http
GET /security/threatIntelligence/hosts/{hostId}/sslCertificates
```

## Optional query parameters

This method supports the `$count`, `$select`, `$orderBy`, `$top`, and `$skip` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.security.hostSslCertificate](resources/security-hostsslcertificate) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/security/threatIntelligence/hosts/contoso.com/sslCertificates?$count=true&$top=1&$skip=5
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
      "id": "Y29udG9zby5jb20xNTUwMGZiOTY1NTE1MDVmMWVkYjI0ZGQzYjM2ZmNmZmRiNzY1ODMzYjgxMTg=",
      "firstSeenDateTime": "2023-03-10T01:20:47.000Z",
      "lastSeenDateTime": "2023-04-02T00:00:00.000Z",
      "ports": [
        {
          "port": 80,
          "firstSeenDateTime": "2023-03-10T01:20:47.000Z",
          "lastSeenDateTime": "2023-04-02T00:00:00.000Z"
        },
        {
          "port": 3000,
          "firstSeenDateTime": "2023-03-10T01:20:47.000Z",
          "lastSeenDateTime": "2023-04-02T00:00:00.000Z"
        }
      ],
      "host": {
        "@odata.type": "#microsoft.graph.security.hostName",
        "id": "contoso.com"
      },
      "sslCertificate": {
        "@odata.context": "$metadata#microsoft.graph.security.sslCertificate",
        "id": "ZmI5NjU1MTUwNWYxZWRiMjRkZDNiMzZmY2ZmZGI3NjU4MzNiODExOA==",
        "firstSeenDateTime": "2023-03-10T01:20:47.000Z",
        "lastSeenDateTime": "2023-04-02T00:00:00.000Z",
        "fingerprint": "fb:96:55:15:05:f1:ed:b2:4d:d3:b3:6f:cf:fd:b7:65:83:3b:81:18",
        "sslVersion": "3",
        "expirationDateTime": "2024-03-03T18:56:17.000Z",
        "issueDateTime": "2023-03-09T18:56:17.000Z",
        "sha1": "fb96551505f1edb24dd3b36fcffdb765833b8118",
        "serialNumber": "1137389559885717770175191329273386705719099773",
        "subject": {
          "commonName": "microsoft.com",
          "address": {
            "city": "Redmond",
            "countryOrRegion": "US",
            "postalCode": null,
            "postOfficeBox": null,
            "state": "WA",
            "street": null,
            "type": "unknown"
          },
          "email": null,
          "givenName": null,
          "organizationName": "Microsoft Corporation",
          "organizationUnitName": null,
          "serialNumber": null,
          "surname": null,
          "alternateName": [
            "pymes.microsoft.com",
            "mac2.microsoft.com",
            "sponsors.microsoft.com",
            "oemcommunity.microsoft.com",
            "gigjam.microsoft.com",
            "businesscentral.microsoft.com"
          ]
        },
        "issuer": {
          "commonName": "Microsoft Azure TLS Issuing CA 05",
          "address": {
            "city": null,
            "countryOrRegion": "US",
            "postalCode": null,
            "postOfficeBox": null,
            "state": null,
            "street": null,
            "type": "unknown"
          },
          "email": null,
          "givenName": null,
          "organizationName": "Microsoft Corporation",
          "organizationUnitName": null,
          "serialNumber": null,
          "surname": null,
          "alternateName": []
        }
      }
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/security-host-list-sslcertificates?view=graph-rest-1.0&accept=text/markdown)

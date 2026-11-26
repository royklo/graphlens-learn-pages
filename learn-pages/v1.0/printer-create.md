---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: 9aed1470e89cb5345e9f29edb08d0d6b7112efb3
---

# printer: create - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Create (register) a printer with the Universal Print service. This is a long-running operation and as such, it returns a [printerCreateOperation](resources/printercreateoperation) that can be used to track and verify the registration of the printer.

For help creating the required Certificate Signing Request (CSR) for creating printer, see the [CSR generation code sample](/en-us/universal-print/hardware/universal-print-oem-certificate-signing-request).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Printer.Create | Printer.FullControl.All, Printer.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
POST /print/printers/create
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the parameters.

The following table shows the parameters that can be used with this action.

| Parameter | Type | Description |
| --- | --- | --- |
| displayName | String | Required. The display name to assign to the printer. |
| manufacturer | String | Required. The manufacturer of the printer. |
| model | String | Required. The model of the printer. |
| physicalDeviceId | String | Optional. The physical device UUID of the printer. Required if the **hasPhysicalDevice** property is `true`. |
| hasPhysicalDevice | Boolean | Optional. `true` if the printer has a physical output device; otherwise, `false`. If omitted, the default value is `true`. |
| certificateSigningRequest | [printCertificateSigningRequest](resources/printcertificatesigningrequest) | Required. The X.509 Certificate Signing Request (CSR) for the certificate created and used by the printer to identify itself. |
| connectorId | String | Optional. ID of the connector acting as a proxy to the printer. |

## Response

If successful, this method returns a `202 Accepted` response code and a link to the associated [printerCreateOperation](resources/printercreateoperation) in the `Operation-Location` header.

You make a GET request to the linked URL to get the status of an ongoing printer registration. After printer registration has completed successfully, a GET request to the linked URL will contain the created printer object and registered certificate.

## Examples

### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/print/printers/create
Content-Type: application/json

{
  "displayName": "Test Printer",
  "manufacturer": "Test Printer Manufacturer",
  "model": "Test Printer Model",
  "physicalDeviceId": null,
  "hasPhysicalDevice": false,
  "certificateSigningRequest": { 
    "content": "{content}",
    "transportKey": "{sampleTransportKey}"
  },
  "connectorId": null
}
```

---

### Response

```http
HTTP/1.1 202 Accepted
Operation-Location: https://graph.microsoft.com/v1.0/print/operations/f221760a-52e8-4c11-b8c5-5dfaef3a49db
Retry-After: 5
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/printer-create?view=graph-rest-beta&accept=text/markdown)

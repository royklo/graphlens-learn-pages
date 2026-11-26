---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: 9aed1470e89cb5345e9f29edb08d0d6b7112efb3
---

# printer: create - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create (register) a printer with the Universal Print service. This is a long-running operation and as such, it returns a [printerCreateOperation](resources/printercreateoperation) that can be used to track and verify the registration of the printer.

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
| Content-type | application/json. Required. |

## Request body

In the request body, provide a JSON object with the following properties.

| Parameter | Type | Description |
| --- | --- | --- |
| displayName | String | Required. The display name to assign to the printer. |
| manufacturer | String | Required. The manufacturer of the printer. |
| model | String | Required. The model of the printer. |
| physicalDeviceId | String | Optional. The physical device UUID of the printer. Required if the `hasPhysicalDevice` property is true. |
| hasPhysicalDevice | Boolean | Optional. True if the printer has physical output device, false otherwise. If omitted, the default value is true. |
| certificateSigningRequest | [printCertificateSigningRequest](resources/printcertificatesigningrequest) | Required. The X.509 Certificate Signing Request (CSR) for the certificate created and used by the printer to identify itself. |
| connectorId | String | Optional. Id of Connector acting as proxy to the printer. |

## Response

If successful, this method returns a `202 Accepted` response code and a link to the associated [printerCreateOperation](resources/printercreateoperation) in the `Operation-Location` header.

Making a GET request to the linked URL can be used to get the status of an ongoing printer registration. Once printer registration has completed successfully, a GET request to the linked URL will contain the created printer object and registered certificate.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/print/printers/create
Content-type: application/json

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

The following example shows the response.

```http
HTTP/1.1 202 Accepted
Operation-Location: https://graph.microsoft.com/beta/print/operations/f221760a-52e8-4c11-b8c5-5dfaef3a49db
Retry-After: 5
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/printer-create?view=graph-rest-1.0&accept=text/markdown)

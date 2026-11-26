---
ms.date: 2025-10-14T00:00:00.0000000Z
updated_at: 2025-11-28T00:32:00.0000000Z
git_commit_id: a88f37ebf6f5c10fa98ff179fc1e14b4451c687a
---

# Get deployment objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve a [deployment](resources/networkaccess-deployment) log by ID that includes the status of deployment performed through the Global Secure Access services.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | NetworkAccess-Reports.Read.All | NetworkAccess.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | NetworkAccess-Reports.Read.All | NetworkAccess.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Global Secure Access Log Reader
- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
GET /networkAccess/deployments('id')
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [deployment](resources/networkaccess-deployment) object in the response body.

## Examples

### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/networkAccess/deployments('61addd7c-33ca-4737-93cc-2a3adc933562')
```

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#networkAccess/deployments",
    "requestId": "61addd7c-33ca-4737-93cc-2a3adc933562",
    "lastModifiedDateTime": "2025-01-19T21:26:35.0829571Z",
    "initiatedBy": "GSA Service account",
    "deploymentEndDateTime": "2025-01-19T21:29:39Z",
    "status": {
        "deploymentStage": "succeeded",
        "message": null
    },
    "configuration": {
        "@odata.type": "#microsoft.graph.networkaccess.deploymentConfiguration",
        "operationName": "Redistribute Forwarding Profile",
        "changeType": "forwardingProfile",
        "current": {
            "id": "e1d060bc-9ddc-4966-a31b-ca469039b589",
            "name": "Test profile"
        }
    }
}
```
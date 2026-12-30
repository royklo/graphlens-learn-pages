---
updated_at: 2026-12-29T00:40:00.0000000Z
---

# Get playbook - Microsoft Graph beta

Namespace: microsoft.graph.security.automation

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the metadata and content of a generated [playbook](resources/security-automation-playbook), including its script, test script, and documentation.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AutomationPlaybooks.Read.All | AutomationPlaybooks.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AutomationPlaybooks.Read.All | AutomationPlaybooks.ReadWrite.All |

## HTTP request

```http
GET /security/automation/playbooks/{playbookId}
```

## Path parameters

| Parameter | Type | Description |
| --- | --- | --- |
| `playbookId` | String | The GUID-formatted ID of the playbook. Required. |

## Optional query parameters

This method supports `$select` to choose which properties to return. It doesn't support `$expand`.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `200 OK` and the [microsoft.graph.security.automation.playbook](resources/security-automation-playbook).

## Examples

### Request

Get a playbook by ID to read its script, test script, and documentation.

```http
GET https://graph.microsoft.com/beta/security/automation/playbooks/9f1c8a52-6d2e-4d0b-8f1a-9e2b7c3d4e5f
```

### Response

Unlike [List playbooks](security-automationroot-list-playbooks), this response includes the playbook content as well as its metadata. The sample script logs a fixed message without analyzing the alert.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": "9f1c8a52-6d2e-4d0b-8f1a-9e2b7c3d4e5f",
  "displayName": "Log a sample message for an alert",
  "status": "active",
  "input": "alert",
  "createdDateTime": "2026-08-09T12:30:00Z",
  "createdBy": "operator@contoso.com",
  "lastModifiedDateTime": "2026-08-09T12:30:00Z",
  "lastModifiedBy": "operator@contoso.com",
  "script": "from main import PlaybookInfrastructure\n\nclass Playbook(PlaybookInfrastructure):\n    def execute_playbook(self, inputEntity) -> None:\n        print(\"Example playbook ran\")",
  "testScript": "from contextlib import redirect_stdout\nfrom io import StringIO\nfrom Playbook import Playbook\n\ndef test_playbook():\n    output = StringIO()\n    with redirect_stdout(output):\n        Playbook().execute_playbook({})\n    assert output.getvalue().strip() == \"Example playbook ran\"",
  "documentation": "Logs a fixed sample message without analyzing the alert."
}
```
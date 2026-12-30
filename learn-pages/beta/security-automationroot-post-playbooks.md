---
updated_at: 2026-12-29T00:40:00.0000000Z
---

# Create playbook - Microsoft Graph beta

Namespace: microsoft.graph.security.automation

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Save a reusable [playbook](resources/security-automation-playbook) for alerts or cases. Microsoft Graph assigns the playbook ID. Creating the playbook doesn't run its script.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AutomationPlaybooks.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AutomationPlaybooks.ReadWrite.All | Not available. |

## HTTP request

```http
POST /security/automation/playbooks
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |
| Prefer | `return=representation`. Includes the saved script, test script, and documentation in the response. Optional. |

## Request body

Supply `displayName`, `input`, and `script`. Don't supply `id` or read-only audit properties.

For display name and script constraints, see [Playbook validation](resources/security-automation-playbook#playbook-validation). An organization can store up to 100 playbooks.

| Property | Type | Description |
| --- | --- | --- |
| displayName | String | The display name of the playbook. Required. |
| documentation | String | The documentation for the playbook. |
| input | [microsoft.graph.security.automation.playbookInput](resources/security-automation-playbook#playbookinput-values) | The kind of security resource the playbook accepts. Required. |
| script | String | The script that the playbook runs. Required. |
| status | [microsoft.graph.security.automation.playbookStatus](resources/security-automation-playbook#playbookstatus-values) | The lifecycle state of the playbook. If omitted, the new playbook is `inactive`. |
| testScript | String | The script used to test the playbook. |

## Response

If successful, this method returns `201 Created`, a `Location` header, and the new [microsoft.graph.security.automation.playbook](resources/security-automation-playbook). The response contains only metadata by default. If you send `Prefer: return=representation`, the response also includes the saved `script`, `testScript`, and `documentation` and returns `Preference-Applied: return=representation`.

If another playbook already has the requested display name, the request returns `409 Conflict`.

## Examples

### Request

This example saves a playbook for alerts with a test script and documentation. The playbook logs a fixed message without analyzing the alert.

```http
POST https://graph.microsoft.com/beta/security/automation/playbooks
Content-Type: application/json

{
  "displayName": "Log a sample message for an alert",
  "input": "alert",
  "script": "from main import PlaybookInfrastructure\n\nclass Playbook(PlaybookInfrastructure):\n    def execute_playbook(self, inputEntity) -> None:\n        print(\"Example playbook ran\")",
  "testScript": "from contextlib import redirect_stdout\nfrom io import StringIO\nfrom Playbook import Playbook\n\ndef test_playbook():\n    output = StringIO()\n    with redirect_stdout(output):\n        Playbook().execute_playbook({})\n    assert output.getvalue().strip() == \"Example playbook ran\"",
  "documentation": "Logs a fixed sample message without analyzing the alert.",
  "status": "active"
}
```

### Response

`201 Created` confirms that the playbook was saved. The response includes the assigned playbook ID, which you can use to [start an execution](security-automation-playbook-post-executions).

```http
HTTP/1.1 201 Created
Location: https://graph.microsoft.com/beta/security/automation/playbooks/9f1c8a52-6d2e-4d0b-8f1a-9e2b7c3d4e5f
Content-Type: application/json

{
  "id": "9f1c8a52-6d2e-4d0b-8f1a-9e2b7c3d4e5f",
  "displayName": "Log a sample message for an alert",
  "status": "active",
  "input": "alert",
  "createdDateTime": "2026-08-09T12:30:00Z",
  "createdBy": "operator@contoso.com",
  "lastModifiedDateTime": "2026-08-09T12:30:00Z",
  "lastModifiedBy": "operator@contoso.com"
}
```
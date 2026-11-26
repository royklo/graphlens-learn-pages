---
ms.date: 2026-07-20T00:00:00.0000000Z
updated_at: 2026-11-10T23:40:00.0000000Z
git_commit_id: 63ee6155ea0513c814081f2ba1d1f35f66a59046
---

# List customFields - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security.caseManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the [customFieldDefinition](resources/security-casemanagement-customfielddefinition) objects that make up the custom-field (blank-form) schema for a [caseTypeConfiguration](resources/security-casemanagement-casetypeconfiguration).

The **customFieldDefinition** type is abstract. Each returned object is one of the following derived types, differentiated by `@odata.type`: [stringCustomFieldDefinition](resources/security-casemanagement-stringcustomfielddefinition), [numberCustomFieldDefinition](resources/security-casemanagement-numbercustomfielddefinition), [dateTimeCustomFieldDefinition](resources/security-casemanagement-datetimecustomfielddefinition), or [optionsCustomFieldDefinition](resources/security-casemanagement-optionscustomfielddefinition).

When creating or updating a case, use each definition's **displayName**, not its **id**, as the dynamic property name in **customFields**. The name must match exactly one definition. Map the definition type to the required typed object by using the [custom field value mapping](resources/security-casemanagement-customfieldvalues#custom-field-value-mapping).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CaseManagement.Read.All | CaseManagement.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CaseManagement.Read.All | CaseManagement.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This API supports the following built-in roles:

- Global Reader
- Security Reader
- Security Operator
- Security Administrator

## HTTP request

```http
GET /security/caseManagement/caseTypeConfigurations/{caseTypeConfigurationId}/customFields
```

## Optional query parameters

This method supports the `$count`, `$filter`, `$orderby`, `$select`, and `$top` OData query parameters. The `$skip` query parameter isn't supported. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [customFieldDefinition](resources/security-casemanagement-customfielddefinition) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/security/caseManagement/caseTypeConfigurations/incidentCase/customFields
```

---

### Response

The following example shows the response. It returns a heterogeneous collection; each item includes its `@odata.type`.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#security/caseManagement/caseTypeConfigurations('incidentCase')/customFields",
  "value": [
    {
      "@odata.type": "#microsoft.graph.security.caseManagement.stringCustomFieldDefinition",
      "id": "6f5a8fae-3071-4fbe-c265-9d0e1f2a3b45",
      "displayName": "Reference",
      "description": "External reference number",
      "isRequired": false,
      "isDisabled": false,
      "defaultValue": null
    },
    {
      "@odata.type": "#microsoft.graph.security.caseManagement.optionsCustomFieldDefinition",
      "id": "7a6b90bf-4182-4acf-d376-0e1f2a3b4c56",
      "displayName": "Severity",
      "description": "Case severity",
      "isRequired": true,
      "isDisabled": false,
      "options": ["low", "medium", "high"],
      "defaultValues": ["medium"]
    }
  ]
}
```
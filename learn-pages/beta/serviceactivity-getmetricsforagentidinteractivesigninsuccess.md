---
ms.date: 2026-10-22T00:00:00.0000000Z
updated_at: 2026-11-13T00:36:00.0000000Z
git_commit_id: 30c9a59ceab0eadd67479b54ac41176e36975d3a
---

# serviceActivity: getMetricsForAgentIdInteractiveSignInSuccess - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve the number of completed interactive sign-ins by Agent IDs during a specified time period.

In Agent ID interactive sign-ins, the agent signs in on behalf of a human user with delegated permissions to perform an action for that user. These sign-ins are distinct from Agent ID autonomous sign-ins, in which agents sign in and act as themselves.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Reports.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Reports.Read.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Reports Reader
- Security Reader
- Security Administrator
- Security Operator

## HTTP request

```http
GET /reports/serviceActivity/getMetricsForAgentIdInteractiveSignInSuccess(inclusiveIntervalStartDateTime={inclusiveIntervalStartDateTime},exclusiveIntervalEndDateTime={exclusiveIntervalEndDateTime})
```

## Function parameters

In the request URL, provide the following query parameters with values.

| Parameter | Type | Description |
| --- | --- | --- |
| aggregationIntervalInMinutes | Int32 | Aggregation interval in minutes. The default value is `15`, which sets the data to be aggregated into 15-minute sets. Allowed values are `5`, `10`, `15`, and `30`. Optional. |
| exclusiveIntervalEndDateTime | DateTimeOffset | Set the ending date and time in UTC. Required. |
| inclusiveIntervalStartDateTime | DateTimeOffset | Set the starting date and time in UTC. The earliest start time allowed is 30 days in the past. Required. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | \*\*\*\*\*\* Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a [serviceActivityValueMetric](resources/serviceactivityvaluemetric) collection in the response body.

## Examples

### Example 1: Get interactive sign-in success metrics

#### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/reports/serviceActivity/getMetricsForAgentIdInteractiveSignInSuccess(inclusiveIntervalStartDateTime=2023-01-01T00:00:00Z,exclusiveIntervalEndDateTime=2023-01-01T00:30:00Z,aggregationIntervalInMinutes=10)
```

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#Collection(microsoft.graph.serviceActivityValueMetric)",
  "value": [
    {
      "intervalStartDateTime": "2023-01-01T00:00:00Z",
      "value": 4
    },
    {
      "intervalStartDateTime": "2023-01-01T00:10:00Z",
      "value": 5
    },
    {
      "intervalStartDateTime": "2023-01-01T00:20:00Z",
      "value": 4
    }
  ]
}
```
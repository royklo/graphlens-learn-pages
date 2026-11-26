---
ms.date: 2024-08-08T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Update plannerPlanConfiguration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [plannerPlanConfiguration](resources/plannerplanconfiguration) object and its [plannerPlanConfigurationLocalization](resources/plannerplanconfigurationlocalization) collection for a [businessScenario](resources/businessscenario).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | BusinessScenarioConfig.ReadWrite.OwnedBy | BusinessScenarioConfig.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | BusinessScenarioConfig.ReadWrite.OwnedBy | Not available. |

## HTTP request

For the plan configuration based on a business scenario ID:

```http
PATCH /solutions/businessScenarios/{businessScenarioId}/planner/planConfiguration
```

For the plan configuration based on the unique name of a business scenario:

```http
PATCH /solutions/businessScenarios(uniqueName='{uniqueName}')/planner/planConfiguration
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
| defaultLanguage | String | The language that should be used for creating plans when no language has been specified. |
| buckets | [plannerPlanConfigurationBucketDefinition](resources/plannerplanconfigurationbucketdefinition) collection | Buckets available in the plan. |
| localizations | [plannerPlanConfigurationLocalization](resources/plannerplanconfigurationlocalization) collection | Localized names for the plan configuration. |

## Response

If successful, this method returns a `200 OK` response code and an updated [plannerPlanConfiguration](resources/plannerplanconfiguration) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/solutions/businessScenarios/c5d514e6c6864911ac46c720affb6e4d/planner/planConfiguration
Content-Type: application/json

{
  "defaultLanguage": "en-us",
  "buckets": [
    {
      "externalBucketId": "deliveryBucket"
    },
    {
      "externalBucketId": "storePickupBucket"
    },
    {
      "externalBucketId": "specialOrdersBucket"
    },
    {
      "externalBucketId": "returnProcessingBucket"
    }
  ],
  "localizations": [
    {
      "id": "en-us",
      "languageTag": "en-us",
      "planTitle": "Order Tracking",
      "buckets": [
        {
          "externalBucketId": "deliveryBucket",
          "name": "Deliveries"
        },
        {
          "externalBucketId": "storePickupBucket",
          "name": "Pickup"
        },
        {
          "externalBucketId": "specialOrdersBucket",
          "name": "Special Orders"
        },
        {
          "externalBucketId": "returnProcessingBucket",
          "name": "Customer Returns"
        }
      ]
    },
    {
      "id": "es-es",
      "languageTag": "es-es",
      "planTitle": "Seguimiento de pedidos",
      "buckets": [
        {
          "externalBucketId": "deliveryBucket",
          "name": "Entregas"
        },
        {
          "externalBucketId": "storePickupBucket",
          "name": "Recogida"
        },
        {
          "externalBucketId": "specialOrdersBucket",
          "name": "Pedidos especiales"
        },
        {
          "externalBucketId": "specialOrdersBucket",
          "name": "Devoluciones de clientes"
        }
      ]
    }
  ]
}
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
  "@odata.type": "#microsoft.graph.plannerPlanConfiguration",
  "id": "afdd911ee3db44b69cc28373a6192e94",
  "defaultLanguage": "en-us",
  "buckets": [
    {
      "externalBucketId": "deliveryBucket"
    },
    {
      "externalBucketId": "storePickupBucket"
    },
    {
      "externalBucketId": "specialOrdersBucket"
    },
    {
      "externalBucketId": "returnProcessingBucket"
    }
  ],
  "localizations": [
    {
      "id": "en-us",
      "languageTag": "en-us",
      "planTitle": "Order Tracking",
      "buckets": [
        {
          "externalBucketId": "deliveryBucket",
          "name": "Deliveries"
        },
        {
          "externalBucketId": "storePickupBucket",
          "name": "Pickup"
        },
        {
          "externalBucketId": "specialOrdersBucket",
          "name": "Special Orders"
        },
        {
          "externalBucketId": "returnProcessingBucket",
          "name": "Customer Returns"
        }
      ]
    },
    {
      "id": "es-es",
      "languageTag": "es-es",
      "planTitle": "Seguimiento de pedidos",
      "buckets": [
        {
          "externalBucketId": "deliveryBucket",
          "name": "Entregas"
        },
        {
          "externalBucketId": "storePickupBucket",
          "name": "Recogida"
        },
        {
          "externalBucketId": "specialOrdersBucket",
          "name": "Pedidos especiales"
        },
        {
          "externalBucketId": "specialOrdersBucket",
          "name": "Devoluciones de clientes"
        }
      ]
    }
  ]
}
```
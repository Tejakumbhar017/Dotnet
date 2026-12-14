# DecoratorShop.Api: Decorator pattern in an e-commerce Web API

ASP.NET Core 8 Web API that places orders and notifies the customer by
**Email, SMS, Slack and Facebook**, using the **Decorator (Wrapper)** pattern.
Same example as the presentation.

## Run
```bash
cd DecoratorShop.Api
dotnet run
```
Open http://localhost:5080/swagger (or use `requests.http`).

## Pattern map
| Pattern role        | Class                              |
|---------------------|------------------------------------|
| Component           | `INotifier`                        |
| Concrete Component  | `EmailNotifier`                    |
| Base Decorator      | `BaseNotifierDecorator`            |
| Concrete Decorators | `SmsDecorator`, `SlackDecorator`, `FacebookDecorator` |
| Client              | `OrderService` (via `NotifierFactory`) |

## Try it
`POST /api/orders`
```json
{ "items": [ { "productId": 1, "quantity": 1 } ], "channels": ["sms", "slack"] }
```
Response (trimmed):
```json
{
  "decoratorStructure": "SlackDecorator(SmsDecorator(EmailNotifier))",
  "deliveries": [ { "channel": "Email" }, { "channel": "SMS" }, { "channel": "Slack" } ]
}
```
Deliveries are in the **execution order**: the call goes inward, work finishes inside-out.

## Why it is a good showcase
- Channels are chosen **per request at runtime**; no `EmailSmsSlackNotifier` classes.
- Adding Facebook took **one** new class (`FacebookDecorator`) plus one `case` in the factory.
- `OrderService` only knows `INotifier`.

Notes: in-memory data, and channels only record deliveries (no real SMTP/SMS/Slack calls).

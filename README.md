# Airbox ASP.NET example

Send and receive WhatsApp and Instagram messages with [Airbox](https://airboxhq.dev) from an ASP.NET Core minimal API: one REST API for both. The example sends on WhatsApp. To send on Instagram, set `channel` to `instagram` and `to` to the `from` of the customer's message.

## Run it

1. Get a test key: sign up at [app.airboxhq.dev/signup](https://app.airboxhq.dev/signup). A test key sends to a simulator, so nothing reaches a real phone.
2. Put it in the environment:

   ```bash
   export AIRBOX_API_KEY=your-test-key
   ```

3. Start the server, on .NET 8 or later:

   ```bash
   dotnet run
   ```

Then send a message:

```bash
curl -X POST http://localhost:5000/send-text
```

## Receive webhooks

Customers' replies come to `/webhooks`. On the Webhook page of your Airbox account set `https://<your-host>/webhooks`, then copy the signing secret into `AIRBOX_WEBHOOK_SECRET` in the environment. The route is in `Program.cs`. It checks the signature with the SDK and logs each message.

## Docs

The [docs](https://airboxhq.dev/docs) cover every call, and [llms-full.txt](https://airboxhq.dev/llms-full.txt) gives a coding agent the whole API in one file.

- [Quickstart](https://airboxhq.dev/docs/quickstart) and [test mode](https://airboxhq.dev/docs/test-mode).
- [The .NET SDK's page](https://airboxhq.dev/docs/sdks/dotnet): every call with its endpoint.
- [Webhooks](https://airboxhq.dev/docs/webhooks): events, signatures and retries.
- [Connecting a client](https://airboxhq.dev/docs/connecting).

## License

MIT

using Microsoft.Azure.Cosmos;
using static Microsoft.Azure.Cosmos.Container;

string endpoint = "<cosmos-endpoint>";
string key = "<cosmos-key>"; 

CosmosClient client = new CosmosClient(endpoint, key);

Container sourceContainer = client.GetContainer("cosmicworks", "products");
Container leaseContainer  = client.GetContainer("cosmicworks", "productslease");

// Delegate: receives each batch of changes with context, the changed items, and a cancellation token.
// ChangeFeedProcessorContext provides request charge, session token, and diagnostics for the batch.
static async Task HandleChangesAsync(
    ChangeFeedProcessorContext context,
    IReadOnlyCollection<Product> changes,
    CancellationToken cancellationToken)
{
    Console.WriteLine($"START\tHandling batch of changes...");
    Console.WriteLine($"       Lease token : {context.LeaseToken}");
    Console.WriteLine($"       RU consumed : {context.Headers.RequestCharge}");

    foreach (Product product in changes)
    {
        await Console.Out.WriteLineAsync(
            $"Detected Operation:\t[{product.id}]\t{product.name}");
    }

    Console.WriteLine("DONE\tBatch processed.");
}

// Build the Change Feed Processor using the fluent builder pattern
ChangeFeedProcessor processor = sourceContainer
    .GetChangeFeedProcessorBuilder<Product>(
        processorName: "productsProcessor",
        onChangesDelegate: HandleChangesAsync)
    .WithInstanceName("consoleApp")
    .WithLeaseContainer(leaseContainer)
    .Build();

await processor.StartAsync();

Console.WriteLine("RUN\tListening for changes...");
Console.WriteLine("Press any key to stop");
Console.ReadKey();

await processor.StopAsync();

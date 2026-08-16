using System;
using Azure.Data.Tables;
using Azure.Storage.Queues.Models;
using EnrolmentProcessor.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace EnrolmentProcessor;

public class EnrolmentQueueHandler
{
    private readonly ILogger<EnrolmentQueueHandler> _logger;
    private readonly TableServiceClient _tableServiceClient;    
    private readonly TableClient _tableClient;

    public EnrolmentQueueHandler(ILogger<EnrolmentQueueHandler> logger, TableServiceClient tableServiceClient)
    {
        _logger = logger;
        _tableServiceClient = tableServiceClient;
        _tableServiceClient.CreateTableIfNotExists("Enrolment");
        _tableClient = _tableServiceClient.GetTableClient("Enrolment");
    }

    //this is the public name of the function
    [Function(nameof(EnrolmentQueueHandler))]
    //method can be called whatever you want
    //QueueTrigger attribute requires the queue name and name of your connection string
    public void Run([QueueTrigger("course-enrollment-queue", Connection = "AzureStorage")] QueueMessage message)
    {
        _logger.LogInformation("C# Queue trigger function processed: {messageText}", message.MessageText);

        //converting the message text from json to an Enrolment object
        var newEnrolment =  System.Text.Json.JsonSerializer.Deserialize<Enrolment>(message.MessageText);

        if (newEnrolment != null)
        {
            newEnrolment.PartitionKey = newEnrolment.StudentId;
            newEnrolment.RowKey = newEnrolment.EnrolmentId;
            _tableClient.AddEntity(newEnrolment);
        }
    }
}
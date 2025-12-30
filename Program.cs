using Amazon.Lambda;
using Amazon.Lambda.Model;
using System;


public class Program
{
    public static async Task Main(string[] args)
    {
        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Console.Title = "AWS_Lambda_Invoker";
        Console.WriteLine("Invoking AWS Lambda Function...");
        
        var lambdaClient = new AmazonLambdaClient();
        var request = new InvokeRequest
        {
            FunctionName = "YourLambdaFunctionName", // Replace with your Lambda function name
            Payload = "\"Hello from Console App!\""
        };
        try
        {
            var response = await lambdaClient.InvokeAsync(request);
            using var reader = new System.IO.StreamReader(response.Payload);
            var responsePayload = await reader.ReadToEndAsync();
            Console.WriteLine("Lambda Response: " + responsePayload);
        }
        catch (Exception ex)
        {
            Console.Beep();
            Console.WriteLine("Error invoking Lambda function: " + ex.Message);
        }
    }
}
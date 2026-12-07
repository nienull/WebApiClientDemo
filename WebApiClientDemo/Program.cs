using Grpc.Net.Client;
using Newtonsoft.Json;
using WebApiClientDemo.Models;
using WebApiClientDemo.Protos;

HttpClient _httpClient = new HttpClient();

using var channel = GrpcChannel.ForAddress("https://localhost:7101");

var client = new Database.DatabaseClient(channel);

var course2 = new WebApiClientDemo.Protos.Course
{
    Name = "Datastruktur",
    TeacherId = 2,
    MainCourseId = 2
};

var request = new AddCourseRequest
{
    Course = course2
};

var response = await client.AddCourseAsync(request);

Console.WriteLine(response.Message);
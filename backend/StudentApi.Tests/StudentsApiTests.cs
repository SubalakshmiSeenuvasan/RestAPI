using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using StudentApi.Models;

namespace StudentApi.Tests;

public class StudentsApiTests : IClassFixture<StudentsApiTests.Factory>
{
    public class Factory : WebApplicationFactory<Program>
    {
        private readonly string _db = Path.Combine(Path.GetTempPath(), $"students-{Guid.NewGuid():N}.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:Default"] = $"Data Source={_db}" }));
    }

    private readonly HttpClient _client;

    public StudentsApiTests(Factory factory) => _client = factory.CreateClient();

    private static object Body(string email = "t@example.com", int age = 30, string name = "Test", string course = "Go") =>
        new { name, email, course, age };

    [Fact]
    public async Task GetAll_ReturnsSeededStudents()
    {
        var list = await _client.GetFromJsonAsync<List<Student>>("/api/students");
        Assert.Contains(list!, s => s.Email == "arun@example.com");
        Assert.Contains(list!, s => s.Email == "pavi@example.com");
        Assert.Contains(list!, s => s.Email == "sankar@example.com");
    }

    [Fact]
    public async Task GetById_Invalid_Returns404() =>
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/students/9999")).StatusCode);

    [Fact]
    public async Task Post_Creates201_AndIsRetrievable()
    {
        var res = await _client.PostAsJsonAsync("/api/students", Body("create@example.com"));
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var created = await res.Content.ReadFromJsonAsync<Student>();
        Assert.True(created!.Id > 0);
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync($"/api/students/{created.Id}")).StatusCode);
    }

    [Theory]
    [InlineData("", "a@example.com", "Go", 30)]
    [InlineData("N", "not-an-email", "Go", 30)]
    [InlineData("N", "b@example.com", "", 30)]
    [InlineData("N", "c@example.com", "Go", 15)]
    [InlineData("N", "d@example.com", "Go", 101)]
    public async Task Post_InvalidData_Returns400(string name, string email, string course, int age) =>
        Assert.Equal(HttpStatusCode.BadRequest,
            (await _client.PostAsJsonAsync("/api/students", Body(email, age, name, course))).StatusCode);

    [Fact]
    public async Task Post_DuplicateEmail_Returns409()
    {
        await _client.PostAsJsonAsync("/api/students", Body("dup@example.com"));
        var res = await _client.PostAsJsonAsync("/api/students", Body("DUP@example.com"));
        Assert.Equal(HttpStatusCode.Conflict, res.StatusCode);
    }

    [Fact]
    public async Task Put_UpdatesStudent_And_Errors()
    {
        var created = await (await _client.PostAsJsonAsync("/api/students", Body("put@example.com")))
            .Content.ReadFromJsonAsync<Student>();
        var url = $"/api/students/{created!.Id}";

        Assert.Equal(HttpStatusCode.NoContent, (await _client.PutAsJsonAsync(url, Body("put@example.com", 40, "New", "Rust"))).StatusCode);
        var got = await _client.GetFromJsonAsync<Student>(url);
        Assert.Equal("New", got!.Name);
        Assert.Equal(40, got.Age);

        Assert.Equal(HttpStatusCode.NotFound, (await _client.PutAsJsonAsync("/api/students/9999", Body())).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.PutAsJsonAsync(url, Body(age: 5))).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await _client.PutAsJsonAsync(url, Body("arun@example.com"))).StatusCode);
    }

    [Fact]
    public async Task Delete_Removes_ThenGetReturns404()
    {
        var created = await (await _client.PostAsJsonAsync("/api/students", Body("del@example.com")))
            .Content.ReadFromJsonAsync<Student>();
        var url = $"/api/students/{created!.Id}";
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.DeleteAsync(url)).StatusCode);
    }
}

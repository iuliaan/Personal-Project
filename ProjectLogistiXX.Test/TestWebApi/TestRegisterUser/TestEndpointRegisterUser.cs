using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using ProjectLogistiXX.Application.Abstraction.Users.Register;
using ProjectLogistiXX.Domain.Abstraction.Enums;
using System.Net;
using System.Net.Http.Json;

namespace ProjectLogistiXX.Test.TestWebApi.TestRegisterUser
{
    public sealed class TestEndpointRegisterUser : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public TestEndpointRegisterUser(TestWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClientWithRole(UserRole.Admin);
        }

        [Fact]
        public async Task RegisterUser_Should_Return_Created()
        {
            var request = new
            {
                username = "created_user",
                FirstName = "Created",
                LastName = "User",
                Email = "created.user@example.com",
                PhoneNumber = "0747081228",
                Password = "SecurePassword123!",
                Address = new AddressDto(
                    "Strada Exemplu 123",
                    "Bucharest",
                    "Bucharest",
                    "Romania"
                ),
                Role = 1
            };

            var response = await _client.PostAsJsonAsync("/users/register", request);

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            response.Headers.Location.Should().NotBeNull();
        }

        [Fact]
        public async Task RegisterUser_WithoutToken_Should_Return_Unauthorized()
        {
            var anonymousClient = _factory.CreateClient();

            var request = new
            {
                Username = "anon_user",
                FirstName = "test",
                LastName = "example",
                Email = "forbidden@example.com",
                PhoneNumber = "0753000002",
                Password = "SecurePassword123!",
                Address = new AddressDto(
                         "Strada Exemplu 2",
                         "Bucharest",
                         "Bucharest",
                         "Romania"
                ),
                Role = 1
            };

            var response = await anonymousClient.PostAsJsonAsync("/users/register", request);

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task RegisterUser_WithUserRole_Should_Return_Forbidden()
        {
            var userClient = _factory.CreateClientWithRole(UserRole.User);

            var request = new
            {
                Username = "forbidden_user",
                FirstName = "Test",
                LastName = "Forbidden",
                Email = "forbidden@example.com",
                PhoneNumber = "0753000002",
                Password = "SecurePassword123!",
                Address = new AddressDto(
                    "Strada Exemplu 2",
                    "Bucharest",
                    "Bucharest",
                    "Romania"
                ),
                Role = 1
            };

            var response = await userClient.PostAsJsonAsync("/users/register", request);

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task RegisterUser_Should_Return_Conflict_When_Email_Already_Exists()
        {
            var request = RegisterRequestBuilder.Create().Build();

            var requestForAnotherUser = RegisterRequestBuilder.Create().Build();

            await _client.PostAsJsonAsync("/users/register", request);

            var response = await _client.PostAsJsonAsync("/users/register", requestForAnotherUser);

            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]

        public async Task RegisterUser_Should_Return_Invalidation_When_Username_Is_Invalid()
        {
            var request = RegisterRequestBuilder.Create()
                .WithUsername(string.Empty)
                .Build();

            var response = await _client.PostAsJsonAsync("/users/register", request);
            var content = await response.Content.ReadAsStringAsync();
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            content.Should().Contain("Please specify a username");
            problem.Should().NotBeNull();
            problem.Status.Should().Be(400);

        }

        [Fact]

        public async Task RegisterUser_Should_Return_Invalidation_When_PhoneNumber_Is_Invalid_And_Email_ExistedAlready()
        {
            var firstRequest = RegisterRequestBuilder.Create().Build();
            var secondRequest = RegisterRequestBuilder.Create()
                .WithPhoneNumber("+074536320aa81")
                .Build();

            await _client.PostAsJsonAsync("/users/register", firstRequest);

            var response = await _client.PostAsJsonAsync("/users/register", secondRequest);

            var content = await response.Content.ReadAsStringAsync();

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            content.Should().Contain("Numarul de telefon nu poate contine litere sau simboluri");
        }
    }
}

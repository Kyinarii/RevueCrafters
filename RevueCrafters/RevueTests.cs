using RestSharp;
using RestSharp.Authenticators;
using RevueCrafters.Models;
using System.Net;
using System.Text.Json;

namespace RevueCrafters
{
    [TestFixture]
    public class RevueTests
    {
        private const string BaseUrl = "http://144.91.123.158:91";
        private const string Email = "Krasimir@example.com";
        private const string Password = "AngelovKrasimir";

        private RestClient client;
        private static string lastCreatedRevueId;

        [OneTimeSetUp]
        public void Setup()
        {
            string token = GetJwtToken(Email, Password);

            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };

            client = new RestClient(options);
        }

        private string GetJwtToken(string email, string password)
        {
            var loginClient = new RestClient(BaseUrl);

            var request = new RestRequest("/api/User/Authentication", Method.Post);
            request.AddJsonBody(new { email, password });

            var response = loginClient.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed.");

            var json = JsonSerializer.Deserialize<JsonElement>(response.Content);
            return json.GetProperty("accessToken").GetString();
        }

        [Test, Order(1)]
        public void CreateRevue_WithRequiredFields_ShouldReturnSuccess()
        {
            var revue = new RevueDTO
            {
                Title = "New Revue " + Guid.NewGuid(),
                Description = "Test revue description",
                Url = ""
            };

            var request = new RestRequest("/api/Revue/Create", Method.Post);
            request.AddJsonBody(revue);

            var response = client.Execute(request);
            var body = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(body.Msg, Is.EqualTo("Successfully created!"));
        }

        [Test, Order(2)]
        public void GetAllRevues_ShouldReturnNonEmptyArray()
        {
            var request = new RestRequest("/api/Revue/All", Method.Get);

            var response = client.Execute(request);
            var revues = JsonSerializer.Deserialize<List<ApiResponseDTO>>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(revues, Is.Not.Null.And.Not.Empty);

            lastCreatedRevueId = revues.Last().RevueId;
        }

        [Test, Order(3)]
        public void EditLastRevue_ShouldReturnSuccess()
        {
            var revue = new RevueDTO
            {
                Title = "Edited Revue " + Guid.NewGuid(),
                Description = "Edited revue description",
                Url = ""
            };

            var request = new RestRequest("/api/Revue/Edit", Method.Put);
            request.AddQueryParameter("revueId", lastCreatedRevueId);
            request.AddJsonBody(revue);

            var response = client.Execute(request);
            var body = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(body.Msg, Is.EqualTo("Edited successfully"));
        }

        [Test, Order(4)]
        public void DeleteEditedRevue_ShouldReturnSuccess()
        {
            var request = new RestRequest("/api/Revue/Delete", Method.Delete);
            request.AddQueryParameter("revueId", lastCreatedRevueId);

            var response = client.Execute(request);
            var body = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(body.Msg, Is.EqualTo("The revue is deleted!"));
        }

        [Test, Order(5)]
        public void CreateRevue_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var revue = new RevueDTO
            {
                Title = "",
                Description = "",
                Url = ""
            };

            var request = new RestRequest("/api/Revue/Create", Method.Post);
            request.AddJsonBody(revue);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public void EditNonExistingRevue_ShouldReturnNotFound()
        {
            var revue = new RevueDTO
            {
                Title = "Non-existing Revue",
                Description = "Non-existing revue description",
                Url = ""
            };

            var request = new RestRequest("/api/Revue/Edit", Method.Put);
            request.AddQueryParameter("revueId", "123");
            request.AddJsonBody(revue);

            var response = client.Execute(request);
            var body = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(body.Msg, Is.EqualTo("There is no such revue!"));
        }

        [Test, Order(7)]
        public void DeleteNonExistingRevue_ShouldReturnNotFound()
        {
            var request = new RestRequest("/api/Revue/Delete", Method.Delete);
            request.AddQueryParameter("revueId", "123");

            var response = client.Execute(request);
            var body = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(body.Msg, Is.EqualTo("There is no such revue!"));
        }

        [OneTimeTearDown]
        public void Cleanup()
        {
            client?.Dispose();
        }
    }
}

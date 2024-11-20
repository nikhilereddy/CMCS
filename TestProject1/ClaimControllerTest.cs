using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Collections.Generic;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;
using TaskOneDraft.Areas.Identity.Data;
using TaskOneDraft.Controllers;
using TaskOneDraft.Models;
using Xunit;

namespace TestProject1
{
    public class ClaimsControllerTest
    {
        private readonly ClaimsController _controller;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly Mock<IWebHostEnvironment> _mockEnv;

        public ClaimsControllerTest()
        {
            // Set up in-memory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TaskOneDraft")
                .Options;

            _context = new ApplicationDbContext(options);

            // Set up the real UserManager with in-memory storage
            var userStore = new UserStore<ApplicationUser>(_context);
            var userManagerOptions = new IdentityOptions();
            _userManager = new UserManager<ApplicationUser>(
                userStore,
                null,
                new PasswordHasher<ApplicationUser>(),
                new IUserValidator<ApplicationUser>[0],
                new IPasswordValidator<ApplicationUser>[0],
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                null,
                null
            );

            // Mock the hosting environment
            _mockEnv = new Mock<IWebHostEnvironment>();
            _mockEnv.Setup(env => env.WebRootPath).Returns("C:\\fakepath");

            // Seed a test user in the database
            var testUser = new ApplicationUser
            {
                Id = "123",
                Email = "john.smith@example.com",
                UserName = "john.smith@example.com"
            };
            _userManager.CreateAsync(testUser).Wait();

            // Initialize the controller with the real context, user manager, and mocks
            _controller = new ClaimsController(_context, _mockEnv.Object, _userManager);

            // Set up fake user for HttpContext
            var userClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "123"),
                new Claim(ClaimTypes.Name, "TestUser")
            };
            var claimsIdentity = new ClaimsIdentity(userClaims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            // Set HttpContext.User
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = claimsPrincipal
                }
            };
        }

        [Fact]
        public async Task ClaimsPost_ValidModelWithFile_RedirectToSummary()
        {
            // Arrange: Prepare a valid claim
            var claims = new Claims
            {
                LecturerID = "123",
                FirstName = "David",
                LastName = "Mason",
                ClaimsPeriodStart = DateTime.Now.AddDays(-7),
                ClaimsPeriodEnd = DateTime.Now,
                HoursWorked = 5,
                RateHour = 5,
                TotalAmount = 25, // Calculated value
                DescriptionOfWork = "Testing Db entry",
                SupportingDocuments = "test_file_123", // Mock supporting document identifier
                UserID = "123",
                ClaimStatus = "Pending",
                DateSubmitted = DateTime.Now
            };

            // Mock the uploaded file
            var mockFile = new Mock<IFormFile>();

            // Set up the stream with a known length and content
            var content = "This is a test file.";
            var fileName = "test.pdf";
            var memoryStream = new MemoryStream();
            var writer = new StreamWriter(memoryStream);
            writer.Write(content);
            writer.Flush();
            memoryStream.Position = 0;

            // Set up the mock properties
            mockFile.Setup(f => f.FileName).Returns(fileName);
            mockFile.Setup(f => f.Length).Returns(memoryStream.Length);
            mockFile.Setup(f => f.OpenReadStream()).Returns(memoryStream);
            mockFile.Setup(f => f.ContentType).Returns("application/pdf");
            mockFile.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), default))
                    .Returns<Stream, CancellationToken>((stream, cancellationToken) => memoryStream.CopyToAsync(stream, cancellationToken));

            // Act
            var result = await _controller.Claims(claims, mockFile.Object);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Summary", redirectResult.ActionName); // Assert that the redirection goes to Summary

            // Check that the claim was added to the database
            Assert.Equal(2, _context.Claims.Count());
        }
    }
}
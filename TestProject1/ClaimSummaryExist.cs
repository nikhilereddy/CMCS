using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Threading.Tasks;
using TaskOneDraft.Areas.Identity.Data;
using TaskOneDraft.Controllers;
using TaskOneDraft.Models;
using Xunit;

namespace TestProject1
{
    public class ClaimsSummaryTest
    {
        private readonly ClaimsController _controller;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly Mock<IWebHostEnvironment> _mockEnv;

        public ClaimsSummaryTest()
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

            // Initialize the ClaimsController with dependencies
            _controller = new ClaimsController(_context, _mockEnv.Object, _userManager);
        }

        [Fact]
        public async Task Summary_ReturnsClaim_WhenClaimExists()
        {
            // Arrange
            var claim = new Claims
            {
                ID = 1,
                LecturerID = "Lecturer123",
                FirstName = "Alex", // Add the missing property
                LastName = "Mason",    // Add the missing property
                UserID = "User123",  // Add the missing property
                SupportingDocuments = "document.pdf", // Add the missing property
                HoursWorked = 10,
                RateHour = 50,
                ClaimStatus = "Approved"
            };

            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.Summary(1);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Claims>(viewResult.Model);
            Assert.Equal(1, model.ID);
            Assert.Equal("Lecturer123", model.LecturerID);
            Assert.Equal("Alex", model.FirstName); // Assert the new property
            Assert.Equal("Mason", model.LastName);   // Assert the new property
            Assert.Equal("User123", model.UserID);  // Assert the new property
            Assert.Equal("document.pdf", model.SupportingDocuments); // Assert the new property
            Assert.Equal(10, model.HoursWorked);
            Assert.Equal(50, model.RateHour);
            Assert.Equal("Approved", model.ClaimStatus);
        }


       
    }
}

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
    public class ClaimsSummaryDoesNotExistTest
    {
        private readonly ClaimsController _controller;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly Mock<IWebHostEnvironment> _mockEnv;

        public ClaimsSummaryDoesNotExistTest()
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
        public async Task Summary_ReturnsNotFound_WhenClaimDoesNotExist()
        {
            // Act
            var result = await _controller.Summary(99); // Claim ID 99 does not exist

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}

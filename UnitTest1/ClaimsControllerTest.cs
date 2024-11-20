using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Reflection;
using TaskOneDraft.Areas.Identity.Data;

namespace UnitTest1
{

    public class ClaimsControllerTest
    {
       
        //Fact---sets  a method as a unit test
        //AAA--->ARRANGE ,ACT,ASSERT

        //PRE SETUP
        private readonly ClaimsControllerTest _controller;
        private readonly ApplicationDbContext _context;

        private readonly Mock<IWebHostEnvironment> _mockEnv;



        public ClaimsControllerTests()
        {
            //set up in memory db
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(databaseName: "TaskOneDraft")
                    .Options;

            _context = new ApplicationDbContext(options);
            //mock the ef enviroment
            _mockEnv = new Mock<IWebHostEnvironment>();
            _mockEnv
        }
    }

    
}
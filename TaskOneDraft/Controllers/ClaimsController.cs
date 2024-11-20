using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskOneDraft.Areas.Identity.Data;
using TaskOneDraft.Models;

namespace TaskOneDraft.Controllers
{
    public class ClaimsController : Controller
    {

        //variables for db and hosting

        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly UserManager<ApplicationUser> _userManager;

        public ClaimsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            this.webHostEnvironment = webHostEnvironment;
            _userManager = userManager;     
        }

        //http get
        [HttpGet]

      

        public IActionResult Claims()
        {
            return View();
        }

     //   [Authorize(Roles ="Admin")]

        public async Task<IActionResult> List()
        {
            var claims = await _context.Claims.ToListAsync();
            return View(claims);//ensure this mathces the naem of uour view
        }


       
        [HttpPost]
        public async Task<IActionResult> Claims(Claims claims, IFormFile supportingDocument)
        {
            Console.WriteLine("Claims action called"); // Log action call

            string id = User.FindFirstValue(ClaimTypes.NameIdentifier); // Assign logged-in lecturer's userId
            claims.UserID = id;
            Console.WriteLine($"Assigned UserID: {claims.UserID}"); // Log assigned userId
            ModelState.Remove("UserID");
            claims.ClaimStatus = "Pending"; //set claim status to "pending"
            ModelState.Remove("ClaimStatus");
            ModelState.Remove("DateSubmitted");
            // Handling the supporting document
            if (supportingDocument != null && supportingDocument.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await supportingDocument.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();
                    // Convert the file to a base64 string
                    string base64String = Convert.ToBase64String(fileBytes);

                    // Generate a short GUID (taking only part of it for brevity)
                    string shortGuid = Guid.NewGuid().ToString().Substring(0, 8).Trim();
                    string distinctPrefix = $"[{claims.DateSubmitted}]-{claims.FirstName}_{claims.LastName}_{shortGuid}_";
                    claims.SupportingDocuments = distinctPrefix + base64String ;
                }
            }
            else
            {
                claims.SupportingDocuments = null; // Handle case where no document is provided
                Console.WriteLine("No supporting documents provided or file is empty.");
            }
            ModelState.Remove("supportingDocument");
            ModelState.Remove("SupportingDocuments");
            if (string.IsNullOrEmpty(id))
            {
                ModelState.AddModelError("UserID", "User must be logged in to submit a claim."); // Add error if userId not found
                return View(claims);
            }

    


            if (ModelState.IsValid)
            {
                Console.WriteLine("ModelState is valid"); // Log valid model state
                claims.DateSubmitted = DateTime.Now;
                claims.TotalAmount = claims.HoursWorked * claims.RateHour; //calculate total amount
                _context.Add(claims); // Add claim to database
                await _context.SaveChangesAsync(); // Save changes
                Console.WriteLine("Claim saved successfully"); // Log claim saved

              
                    if (supportingDocument != null && supportingDocument.Length > 0)
                    {
                        Console.WriteLine($"File '{supportingDocument.FileName}' detected. Size: {supportingDocument.Length} bytes.");

                        var permittedExtensions = new[] { ".jpg", ".png", ".gif", ".pdf" };
                        var extension = Path.GetExtension(supportingDocument.FileName).ToLowerInvariant();

                        if (string.IsNullOrEmpty(extension) || !permittedExtensions.Contains(extension))
                        {
                            Console.WriteLine("Invalid file type detected.");
                            ModelState.AddModelError("", "Invalid file type.");
                            return View(claims);
                        }

                        var mimeType = supportingDocument.ContentType;
                        var permittedMimeTypes = new[] { "image/jpeg", "image/png", "image/gif", "application/pdf" };

                        if (!permittedMimeTypes.Contains(mimeType))
                        {
                            Console.WriteLine("Invalid MIME type detected.");
                            ModelState.AddModelError("", "Invalid MIME type.");
                            return View(claims);
                        }

                        // Ensure the uploads directory exists
                        var uploadsFolderPath = Path.Combine(webHostEnvironment.WebRootPath, "uploads");
                        if (!Directory.Exists(uploadsFolderPath))
                        {
                            Directory.CreateDirectory(uploadsFolderPath);
                            Console.WriteLine("Uploads directory created.");
                        }

                        // Generate a unique file name
                        var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(supportingDocument.FileName);
                        var filePath = Path.Combine(uploadsFolderPath, uniqueFileName);

                        // Save the file physically on disk
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await supportingDocument.CopyToAsync(stream);
                            Console.WriteLine("File saved successfully to disk.");
                        }

                        // Create the FilesModel entry and link it to the saved claim
                        var fileModel = new FilesModel
                        {
                            FileName = uniqueFileName,
                            Length = supportingDocument.Length,
                            ContentType = mimeType,
                            Data = System.IO.File.ReadAllBytes(filePath), // Optionally store the file data
                            ClaimId = claims.ID // Link the file to the saved claim
                        };

                        _context.Files.Add(fileModel); // Add the file to the context
                        await _context.SaveChangesAsync(); // Save the file

                        Console.WriteLine("File model added to the database.");
                    }
                    else
                    {
                        claims.SupportingDocuments = ""; // If no file, assign an empty string
                        Console.WriteLine("No supporting documents provided or file is empty.");
                    }



                return RedirectToAction("Summary", new { id = claims.ID }); // Redirect after claim submission
            }
            else
            {
                Console.WriteLine("ModelState is invalid"); // Log invalid model state
                                                            // List all ModelState errors
                foreach (var modelStateKey in ModelState.Keys)
                {
                    var modelStateVal = ModelState[modelStateKey];
                    foreach (var error in modelStateVal.Errors)
                    {
                        Console.WriteLine($"Key: {modelStateKey}, Error: {error.ErrorMessage}"); // Log each error
                    }
                }
            }

            return View(claims); // Return view with claim dataa
        }
        //aprove method 
        public IActionResult Approve(int id)
        {
            // Log to the console that the Approve method has been invoked for the given claim ID.
            Console.WriteLine($"Approve method invoked for Claim ID: {id}");

            // Find the claim by its ID in the database context.
            var claim = _context.Claims.Find(id);

            // Check if the claim with the provided ID exists alreadyy.
            if (claim == null)
            {
                // Log that the claim was not found.
                Console.WriteLine($"Claim with ID {id} not found.");

                // Set a TempData message to notify the user that the claim was not found.
                TempData["Message"] = "Claim not found";
                TempData["MessageType"] = "error";

                // Redirect back to the Index action if the claim is not found.
                return RedirectToAction("Index");
            }

            // Log that the claim was found, along with its ID and current status.
            Console.WriteLine($"Claim found: ID = {claim.ID}, Status = {claim.ClaimStatus}");

            // Update the claim's status to "Approve".
            claim.ClaimStatus = "Approve";

            // Save the changes to the database.
            _context.SaveChanges();

            // Log that the claim has been successfully approved.
            Console.WriteLine($"Claim ID {claim.ID} has been approved.");

            // Set a TempData message to notify the user that the claim has been approved.
            TempData["Message"] = "Claim Has been Approven!";
            TempData["MessageType"] = "success";

            // Redirect back to the List view after approval.
            return RedirectToAction("List");
        }

        public IActionResult Reject(int id)
        {
            // Log to the console that the Reject method has been invoked for the given claim ID.
            Console.WriteLine($"Reject method invoked for Claim ID: {id}");

            // Find the claim by its ID in the database context.
            var claim = _context.Claims.Find(id);

            // Check if the claim with the provided ID exists.
            if (claim == null)
            {
                // Log that the claim was not found.
                Console.WriteLine($"Claim with ID {id} not found.");

                // Set a TempData message to notify the user that the claim was not found.
                TempData["Message"] = "Claim not found";
                TempData["MessageType"] = "error";

                // Redirect back to an alternative action (possibly a typo or different route "bala").
                return RedirectToAction("Index");
            }

            // Log that the claim was found, along with its ID and current status.
            Console.WriteLine($"Claim found: ID = {claim.ID}, Status = {claim.ClaimStatus}");

            // Update the claim's status to "Rejected".
            claim.ClaimStatus = "Rejected";

            // Save the changes to the database.
            _context.SaveChanges();

            // Log that the claim has been successfully rejected.
            Console.WriteLine($"Claim ID {claim.ID} has been rejected.");

            // Set a TempData message to notify the user that the claim has been rejected.
            TempData["Message"] = "Claim Has been Rejected:[";
            TempData["MessageType"] = "error";

            // Redirect back to the List view after rejection.
            return RedirectToAction("List");
        }




        public IActionResult ClaimSubmitted()
        {
            return View();
        }
        public async Task<IActionResult> ViewHistory()
        {
            try
            {
                // Get the logged-in user's ID
                string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                Console.WriteLine($"Logged in User ID: {userId}"); // Log the user ID

                // Fetch claims for the logged-in user, including related files
                var claims = await _context.Claims
                    .Include(c => c.File) // Include related files
                    .Where(c => c.UserID == userId)
                    .ToListAsync();

                if (claims == null || !claims.Any())
                {
                    Console.WriteLine("No claims found for this user.");
                }
                else
                {
                    // Log the number of claims fetched
                    Console.WriteLine($"Number of claims found: {claims.Count}");

                    // Log details of each claim for debugging
                    foreach (var claim in claims)
                    {
                        Console.WriteLine($"Claim ID: {claim.ID}, Total Files: {claim.File.Count}");

                        // Log file details
                        foreach (var file in claim.File)
                        {
                            Console.WriteLine($"File ID: {file.FileId}, File Name: {file.FileName}");
                        }
                    }
                }

                return View(claims); // Pass the claims data to the view
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return View("Error"); // Redirect to an error page if something goes wrong
            }
        }


        public async Task<IActionResult> DownloadFile(int id)
        {
            var file = await _context.Files.FirstOrDefaultAsync(f => f.FileId == id);

            if (file == null)
            {
                return NotFound();
            }

            return File(file.Data, file.ContentType, file.FileName); // Return the file for download
        }

        public async Task<IActionResult> Summary(int id)
        {
            // Retrieve the claim by ID from the database
            var claim = await _context.Claims
                .FirstOrDefaultAsync(c => c.ID == id);

            if (claim == null)
            {
                return NotFound(); // Handle case if the claim is not found
            }

            return View(claim); // Pass the claim data to the view
        }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;

namespace TaskOneDraft.Models
{
    //this is it
    public class Claims
    {
        //colms that you want in the claims tables
        public int ID { get; set; }
        [Required]
        public string LecturerID { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public DateTime ClaimsPeriodStart { get; set; }
        [Required]
        public DateTime ClaimsPeriodEnd { get; set; }
        [Required]
        public double HoursWorked { get; set; }
        [Required]
        public double RateHour { get; set; }
        [Required]
        public double TotalAmount { get; set; }

        public string ? DescriptionOfWork {  get; set; }

        [Required]
        [DataType(DataType.MultilineText)]
        public string SupportingDocuments { get; set; }

        [Required]
        public string UserID { get; set; }

        [Required]
        [StringLength(20)]
        public string ClaimStatus { get; set; } = "Pending"; // Set default status to "Pending"
                                                             // Property to store the date and time the claim was submitted
        public DateTime DateSubmitted { get; set; } = DateTime.Now;  // Automatically set to the current date and time
        public virtual ICollection<FilesModel> File { get; set; }

        public Claims()
        {
            File = new HashSet<FilesModel>();
        }
        public double? OvertimeHours { get; set; } 
        public double? OvertimeRate { get; set; } 
        public double OvertimePay => (OvertimeHours ?? 0) * (OvertimeRate ?? 0); 


    }
}


using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TaskOneDraft.Models
{
    public class FilesModel
    {
        [Key]
        public int FileId { get; set; }
        public string FileName { get; set; }
        public byte[] Data { get; set; }
        public long Length { get; set; }
        public string ContentType { get; set; }
        [ForeignKey("Claims")]
        public int ClaimId { get; set; }
        public Claims Claims { get; set; }
    }
}

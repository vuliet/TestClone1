ï»¿using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace TestClone1.Models
{
    [Index(nameof(Hash))]
    public class Token
    {
        [Key]
        public long Id { get; set; }
        public string Hash { get; set; }
        public string Data { get; set; }
        public DateTime CreationDate { get; set; }
    }
}

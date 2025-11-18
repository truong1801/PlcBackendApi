using System;
using System.ComponentModel.DataAnnotations;

namespace PlcBackendApi.Entities
{
    public class Stb_Weight
    {
        [Key]
        public int Id {get; set;}
        public string MachineId { get; set; } = string.Empty;
        public float Value { get; set; }
        public DateTime Timestamp { get; set; }
        public DateTime CreatedAt {get; set;}
    }
}
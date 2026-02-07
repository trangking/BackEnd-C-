using System.ComponentModel.DataAnnotations.Schema;

namespace BookingApi.Models
{
    [Table("services")]
    public class Service
    {
        [System.ComponentModel.DataAnnotations.Schema.Column("id")]
        public int Id { get; set; }
        [System.ComponentModel.DataAnnotations.Schema.Column("name")]
        public string Name { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Schema.Column("description")]
        public string Description { get; set; } = string.Empty;
    }
}
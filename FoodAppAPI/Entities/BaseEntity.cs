using System.ComponentModel.DataAnnotations;

namespace FoodAppAPI.Entities
{
    public class BaseEntity
    {
        [Required]
        [Key]
        public int Id { get; set; }
        public string UUID { get; set; } = Guid.NewGuid().ToString();
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public DateTime DateModified { get; set; }
        public DateTime DateDeleted { get; set; }
        public bool IsActive { get; set; } = true;
    }
}

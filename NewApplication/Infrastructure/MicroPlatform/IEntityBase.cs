using System.ComponentModel.DataAnnotations;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform
{
    public interface IEntityBase
    {
    }
    public class EntityBase
    {
        [Key]
        public int Id { get; set; }
        public Guid Uid { get; set; } = Guid.NewGuid();

        
    }
}

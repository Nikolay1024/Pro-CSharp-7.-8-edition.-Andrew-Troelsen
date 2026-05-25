using System.ComponentModel.DataAnnotations;

namespace AutoLotCoreApi.Models.Base
{
    public class EntityBase
    {
        [Key]
        public int Id { get; set; }

        [Timestamp]
        public byte[] Timestamp { get; set; }
    }
}

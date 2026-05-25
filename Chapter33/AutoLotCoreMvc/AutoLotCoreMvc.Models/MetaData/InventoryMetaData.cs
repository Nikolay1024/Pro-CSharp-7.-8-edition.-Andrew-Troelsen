using System.ComponentModel.DataAnnotations;

namespace AutoLotCoreMvc.Models.MetaData
{
    public class InventoryMetaData
    {
        [Display(Name = "Имя машины")]
        public string Name;

        [StringLength(50, ErrorMessage = "Введите значение длиной менее 50 символов.")]
        public string Make;
    }
}

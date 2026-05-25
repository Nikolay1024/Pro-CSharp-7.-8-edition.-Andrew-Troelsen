using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;

// ПРИМЕЧАНИЕ. Команду "Переименовать" в меню "Реструктуризация" можно использовать для одновременного изменения имени интерфейса "IService" в коде и файле конфигурации.
[ServiceContract]
public interface IAutoLotService
{
	[OperationContract]
	void AddInventory(string make, string color, string name);

	[OperationContract(Name = "InsertInventoryWithDetails")]
	void AddInventory(InventoryRecord inventory);

    [OperationContract]
    List<InventoryRecord> GetInventories();
}

// Используйте контракт данных, как показано в примере ниже, чтобы добавить составные типы к операциям служб.
[DataContract]
public class InventoryRecord
{
    [DataMember]
	public int Id { get; set; }

    [DataMember]
    public string Make { get; set; }

    [DataMember]
    public string Color { get; set; }

    [DataMember]
    public string Name { get; set; }
}

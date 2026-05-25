using System.Collections.Generic;
using System.Data;

namespace AutoLotDataAccessLayer.BulkImport
{
    interface IDataReaderCustom<T> : IDataReader
    {
        List<T> Records { get; set; }
    }
}

using System.Collections.Generic;

namespace EntityGenerator.DataModel
{
    public class TableColumn
    {
        public bool IsSelected { get; set; }
        
        public string DbName { get; set; }

        public string DataType { get; set; }

        public decimal? DataLength { get; set; }

        public bool Nullable { get; set; }

        public string PropertyType { get; set; }

        public string PropertyName { get; set; }
    }
}

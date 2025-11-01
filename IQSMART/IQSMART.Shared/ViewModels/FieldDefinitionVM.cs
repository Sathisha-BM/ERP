using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels
{
    public class FieldDefinitionVM
    {
        public string Label { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public List<string>? Options { get; set; } = new();
        public string ColumnClass { get; set; } = "col-md-6";
    }
}

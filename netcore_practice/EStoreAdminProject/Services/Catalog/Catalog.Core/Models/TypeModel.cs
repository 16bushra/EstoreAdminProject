using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Catalog.Core.Models
{
    public class TypeModel : BaseEntity
    {
        [Column("Name")]
        public string TypeName { get; set; } = string.Empty;
    }
}
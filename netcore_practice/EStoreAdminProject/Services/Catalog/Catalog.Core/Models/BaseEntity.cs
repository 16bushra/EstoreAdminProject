using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Core.Models
{
    public class BaseEntity
    {
        public Guid Id { get; set; } = Guid.Empty;

    }
}

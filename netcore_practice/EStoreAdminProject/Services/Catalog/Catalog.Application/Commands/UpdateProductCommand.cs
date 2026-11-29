using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Commands
{
    public class UpdateProductCommand() : IRequest<bool>
    {
        public Guid Id { get; set; } 
        public string ProductName { get; set; } = string.Empty;

        public string ProductDescription { get; set; } = string.Empty;

        public Guid BrandId { get; set; }

        public Guid TypeId { get; set; }

        public string imageFilepath { get; set; } = string.Empty;

        public int ProductCost { get; set; }

        public int GST { get; set; }

        public int ProductTotalCost { get; set; }
    }
}

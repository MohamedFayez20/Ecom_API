using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Core.interfaces
{
    public interface IUnitOfWork
    {
        public ICategoryRepository CategoryRepository { get; set; }
        public IProductRepository ProductRepository { get; set; }
        public IPhotoRepository PhotoRepository { get; set; }

    }
}

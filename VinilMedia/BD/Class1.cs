using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinilMedia.BD
{
    internal class Class1
    {
        public static MediaCollectionEntities1 connect = new MediaCollectionEntities1();
        public static Users CurrentUser { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Models
{
    internal class Books
    {
        public virtual string Title { get; set; }
        public virtual string Author { get; set; }
        public virtual string Format { get; set; }
    }

    public class BooksMap : ClassMap<Library>
    {
        public BooksMap()
        {
            Id(x => x.Id).GeneratedBy.Guid();
            Map(x => x.Title).Length(255);
            Map(x => x.Author).Length(255);
            Map(x => x.Format).Length(255);
        }
    }
}

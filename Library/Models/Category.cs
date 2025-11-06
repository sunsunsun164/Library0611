using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Models
{
    internal class Category
    {
        public virtual string Title { get; set; }
        public virtual int AgeLimit { get; set; }
    }

    public class CategoryMap : ClassMap<Library>
    {
        public CategoryMap() 
        {
            Id(x => x.Id).GeneratedBy.Guid();
            Map(x => x.Title).Length(255);
            Map(x => x.AgeLimit);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Models
{
    internal class BookLoanManagement
    {
        public virtual int Client { get; set; }
        public virtual int Book { get; set; }
        public virtual DateTime DateOfIssue { get; set; }
        public virtual DateTime ReturnDate { get; set; }
        public virtual string State { get; set; }
    }

    public class BookLoanMap : ClassMap<Library>
    {
        public BookLoanMap()
        {
            Id(x => x.Id).GeneratedBy.Guid();
            Map(x => x.Client);
            Map(x => x.Book);
            Map(x => x.DateOfIssue);
            Map(x => x.ReturnDate);
            Map(x => x.State).Length(255);
        }
    }
}

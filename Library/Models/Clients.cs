using FluentNHibernate.Mapping;

namespace Library.Models;
    public class Clients : Entity
    {
        public virtual string Surname { get; set; }
        public virtual string Name { get; set; }
        public virtual string Lastname { get; set; }
        public virtual string Email { get; set; }
        public virtual DateTime DateOfBirth { get; set; }
    }
    
    public class ClientsMap : ClassMap<Clients>
{
    public ClientsMap()
    {
        Id(x => x.Id).GeneratedBy.Guid();
        Map(x => x.Name).Length(255);
        Map(x => x.Surname).Length(255);
        Map(x => x.Lastname).Length(255);
        Map(x => x.Email).Length(255);
        Map(x => x.DateOfBirth);
    }
}
    
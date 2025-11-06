using Library.Migrations;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;
using NHibernate.Tool.hbm2ddl;


namespace Library;

public partial class Form1 : Form
{

    private readonly ISessionFactory sessionFactory;

    private ISession? _session;

    private ISession Session
    {
        get
        {
            _session ??= sessionFactory.OpenSession();
            return _session;
        }
    }

    public Form1()
    {
        InitializeComponent();

        sessionFactory = Fluently.Configure()
            .Database(PostgreSQLConfiguration.PostgreSQL82
                .ConnectionString("host=pibikidokos.beget.app;port=5432;sslmode=disable;database=steam;user=kuznetsov_artyom;password=&62a3hzF*5f!;")
            )
            .Mappings(x => x.FluentMappings
                .AddFromAssemblyOf<GameMap>()
            )
            .ExposeConfiguration(
                cfg => new SchemaExport(cfg)
                    .Create(false, true)
            )
            .BuildConfiguration()
            .BuildSessionFactory();
    }
    private void button1_Click(object sender, EventArgs e)
    {
        new GameCreateForm(Session).Show();

    }

    private void label1_Click(object sender, EventArgs e)
    {
        new GameCreateForm(Session).Show();
    }

    private void button1_Click_1(object sender, EventArgs e)
    {
        new GameCreateForm(Session).Show();


    }

    private void button2_Click(object sender, EventArgs e)
    {
        new GameCreateForm(Session).Show();
    }
}
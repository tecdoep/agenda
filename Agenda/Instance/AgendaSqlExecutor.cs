
namespace Agenda.Instance;
using Agenda.Interfaces.BD;
public interface IAgendaSqlExecutor : ISqlExecutor { }
public interface IOtraBaseSqlExecutor : ISqlExecutor { }

public class AgendaSqlExecutor : SqlExecutor, IAgendaSqlExecutor
{
    public AgendaSqlExecutor(string connectionString) : base(connectionString) { }
}

public class OtraBaseSqlExecutor : SqlExecutor, IOtraBaseSqlExecutor
{
    public OtraBaseSqlExecutor(string connectionString) : base(connectionString) { }
}

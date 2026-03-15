using System.Data;

namespace TasksMinimalAPIswDapper.Data;

public class TaskContext
{
    public delegate Task<IDbConnection> GetConnection();
}

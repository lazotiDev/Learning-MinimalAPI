using System.ComponentModel.DataAnnotations.Schema;

namespace TasksMinimalAPIswDapper.Data;

[Table("Tasks")]
public record TodoTask(int Id, string Description, string Status);
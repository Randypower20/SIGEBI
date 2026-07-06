namespace SIGEBI.Domain.Base
{
    public abstract class BaseEntity: AuditEntity
    {
        public int Id { get; set; }
    }
}

namespace SIGEBI.Domain.Base
{
   public abstract class AuditEntity
    {
        public DateTime CreationDate { get; set; }

        public string? CreationUser { get; set; }

        public DateTime? ModifyDate { get; set; }

        public string? UserMod { get; set; }

        public string? UserDeleted { get; set; }

        public bool Deleted { get; set; }
    }
}

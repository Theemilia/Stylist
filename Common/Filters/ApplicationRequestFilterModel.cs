using Common.Enums;

namespace Common.Filters
{
    public class ApplicationRequestFilterModel
    {
        public string Title { get; set; }
        public int? StylistId { get; set; }
        public int? ClientId { get; set; }
        public Status? Status { get; set; }
    }

}

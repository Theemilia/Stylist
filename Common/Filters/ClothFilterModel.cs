using Common.Enums;

namespace DAL.Repositories
{
    public class ClothFilterModel
    {
        public string Title { get; set; }

        public Category? Category { get; set; }

        public ClothSex? ClothSex { get; set; }
    }
}
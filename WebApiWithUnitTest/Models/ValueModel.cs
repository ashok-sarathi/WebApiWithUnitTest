namespace WebApiWithUnitTest.Models
{
    public class ValueModel
    {
        public Guid? Id { get; set; }
        public required string Type { get; set; }
        public bool IsActive { get; set; }
    }
}

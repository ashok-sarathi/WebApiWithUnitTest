namespace WebApiWithUnitTest.Entities
{
    public class Value
    {
        public Guid Id { get; set; }
        public required string Type { get; set; }
        public bool IsActive { get; set; }
    }
}

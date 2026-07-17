namespace BlazorAppServerSide.Models
{
    public class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int LocationId { get; set; }
        public City? City { get; set; }
        public Location? Location { get; set; }
        public ICollection<Person> People { get; set; }
    }
}

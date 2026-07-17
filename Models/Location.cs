namespace BlazorAppServerSide.Models
{
    public class Location
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CityId { get; set; }
        public City? City { get; set; }
        public ICollection<Person> People { get; set; }
    }
}

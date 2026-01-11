namespace AdoptMe.Mobile;

public class Animal
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Species { get; set; }
    public string Breed { get; set; }
    public int Age { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }
    public string ShelterName { get; set; }
    public string ImagePath { get; set; }
    public string FullImageUrl => $"http://10.0.2.2:7296{ImagePath}";
}
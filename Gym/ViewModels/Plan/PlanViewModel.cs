namespace Gym.ViewModels.Plan
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public bool IsActive { get; set; }
    }
}

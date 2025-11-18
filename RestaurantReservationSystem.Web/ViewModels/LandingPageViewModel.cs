namespace RestaurantReservationSystem.Web.ViewModels;

public class LandingPageViewModel
{
 public string RestaurantName { get; set; } = string.Empty;
 public string RestaurantDescription { get; set; } = string.Empty;
 public List<FeatureViewModel> Features { get; set; } = new();
}

public class FeatureViewModel
{
 public string Title { get; set; } = string.Empty;
 public string Description { get; set; } = string.Empty;
 public string Icon { get; set; } = string.Empty;
}

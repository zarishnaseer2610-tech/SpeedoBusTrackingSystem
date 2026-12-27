using System.ComponentModel.DataAnnotations;

namespace SpeedoBusTrackingSystem.Models
{
    public enum BusStatus
    {
        Running,
        Delayed,
        Stopped,
        [Display(Name = "Not in service")]
        NotInService
    }

    public class Bus
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter the bus number.")]
        [StringLength(20)]
        [Display(Name = "Bus Number")]
        public string BusNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select a route.")]
        [StringLength(20)]
        public string Route { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter the driver's name.")]
        [StringLength(100)]
        [Display(Name = "Driver Name")]
        public string DriverName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter the capacity.")]
        [Range(1, 200, ErrorMessage = "Capacity must be between 1 and 200.")]
        public int? Capacity { get; set; }

        [Required(ErrorMessage = "Select the bus status.")]
        [Display(Name = "Bus Status")]
        public BusStatus? Status { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace IT3047C_FinalProject.Models;

public class TeamMemberBio
{
    [Key]
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    [ForeignKey(nameof(TeamMember))]
    public int TeamMemberId { get; set; }

    [StringLength(100)]
    public string? CollegeMajor { get; set; }

    [Range(1, 8, ErrorMessage = "Year must be between 1 and 8.")]
    public int? Year { get; set; }

    [Range(0, 120, ErrorMessage = "Age must be between 0 and 120.")]
    public int? Age { get; set; }

    [Required]
    public List<Game> FavoriteGames { get; set; } = [];

    [BindNever]
    [ValidateNever]
    public TeamMember TeamMember { get; set; } = null!;

    [NotMapped]
    public bool HasProfile => Id > 0;

    [NotMapped]
    public List<int> SelectedFavoriteGameIds { get; set; } = [];

    [NotMapped]
    public List<Game> AvailableGames { get; set; } = [];
}

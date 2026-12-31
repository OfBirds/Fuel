namespace Api.Models;

public class Food
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }

    /// <summary>Canonical dedup key computed by <see cref="Services.FoodNameNormalizer"/>.
    /// Unique after OFB-43c cleanup + migration; set on every create/update path.</summary>
    public string NormalizedName { get; set; } = "";

    public required string DefaultUoM { get; set; }
    public double CaloriesPerUnit { get; set; }
    public double? ProteinPerUnit { get; set; }
    public double? CarbsPerUnit { get; set; }
    public double? FatPerUnit { get; set; }
    public string? IconRef { get; set; }

    /// <summary>Product barcode (EAN-13/UPC/etc.) when resolved from Open Food Facts.
    /// Unique so repeat-scans hit the local catalogue cache instantly. Null for
    /// hand-entered / AI-created foods.</summary>
    public string? Barcode { get; set; }

    /// <summary>E-numbers Open Food Facts lists for the product (e.g. "E330", "E322i").
    /// Null = unknown: not a barcode food, or OFF has no ingredient list for it.
    /// Empty = OFF parsed the ingredients and found none.</summary>
    public List<string>? Additives { get; set; }

    /// <summary>When OFF was asked for <see cref="Additives"/>. Null on barcode foods cached
    /// before additives were kept; <see cref="Services.AdditivesBackfillService"/> fills those.</summary>
    public DateTime? AdditivesCheckedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Foods that contain this food as an ingredient.</summary>
    public List<FoodIngredient> Parents { get; set; } = [];

    /// <summary>Ingredients that make up this food.</summary>
    public List<FoodIngredient> Ingredients { get; set; } = [];
}

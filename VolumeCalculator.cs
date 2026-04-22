namespace HollowCrescentPrism;

/// <summary>
/// Input parameters for a hollow crescent prism.
///
/// Geometry:
///   The cross-section is a "crescent" (also called a lune) formed by
///   subtracting a smaller circular disc from a larger one whose centers
///   are separated by a distance 'CenterDistance'. That crescent is then
///   extruded along the 'Length' axis to form a prism. Finally, a uniform
///   wall thickness 'WallThickness' is removed from the inside, producing
///   a HOLLOW crescent prism (like a curved channel or moon-shaped pipe).
/// </summary>
public record CrescentInput(
    double OuterRadius,        // R  — radius of the larger (outer) circle
    double CutterRadius,       // r  — radius of the smaller circle that "bites" the crescent
    double CenterDistance,     // d  — distance between the two circle centers
    double WallThickness,      // t  — uniform wall thickness of the hollow shell
    double Length              // L  — extrusion length of the prism
);

public record CrescentResult(
    double OuterCrescentArea,
    double InnerCrescentArea,
    double CrossSectionArea,
    double Volume,
    double SurfaceAreaApprox,
    bool   Valid,
    string Message
);

public static class VolumeCalculator
{
    /// <summary>
    /// Calculates the volume of a hollow crescent prism.
    ///
    /// Steps:
    ///   1. Compute the OUTER crescent area:
    ///        A_outer = π R²  −  A_intersection(R, r, d)
    ///      where A_intersection is the lens-shaped overlap of the two
    ///      circles (standard circular-circular intersection formula).
    ///
    ///   2. Compute an INNER crescent that is uniformly offset inward
    ///      by the wall thickness t:
    ///        R' = R − t,   r' = r + t,   d' = d
    ///      (Shrinking the outer circle and growing the cutter circle by
    ///      t produces a crescent that is approximately t units thinner
    ///      everywhere — i.e. the hollow cavity.)
    ///
    ///   3. Cross-section area  = A_outer − A_inner.
    ///   4. Volume               = cross-section × Length.
    /// </summary>
    public static CrescentResult Calculate(CrescentInput i)
    {
        // --- Validation ---------------------------------------------------
        if (i.OuterRadius <= 0 || i.CutterRadius <= 0 ||
            i.CenterDistance <= 0 || i.Length <= 0 || i.WallThickness <= 0)
        {
            return Bad("All dimensions must be positive numbers.");
        }

        if (i.CenterDistance >= i.OuterRadius + i.CutterRadius)
            return Bad("The two circles do not overlap (d ≥ R + r). No crescent is formed.");

        if (i.CenterDistance + i.OuterRadius <= i.CutterRadius)
            return Bad("The cutter circle fully contains the outer circle. No crescent is formed.");

        if (2 * i.WallThickness >= i.OuterRadius)
            return Bad("Wall thickness is too large for the given outer radius.");

        // --- Outer crescent ----------------------------------------------
        double outerLens = LensArea(i.OuterRadius, i.CutterRadius, i.CenterDistance);
        double outerCrescent = Math.PI * i.OuterRadius * i.OuterRadius - outerLens;

        // --- Inner crescent (the hollow cavity) --------------------------
        double R2 = i.OuterRadius  - i.WallThickness;
        double r2 = i.CutterRadius + i.WallThickness;
        double d2 = i.CenterDistance;

        double innerCrescent = 0.0;
        if (R2 > 0 && d2 < R2 + r2 && d2 + r2 > R2 && d2 + R2 > r2)
        {
            double innerLens = LensArea(R2, r2, d2);
            innerCrescent = Math.PI * R2 * R2 - innerLens;
            if (innerCrescent < 0) innerCrescent = 0;
        }

        double crossArea = outerCrescent - innerCrescent;
        if (crossArea <= 0)
            return Bad("Wall thickness consumes the entire cross-section.");

        double volume = crossArea * i.Length;

        // Rough perimeter-based surface area estimate (outer + inner walls + 2 caps)
        double outerPerim = ApproxCrescentPerimeter(i.OuterRadius, i.CutterRadius, i.CenterDistance);
        double innerPerim = ApproxCrescentPerimeter(R2, r2, d2);
        double surface = (outerPerim + innerPerim) * i.Length + 2 * crossArea;

        return new CrescentResult(
            OuterCrescentArea: Round(outerCrescent),
            InnerCrescentArea: Round(innerCrescent),
            CrossSectionArea:  Round(crossArea),
            Volume:            Round(volume),
            SurfaceAreaApprox: Round(surface),
            Valid:             true,
            Message:           "Calculation successful."
        );
    }

    // Standard formula for the area of intersection (lens) of two circles.
    private static double LensArea(double R, double r, double d)
    {
        if (d >= R + r) return 0;            // no overlap
        if (d <= Math.Abs(R - r))            // one fully inside the other
            return Math.PI * Math.Min(R, r) * Math.Min(R, r);

        double a1 = R * R * Math.Acos((d * d + R * R - r * r) / (2 * d * R));
        double a2 = r * r * Math.Acos((d * d + r * r - R * R) / (2 * d * r));
        double a3 = 0.5 * Math.Sqrt((-d + R + r) * (d + R - r) * (d - R + r) * (d + R + r));
        return a1 + a2 - a3;
    }

    // Approximate perimeter of the crescent: outer arc + inner arc.
    private static double ApproxCrescentPerimeter(double R, double r, double d)
    {
        if (R <= 0 || r <= 0 || d <= 0) return 0;
        double cosA = (d * d + R * R - r * r) / (2 * d * R);
        double cosB = (d * d + r * r - R * R) / (2 * d * r);
        cosA = Math.Clamp(cosA, -1.0, 1.0);
        cosB = Math.Clamp(cosB, -1.0, 1.0);
        double outerArc = 2 * R * (Math.PI - Math.Acos(cosA));
        double innerArc = 2 * r * Math.Acos(cosB);
        return outerArc + innerArc;
    }

    private static double Round(double v) => Math.Round(v, 4);

    private static CrescentResult Bad(string msg) =>
        new(0, 0, 0, 0, 0, false, msg);
}

using NoteWork.Shared.Entidades.Universal;
using NoteWork.Shared.Motor;

namespace NoteWork.Api.Datos;

public static partial class SemillaCatalogoUniversal
{
    private static ProductCutRule[] ConstruirReglasVentanaTradicional(
        Guid empresaId, Guid modelId, Guid marcoId, Guid rielId, Guid rielBajoId, Guid hojaId,
        Guid cristalId, Guid gomaId, Guid felpaId,
        string condRielNormal, string condRielBajo) =>
    [
        // Descuentos exactos de taller para Ventana Corrediza Tradicional (CORTRA):
        // Lateral Marco: Alto - 1/2" (-8/16) | Cabezal y Riel: Ancho - 1/4" (-4/16)
        // Cabezal y Alfeizar Hoja: (Ancho / Hojas) - 1/8" (-2/16)
        // Jambas Llavín y Enganche: Alto - 7/8" (-14/16)
        // Cristal: ((Ancho / Hojas) - 1 15/16" [-31/16]) x (Alto - 4" [-64/16])
        Regla1D(empresaId, modelId, "Lateral Marco", marcoId, DimensionAxis.Height, DivisorSource.ConstantOne, -8, 0, QuantityMode.Fixed, 2, null, 1),
        Regla1D(empresaId, modelId, "Cabezal Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -4, 0, QuantityMode.Fixed, 1, null, 2),
        Regla1D(empresaId, modelId, "Riel Marco", rielId, DimensionAxis.Width, DivisorSource.ConstantOne, -4, 0, QuantityMode.Fixed, 1, condRielNormal, 3),
        Regla1D(empresaId, modelId, "Riel Bajo", rielBajoId, DimensionAxis.Width, DivisorSource.ConstantOne, -4, 0, QuantityMode.Fixed, 1, condRielBajo, 4),
        Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -2, 0, QuantityMode.PerLeaf, 1, null, 5),
        Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -2, 0, QuantityMode.PerLeaf, 1, null, 6),
        Regla1D(empresaId, modelId, "Jambas Llavín", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0, QuantityMode.PerLeaf, 1, null, 7),
        Regla1D(empresaId, modelId, "Jambas Enganche", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0, QuantityMode.PerLeaf, 1, null, 8),
        Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
            DimensionAxis.Width, DivisorSource.LeafCount, -31, 0,
            DimensionAxis.Height, DivisorSource.ConstantOne, -64, 0,
            QuantityMode.PerLeaf, 1, null, 9),
        Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
            DimensionAxis.Width, DivisorSource.LeafCount, -31, 0,
            DimensionAxis.Height, DivisorSource.ConstantOne, -64, 0,
            QuantityMode.PerLeaf, 1, null, 10),
        Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
            DimensionAxis.Width, DivisorSource.LeafCount, -2, 0,
            DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0,
            QuantityMode.PerLeaf, 1, null, 11)
    ];

    private static ProductCutRule[] ConstruirReglasVentanaP65(
        Guid empresaId, Guid modelId, Guid marcoId, Guid rielBajoId, Guid hojaId,
        Guid cristalId, Guid gomaId, Guid felpaId,
        string condRielNormal, string condRielBajo)
    {
        // Descuentos exactos de Mediterránea Línea P-65 (CORMED):
        var c2h = CondJson(new RuleCondition(MaxLeafCount: 2));
        var c3h = CondJson(new RuleCondition(ExactLeafCount: 3));
        var c4h = CondJson(new RuleCondition(ExactLeafCount: 4));
        var c6h = CondJson(new RuleCondition(MinLeafCount: 5));
        var cHasta3h = CondJson(new RuleCondition(MaxLeafCount: 3));
        var cDesde4h = CondJson(new RuleCondition(MinLeafCount: 4));
        var c3a4h = CondJson(new RuleCondition(MinLeafCount: 3, MaxLeafCount: 4));

        return
        [
            Regla1D(empresaId, modelId, "Lateral Marco", marcoId, DimensionAxis.Height, DivisorSource.ConstantOne, -2, 0, QuantityMode.Fixed, 2, null, 1),
            Regla1D(empresaId, modelId, "Cabezal Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -24, 0, QuantityMode.Fixed, 1, null, 2),
            Regla1D(empresaId, modelId, "Riel Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -24, 0, QuantityMode.Fixed, 1, condRielNormal, 3),
            Regla1D(empresaId, modelId, "Riel Bajo", rielBajoId, DimensionAxis.Width, DivisorSource.ConstantOne, -24, 0, QuantityMode.Fixed, 1, condRielBajo, 4),

            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -12, 0, QuantityMode.PerLeaf, 1, c2h, 5),
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, 1, 0, QuantityMode.PerLeaf, 1, c3h, 5),
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -5, 0, QuantityMode.PerLeaf, 1, c4h, 5),
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -6, 0, QuantityMode.PerLeaf, 1, c6h, 5),

            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -12, 0, QuantityMode.PerLeaf, 1, c2h, 6),
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, 1, 0, QuantityMode.PerLeaf, 1, c3h, 6),
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -5, 0, QuantityMode.PerLeaf, 1, c4h, 6),
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -6, 0, QuantityMode.PerLeaf, 1, c6h, 6),

            Regla1D(empresaId, modelId, "Jambas Llavín", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -34, 0, QuantityMode.Fixed, 2, cHasta3h, 7),
            Regla1D(empresaId, modelId, "Jambas Llavín", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -34, 0, QuantityMode.Fixed, 4, cDesde4h, 7),

            Regla1D(empresaId, modelId, "Jambas Enganche", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -34, 0, QuantityMode.Fixed, 2, c2h, 8),
            Regla1D(empresaId, modelId, "Jambas Enganche", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -34, 0, QuantityMode.Fixed, 4, c3a4h, 8),
            Regla1D(empresaId, modelId, "Jambas Enganche", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -34, 0, QuantityMode.Fixed, 8, c6h, 8),

            Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -55, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -80, 0,
                QuantityMode.PerLeaf, 1, c2h, 9),
            Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -41, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -80, 0,
                QuantityMode.PerLeaf, 1, c3h, 9),
            Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -49, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -80, 0,
                QuantityMode.PerLeaf, 1, c4h, 9),
            Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -41, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -80, 0,
                QuantityMode.PerLeaf, 1, c6h, 9),

            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -55, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -80, 0,
                QuantityMode.PerLeaf, 1, c2h, 10),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -41, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -80, 0,
                QuantityMode.PerLeaf, 1, c3h, 10),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -49, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -80, 0,
                QuantityMode.PerLeaf, 1, c4h, 10),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -41, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -80, 0,
                QuantityMode.PerLeaf, 1, c6h, 10),

            Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -12, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -34, 0,
                QuantityMode.PerLeaf, 1, c2h, 11),
            Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, 1, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -34, 0,
                QuantityMode.PerLeaf, 1, c3h, 11),
            Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -5, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -34, 0,
                QuantityMode.PerLeaf, 1, c4h, 11),
            Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -6, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -34, 0,
                QuantityMode.PerLeaf, 1, c6h, 11)
        ];
    }

    private static ProductCutRule[] ConstruirReglasVentanaP92(
        Guid empresaId, Guid modelId, Guid marcoId, Guid rielBajoId, Guid hojaId,
        Guid cristalId, Guid gomaId, Guid felpaId,
        string condRielNormal, string condRielBajo)
    {
        // Descuentos exactos de Mediterránea Línea P-92 (CORMEDP92 — validados contra Orden #33):
        var c2h = CondJson(new RuleCondition(MaxLeafCount: 2));
        var c3h = CondJson(new RuleCondition(ExactLeafCount: 3));
        var c4h = CondJson(new RuleCondition(ExactLeafCount: 4));
        var c6h = CondJson(new RuleCondition(MinLeafCount: 5));
        var cHasta3h = CondJson(new RuleCondition(MaxLeafCount: 3));
        var cDesde4h = CondJson(new RuleCondition(MinLeafCount: 4));
        var c3a4h = CondJson(new RuleCondition(MinLeafCount: 3, MaxLeafCount: 4));

        return
        [
            Regla1D(empresaId, modelId, "Lateral Marco", marcoId, DimensionAxis.Height, DivisorSource.ConstantOne, -2, 0, QuantityMode.Fixed, 2, null, 1),
            Regla1D(empresaId, modelId, "Cabezal Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -26, 0, QuantityMode.Fixed, 1, null, 2),
            Regla1D(empresaId, modelId, "Riel Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -26, 0, QuantityMode.Fixed, 1, condRielNormal, 3),
            Regla1D(empresaId, modelId, "Riel Bajo", rielBajoId, DimensionAxis.Width, DivisorSource.ConstantOne, -26, 0, QuantityMode.Fixed, 1, condRielBajo, 4),

            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -11, 0, QuantityMode.PerLeaf, 1, c2h, 5),
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, 8, 0, QuantityMode.PerLeaf, 1, c3h, 5),
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -5, 0, QuantityMode.PerLeaf, 1, c4h, 5),
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -6, 0, QuantityMode.PerLeaf, 1, c6h, 5),

            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -11, 0, QuantityMode.PerLeaf, 1, c2h, 6),
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, 8, 0, QuantityMode.PerLeaf, 1, c3h, 6),
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -5, 0, QuantityMode.PerLeaf, 1, c4h, 6),
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -6, 0, QuantityMode.PerLeaf, 1, c6h, 6),

            Regla1D(empresaId, modelId, "Jambas Llavín", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -40, 0, QuantityMode.Fixed, 2, cHasta3h, 7),
            Regla1D(empresaId, modelId, "Jambas Llavín", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -40, 0, QuantityMode.Fixed, 4, cDesde4h, 7),

            Regla1D(empresaId, modelId, "Jambas Enganche", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -40, 0, QuantityMode.Fixed, 2, c2h, 8),
            Regla1D(empresaId, modelId, "Jambas Enganche", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -40, 0, QuantityMode.Fixed, 4, c3a4h, 8),
            Regla1D(empresaId, modelId, "Jambas Enganche", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -40, 0, QuantityMode.Fixed, 8, c6h, 8),

            Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -46, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -104, 0,
                QuantityMode.PerLeaf, 1, c2h, 9),
            Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -27, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -104, 0,
                QuantityMode.PerLeaf, 1, c3h, 9),
            Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -49, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -104, 0,
                QuantityMode.PerLeaf, 1, c4h, 9),
            Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -41, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -104, 0,
                QuantityMode.PerLeaf, 1, c6h, 9),

            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -46, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -104, 0,
                QuantityMode.PerLeaf, 1, c2h, 10),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -27, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -104, 0,
                QuantityMode.PerLeaf, 1, c3h, 10),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -49, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -104, 0,
                QuantityMode.PerLeaf, 1, c4h, 10),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -41, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -104, 0,
                QuantityMode.PerLeaf, 1, c6h, 10),

            Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -11, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -40, 0,
                QuantityMode.PerLeaf, 1, c2h, 11),
            Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, 8, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -40, 0,
                QuantityMode.PerLeaf, 1, c3h, 11),
            Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -5, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -40, 0,
                QuantityMode.PerLeaf, 1, c4h, 11),
            Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -6, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -40, 0,
                QuantityMode.PerLeaf, 1, c6h, 11)
        ];
    }
}
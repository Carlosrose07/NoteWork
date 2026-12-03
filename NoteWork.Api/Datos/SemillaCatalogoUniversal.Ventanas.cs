using NoteWork.Shared.Entidades.Universal;
using NoteWork.Shared.Motor;

namespace NoteWork.Api.Datos;

public static partial class SemillaCatalogoUniversal
{
    private static ProductCutRule[] ConstruirReglasVentanaTradicional(
           Guid empresaId, Guid modelId, Guid marcoId, Guid rielId, Guid rielBajoId, Guid hojaId,
           Guid cristalId, Guid gomaId, Guid felpaId,
           string condRielNormal, string condRielBajo)
    {
        // Descuentos exactos de Ventana Corrediza Tradicional (CORTRA):
        // Marco: Lateral = Alto - 1/2" (-8/16) | Cabezal y Riel = Ancho - 1/4" (-4/16)
        // Jambas: Alto - 7/8" (-14/16) | Llavín: 2 (<=3h), 4 (>=4h) | Enganche: 2 (2h), 4 (3-4h), 8 (6h)
        // Hoja Cab/Alf:
        //   2h = (Ancho - 1/2") / 2  -> (Ancho / 2) - 4/16
        //   3h = 2 laterales a (Ancho + 0.90") / 3 [+14/16 pre-div] y 1 central a Lateral - 3/4" [-12/16]
        //   4h = (Ancho - 1/2") / 4  -> (Ancho / 4) - 2/16
        //   6h = (Ancho - 1/2") / 6  -> -8/16 pre-div
        // Cristal Alto = Alto - 4" (-64/16) | Ancho:
        //   2h = (Ancho - 4 1/8") / 2  -> (Ancho / 2) - 33/16
        //   3h = (Ancho - 4 9/16") / 3 -> -73/16 pre-div
        //   4h = (Ancho - 7 3/4") / 4  -> (Ancho / 4) - 31/16
        //   6h = (Ancho - 11 3/8") / 6 -> -182/16 pre-div (6 vidrios, corrige bug de FoxPro que ponía 4)
        var c2h = CondJson(new RuleCondition(MaxLeafCount: 2));
        var c3hHoja = CondJson(new RuleCondition(ExactLeafCount: 3, Dim1PreDivideOffsetSixteenths: 14));
        var c3hCristal = CondJson(new RuleCondition(ExactLeafCount: 3, Dim1PreDivideOffsetSixteenths: -73));
        var c4h = CondJson(new RuleCondition(ExactLeafCount: 4));
        var c6h = CondJson(new RuleCondition(MinLeafCount: 5));
        var c6hHoja = CondJson(new RuleCondition(MinLeafCount: 5, Dim1PreDivideOffsetSixteenths: -8));
        var c6hCristal = CondJson(new RuleCondition(MinLeafCount: 5, Dim1PreDivideOffsetSixteenths: -182));
        var cHasta3h = CondJson(new RuleCondition(MaxLeafCount: 3));
        var cDesde4h = CondJson(new RuleCondition(MinLeafCount: 4));
        var c3a4h = CondJson(new RuleCondition(MinLeafCount: 3, MaxLeafCount: 4));

        return
        [
            // Marco
            Regla1D(empresaId, modelId, "Lateral Marco", marcoId, DimensionAxis.Height, DivisorSource.ConstantOne, -8, 0, QuantityMode.Fixed, 2, null, 1),
            Regla1D(empresaId, modelId, "Cabezal Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -4, 0, QuantityMode.Fixed, 1, null, 2),
            Regla1D(empresaId, modelId, "Riel Marco", rielId, DimensionAxis.Width, DivisorSource.ConstantOne, -4, 0, QuantityMode.Fixed, 1, condRielNormal, 3),
            Regla1D(empresaId, modelId, "Riel Bajo", rielBajoId, DimensionAxis.Width, DivisorSource.ConstantOne, -4, 0, QuantityMode.Fixed, 1, condRielBajo, 4),

            // Cabezal Hoja
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -4, 0, QuantityMode.PerLeaf, 1, c2h, 5),
            Regla1D(empresaId, modelId, "Cabezal Hoja (Lateral)", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, 0, 0, QuantityMode.Fixed, 2, c3hHoja, 5),
            Regla1D(empresaId, modelId, "Cabezal Hoja (Central)", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -12, 0, QuantityMode.Fixed, 1, c3hHoja, 5),
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -2, 0, QuantityMode.PerLeaf, 1, c4h, 5),
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, 0, 0, QuantityMode.PerLeaf, 1, c6hHoja, 5),

            // Alfeizar Hoja
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -4, 0, QuantityMode.PerLeaf, 1, c2h, 6),
            Regla1D(empresaId, modelId, "Alfeizar Hoja (Lateral)", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, 0, 0, QuantityMode.Fixed, 2, c3hHoja, 6),
            Regla1D(empresaId, modelId, "Alfeizar Hoja (Central)", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -12, 0, QuantityMode.Fixed, 1, c3hHoja, 6),
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -2, 0, QuantityMode.PerLeaf, 1, c4h, 6),
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, 0, 0, QuantityMode.PerLeaf, 1, c6hHoja, 6),

            // Jambas Llavín y Enganche
            Regla1D(empresaId, modelId, "Jambas Llavín", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0, QuantityMode.Fixed, 2, cHasta3h, 7),
            Regla1D(empresaId, modelId, "Jambas Llavín", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0, QuantityMode.Fixed, 4, cDesde4h, 7),
            Regla1D(empresaId, modelId, "Jambas Enganche", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0, QuantityMode.Fixed, 2, c2h, 8),
            Regla1D(empresaId, modelId, "Jambas Enganche", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0, QuantityMode.Fixed, 4, c3a4h, 8),
            Regla1D(empresaId, modelId, "Jambas Enganche", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0, QuantityMode.Fixed, 8, c6h, 8),

            // Cristal 1/4"
            Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -33, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -64, 0,
                QuantityMode.PerLeaf, 1, c2h, 9),
            Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, 0, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -64, 0,
                QuantityMode.PerLeaf, 1, c3hCristal, 9),
            Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -31, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -64, 0,
                QuantityMode.PerLeaf, 1, c4h, 9),
            Regla2D(empresaId, modelId, "Cristal 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, 0, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -64, 0,
                QuantityMode.PerLeaf, 1, c6hCristal, 9),

            // Goma / Vinil Cristal
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -33, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -64, 0,
                QuantityMode.PerLeaf, 1, c2h, 10),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, 0, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -64, 0,
                QuantityMode.PerLeaf, 1, c3hCristal, 10),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -31, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -64, 0,
                QuantityMode.PerLeaf, 1, c4h, 10),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, 0, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -64, 0,
                QuantityMode.PerLeaf, 1, c6hCristal, 10),

            // Felpa Perimetral
            Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -4, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0,
                QuantityMode.PerLeaf, 1, c2h, 11),
            Regla2D(empresaId, modelId, "Felpa Perimetral (Lateral)", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, 0, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0,
                QuantityMode.Fixed, 2, c3hHoja, 11),
            Regla2D(empresaId, modelId, "Felpa Perimetral (Central)", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -12, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0,
                QuantityMode.Fixed, 1, c3hHoja, 11),
            Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -2, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0,
                QuantityMode.PerLeaf, 1, c4h, 11),
            Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, 0, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -14, 0,
                QuantityMode.PerLeaf, 1, c6hHoja, 11)
        ];
    }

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
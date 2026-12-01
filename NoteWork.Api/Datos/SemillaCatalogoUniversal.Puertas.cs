using NoteWork.Shared.Entidades.Universal;
using NoteWork.Shared.Motor;

namespace NoteWork.Api.Datos;

public static partial class SemillaCatalogoUniversal
{
    private static ProductCutRule[] ConstruirReglasPuertaComercial(
        Guid empresaId, Guid modelId, Guid marcoId, Guid hojaId, Guid topeId,
        Guid barraRoscadaId, Guid barraEmpujeId, Guid cristalId, Guid gomaId)
    {
        // Descuentos exactos de Puerta Comercial (PUECOMRES):
        // Marco: Lateral = Alto - 1/8" (-2/16) | Cabezal y Rodapié = Ancho - 3 5/8" (-58/16)
        // Jambas Hoja: Alto - 2 5/8" (-42/16) (2 por hoja)
        // Cabezal y Alfeizar Hoja: 1h = Ancho - 8" (-128/16) | 2h = (Ancho / 2) - 6 1/8" (-98/16)
        // Tope / Junquillo y Cristal: ancho = Cabezal Hoja, alto = Alto - 8 5/8" (-138/16)
        // Barra Roscada (7' = 84"): 1h = Ancho - 6 5/8" (-106/16) | 2h = (Ancho / 2) - 4 3/4" (-76/16) (2 por hoja)
        // Barra Empuje (16' = 192"): 1h = Ancho - 4 7/8" (-78/16) | 2h = (Ancho / 2) - 3" (-48/16) (1 por hoja)
        var c1h = CondJson(new RuleCondition(MaxLeafCount: 1));
        var c2h = CondJson(new RuleCondition(MinLeafCount: 2));

        return
        [
            // Marco
            Regla1D(empresaId, modelId, "Lateral Marco", marcoId, DimensionAxis.Height, DivisorSource.ConstantOne, -2, 0, QuantityMode.Fixed, 2, null, 1),
            Regla1D(empresaId, modelId, "Cabezal Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -58, 0, QuantityMode.Fixed, 1, null, 2),
            Regla1D(empresaId, modelId, "Rodapié Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -58, 0, QuantityMode.Fixed, 1, null, 3),

            // Hoja (Cabezal, Alfeizar y Jambas)
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.ConstantOne, -128, 0, QuantityMode.PerLeaf, 1, c1h, 4),
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -98, 0, QuantityMode.PerLeaf, 1, c2h, 4),
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.ConstantOne, -128, 0, QuantityMode.PerLeaf, 1, c1h, 5),
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -98, 0, QuantityMode.PerLeaf, 1, c2h, 5),
            Regla1D(empresaId, modelId, "Jambas Hoja", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -42, 0, QuantityMode.PerLeaf, 2, null, 6),

            // Tope / Junquillo Perimetral (2 horizontales + 2 verticales por hoja)
            Regla1D(empresaId, modelId, "Tope Horizontal", topeId, DimensionAxis.Width, DivisorSource.ConstantOne, -128, 0, QuantityMode.PerLeaf, 2, c1h, 7),
            Regla1D(empresaId, modelId, "Tope Horizontal", topeId, DimensionAxis.Width, DivisorSource.LeafCount, -98, 0, QuantityMode.PerLeaf, 2, c2h, 7),
            Regla1D(empresaId, modelId, "Tope Vertical", topeId, DimensionAxis.Height, DivisorSource.ConstantOne, -138, 0, QuantityMode.PerLeaf, 2, null, 8),

            // Barra Roscada (2 por hoja) y Barra de Empuje (1 por hoja)
            Regla1D(empresaId, modelId, "Barra Roscada", barraRoscadaId, DimensionAxis.Width, DivisorSource.ConstantOne, -106, 0, QuantityMode.PerLeaf, 2, c1h, 9),
            Regla1D(empresaId, modelId, "Barra Roscada", barraRoscadaId, DimensionAxis.Width, DivisorSource.LeafCount, -76, 0, QuantityMode.PerLeaf, 2, c2h, 9),
            Regla1D(empresaId, modelId, "Barra Empuje", barraEmpujeId, DimensionAxis.Width, DivisorSource.ConstantOne, -78, 0, QuantityMode.PerLeaf, 1, c1h, 10),
            Regla1D(empresaId, modelId, "Barra Empuje", barraEmpujeId, DimensionAxis.Width, DivisorSource.LeafCount, -48, 0, QuantityMode.PerLeaf, 1, c2h, 10),

            // Cristal 1/4" y Goma (1 por hoja — corrige bug de FoxPro en 2 hojas)
            Regla2D(empresaId, modelId, "Cristal Puerta 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, -128, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -138, 0,
                QuantityMode.PerLeaf, 1, c1h, 11),
            Regla2D(empresaId, modelId, "Cristal Puerta 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -98, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -138, 0,
                QuantityMode.PerLeaf, 1, c2h, 11),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.ConstantOne, -128, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -138, 0,
                QuantityMode.PerLeaf, 1, c1h, 12),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -98, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -138, 0,
                QuantityMode.PerLeaf, 1, c2h, 12)
        ];
    }

    private static ProductCutRule[] ConstruirReglasPuertaResidencial(
        Guid empresaId, Guid modelId, Guid marcoId, Guid hojaId, Guid topeId,
        Guid barraRoscadaId, Guid barraEmpujeId, Guid cristalId, Guid gomaId)
    {
        // Descuentos exactos de Puerta Residencial (PUECOMRES):
        // Igual que Comercial en Marco, Jambas y 2 hojas; en 1 hoja:
        // Cabezal/Alfeizar/Tope Ancho = Ancho - 11 7/8" (-190/16) | Barra Roscada = Ancho - 10 1/2" (-168/16) | Sin Barra Empuje
        var c1h = CondJson(new RuleCondition(MaxLeafCount: 1));
        var c2h = CondJson(new RuleCondition(MinLeafCount: 2));

        return
        [
            // Marco
            Regla1D(empresaId, modelId, "Lateral Marco", marcoId, DimensionAxis.Height, DivisorSource.ConstantOne, -2, 0, QuantityMode.Fixed, 2, null, 1),
            Regla1D(empresaId, modelId, "Cabezal Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -58, 0, QuantityMode.Fixed, 1, null, 2),
            Regla1D(empresaId, modelId, "Rodapié Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -58, 0, QuantityMode.Fixed, 1, null, 3),

            // Hoja (Cabezal, Alfeizar y Jambas)
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.ConstantOne, -190, 0, QuantityMode.PerLeaf, 1, c1h, 4),
            Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -98, 0, QuantityMode.PerLeaf, 1, c2h, 4),
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.ConstantOne, -190, 0, QuantityMode.PerLeaf, 1, c1h, 5),
            Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -98, 0, QuantityMode.PerLeaf, 1, c2h, 5),
            Regla1D(empresaId, modelId, "Jambas Hoja", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -42, 0, QuantityMode.PerLeaf, 2, null, 6),

            // Tope / Junquillo Perimetral
            Regla1D(empresaId, modelId, "Tope Horizontal", topeId, DimensionAxis.Width, DivisorSource.ConstantOne, -190, 0, QuantityMode.PerLeaf, 2, c1h, 7),
            Regla1D(empresaId, modelId, "Tope Horizontal", topeId, DimensionAxis.Width, DivisorSource.LeafCount, -98, 0, QuantityMode.PerLeaf, 2, c2h, 7),
            Regla1D(empresaId, modelId, "Tope Vertical", topeId, DimensionAxis.Height, DivisorSource.ConstantOne, -138, 0, QuantityMode.PerLeaf, 2, null, 8),

            // Barra Roscada (2 por hoja) y Barra Empuje (solo en 2 hojas)
            Regla1D(empresaId, modelId, "Barra Roscada", barraRoscadaId, DimensionAxis.Width, DivisorSource.ConstantOne, -168, 0, QuantityMode.PerLeaf, 2, c1h, 9),
            Regla1D(empresaId, modelId, "Barra Roscada", barraRoscadaId, DimensionAxis.Width, DivisorSource.LeafCount, -76, 0, QuantityMode.PerLeaf, 2, c2h, 9),
            Regla1D(empresaId, modelId, "Barra Empuje", barraEmpujeId, DimensionAxis.Width, DivisorSource.LeafCount, -48, 0, QuantityMode.PerLeaf, 1, c2h, 10),

            // Cristal 1/4" y Goma
            Regla2D(empresaId, modelId, "Cristal Puerta 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, -190, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -138, 0,
                QuantityMode.PerLeaf, 1, c1h, 11),
            Regla2D(empresaId, modelId, "Cristal Puerta 1/4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -98, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -138, 0,
                QuantityMode.PerLeaf, 1, c2h, 11),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.ConstantOne, -190, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -138, 0,
                QuantityMode.PerLeaf, 1, c1h, 12),
            Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.LeafCount, -98, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -138, 0,
                QuantityMode.PerLeaf, 1, c2h, 12)
        ];
    }

    private static void AgregarHerrajesPuertaBatiente(
        AppDbContext db, Guid empresaId, Guid modelId, Guid pivoteId,
        Dictionary<string, MaterialCatalogItem> materiales)
    {
        db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modelId, pivoteId, HardwareCalculationBasis.PerLeaf, 1m, null, 1));
        if (materiales.TryGetValue("HER-CERR-P", out var mCerrP))
            db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modelId, mCerrP.Id, HardwareCalculationBasis.PerUnit, 1m, null, 2));
        if (materiales.TryGetValue("CONS-ESCUADRA", out var mEsc))
            db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modelId, mEsc.Id, HardwareCalculationBasis.PerLeaf, 4m, null, 3));
        if (materiales.TryGetValue("TOR-ENS-ALU", out var mTorEns))
        {
            db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modelId, mTorEns.Id, HardwareCalculationBasis.PerUnit, 12m, null, 4));
            db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modelId, mTorEns.Id, HardwareCalculationBasis.PerLeaf, 8m, null, 5));
        }
        if (materiales.TryGetValue("TOR-INST-TAR", out var mTorInst))
            db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modelId, mTorInst.Id, HardwareCalculationBasis.PerUnit, 8m, null, 6));
        if (materiales.TryGetValue("CONS-REMACHE", out var mRem))
            db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modelId, mRem.Id, HardwareCalculationBasis.PerUnit, 6m, null, 7));
        if (materiales.TryGetValue("CONS-SILICON", out var mSil))
            db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modelId, mSil.Id, HardwareCalculationBasis.PerimeterFeet, 0.06m, null, 8));
    }

    private static ProductCutRule[] ConstruirReglasPuertaCorrediza(
        Guid empresaId, Guid modelId, Guid marcoId, Guid rielBajoId, Guid hojaId,
        Guid cristalId, Guid gomaId, Guid felpaId,
        string condRielNormal, string condRielBajo) =>
    [
        Regla1D(empresaId, modelId, "Lateral Marco", marcoId, DimensionAxis.Height, DivisorSource.ConstantOne, -8, 0, QuantityMode.Fixed, 2, null, 1),
        Regla1D(empresaId, modelId, "Cabezal Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -4, 0, QuantityMode.Fixed, 1, null, 2),
        Regla1D(empresaId, modelId, "Riel Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -4, 0, QuantityMode.Fixed, 1, condRielNormal, 3),
        Regla1D(empresaId, modelId, "Riel Bajo", rielBajoId, DimensionAxis.Width, DivisorSource.ConstantOne, -4, 0, QuantityMode.Fixed, 1, condRielBajo, 4),
        Regla1D(empresaId, modelId, "Cabezal Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -16, 0, QuantityMode.PerLeaf, 1, null, 5),
        Regla1D(empresaId, modelId, "Alfeizar Hoja", hojaId, DimensionAxis.Width, DivisorSource.LeafCount, -16, 0, QuantityMode.PerLeaf, 1, null, 6),
        Regla1D(empresaId, modelId, "Jambas Llavín", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -28, 0, QuantityMode.PerLeaf, 1, null, 7),
        Regla1D(empresaId, modelId, "Jambas Enganche", hojaId, DimensionAxis.Height, DivisorSource.ConstantOne, -28, 0, QuantityMode.PerLeaf, 1, null, 8),
        Regla2D(empresaId, modelId, "Cristal Puerta 1/4\"", cristalId, MeasureMode.Rect2D,
            DimensionAxis.Width, DivisorSource.LeafCount, -48, 0,
            DimensionAxis.Height, DivisorSource.ConstantOne, -80, 0,
            QuantityMode.PerLeaf, 1, null, 9),
        Regla2D(empresaId, modelId, "Goma / Vinil Cristal", gomaId, MeasureMode.Perimeter1D,
            DimensionAxis.Width, DivisorSource.LeafCount, -48, 0,
            DimensionAxis.Height, DivisorSource.ConstantOne, -80, 0,
            QuantityMode.PerLeaf, 1, null, 10),
        Regla2D(empresaId, modelId, "Felpa Perimetral", felpaId, MeasureMode.Perimeter1D,
            DimensionAxis.Width, DivisorSource.LeafCount, -16, 0,
            DimensionAxis.Height, DivisorSource.ConstantOne, -28, 0,
            QuantityMode.PerLeaf, 1, null, 11)
    ];
}
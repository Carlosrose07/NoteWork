using Microsoft.EntityFrameworkCore;
using NoteWork.Shared.Entidades.Universal;
using NoteWork.Shared.Motor;

namespace NoteWork.Api.Datos;

public static partial class SemillaCatalogoUniversal
{
    private static void SembrarPersianasInicial(
        AppDbContext db,
        Guid empresaId,
        MaterialCatalogItem cristal14,
        MaterialCatalogItem gomaCristal,
        MaterialCatalogItem remachePop,
        MaterialCatalogItem tornilloInstTarugo,
        MaterialCatalogItem siliconSellador)
    {
        var catPersianas = new ProductCategory
        {
            EmpresaId = empresaId,
            Code = "LOUVER",
            Name = "Persianas",
            UsesLeaves = true,
            DefaultUnit = "in",
            SortOrder = 6
        };
        db.ProductCategories.Add(catPersianas);

        var aluPerCel = NuevoMaterial(empresaId, "ALU-PER-CEL", "Aluminio Celosía Persiana (21')", MaterialType.Linear1D, 252m, null, null, 1150m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluPerBal = NuevoMaterial(empresaId, "ALU-PER-BAL", "Aluminio Balancín Persiana (21')", MaterialType.Linear1D, 252m, null, null, 1350m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluPerMarco = NuevoMaterial(empresaId, "ALU-PER-MARCO", "Aluminio Cabezal / Alfeizar Persiana (21')", MaterialType.Linear1D, 252m, null, null, 1450m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluPerJamba = NuevoMaterial(empresaId, "ALU-PER-JAMBA", "Aluminio Jamba Persiana Lisa / Muñón (21')", MaterialType.Linear1D, 252m, null, null, 1550m, 10m, "Blanco,Bronce,Negro,Natural");
        var herOperador = NuevoMaterial(empresaId, "HER-OPE-PER", "Operador / Manivela de Persiana", MaterialType.Unit, null, null, null, 280m, 0m, "Natural,Blanco,Bronce,Negro");
        var torPer10 = NuevoMaterial(empresaId, "TOR-PER-10", "Tornillo Persiana 10 x 5/8\"", MaterialType.Unit, null, null, null, 2.50m, 5m, null);
        var torPerEmp = NuevoMaterial(empresaId, "TOR-PER-EMP", "Tornillo Empate Persiana 8 x 2 1/2\"", MaterialType.Unit, null, null, null, 4.50m, 5m, null);

        db.MaterialCatalog.AddRange(aluPerCel, aluPerBal, aluPerMarco, aluPerJamba, herOperador, torPer10, torPerEmp);

        RegistrarModelosPersianas(
            db, empresaId, catPersianas.Id,
            aluPerCel.Id, aluPerBal.Id, aluPerMarco.Id, aluPerJamba.Id,
            cristal14.Id, gomaCristal.Id, herOperador.Id, remachePop.Id,
            torPer10.Id, torPerEmp.Id, tornilloInstTarugo.Id, siliconSellador.Id,
            modelosExistentes: null);
    }

    private static async Task<bool> CalibrarPersianasExistentesAsync(
        AppDbContext db,
        Guid empresaId,
        Dictionary<string, MaterialCatalogItem> materiales,
        Dictionary<string, ProductModel> modelos)
    {
        if (modelos.ContainsKey("PER-A-ALU")
            && modelos.ContainsKey("PER-A-VID")
            && modelos.ContainsKey("PER-AA-ALU")
            && modelos.ContainsKey("PER-AA-VID"))
        {
            return false;
        }

        if (!materiales.TryGetValue("CRI-14", out var mCristal)
            || !materiales.TryGetValue("GOMA-CRI", out var mGoma)
            || !materiales.TryGetValue("CONS-REMACHE", out var mRemache)
            || !materiales.TryGetValue("TOR-INST-TAR", out var mTorInst)
            || !materiales.TryGetValue("CONS-SILICON", out var mSilicon))
        {
            return false;
        }

        var catPersianas = await db.ProductCategories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.EmpresaId == empresaId && c.Code == "LOUVER");

        if (catPersianas is null)
        {
            catPersianas = new ProductCategory
            {
                EmpresaId = empresaId,
                Code = "LOUVER",
                Name = "Persianas",
                UsesLeaves = true,
                DefaultUnit = "in",
                SortOrder = 6
            };
            db.ProductCategories.Add(catPersianas);
        }

        if (!materiales.TryGetValue("ALU-PER-CEL", out var mCel))
        {
            mCel = NuevoMaterial(empresaId, "ALU-PER-CEL", "Aluminio Celosía Persiana (21')", MaterialType.Linear1D, 252m, null, null, 1150m, 10m, "Blanco,Bronce,Negro,Natural");
            db.MaterialCatalog.Add(mCel);
        }

        if (!materiales.TryGetValue("ALU-PER-BAL", out var mBal))
        {
            mBal = NuevoMaterial(empresaId, "ALU-PER-BAL", "Aluminio Balancín Persiana (21')", MaterialType.Linear1D, 252m, null, null, 1350m, 10m, "Blanco,Bronce,Negro,Natural");
            db.MaterialCatalog.Add(mBal);
        }

        if (!materiales.TryGetValue("ALU-PER-MARCO", out var mMarco))
        {
            mMarco = NuevoMaterial(empresaId, "ALU-PER-MARCO", "Aluminio Cabezal / Alfeizar Persiana (21')", MaterialType.Linear1D, 252m, null, null, 1450m, 10m, "Blanco,Bronce,Negro,Natural");
            db.MaterialCatalog.Add(mMarco);
        }

        if (!materiales.TryGetValue("ALU-PER-JAMBA", out var mJamba))
        {
            mJamba = NuevoMaterial(empresaId, "ALU-PER-JAMBA", "Aluminio Jamba Persiana Lisa / Muñón (21')", MaterialType.Linear1D, 252m, null, null, 1550m, 10m, "Blanco,Bronce,Negro,Natural");
            db.MaterialCatalog.Add(mJamba);
        }

        if (!materiales.TryGetValue("HER-OPE-PER", out var mOperador))
        {
            mOperador = NuevoMaterial(empresaId, "HER-OPE-PER", "Operador / Manivela de Persiana", MaterialType.Unit, null, null, null, 280m, 0m, "Natural,Blanco,Bronce,Negro");
            db.MaterialCatalog.Add(mOperador);
        }

        if (!materiales.TryGetValue("TOR-PER-10", out var mTor10))
        {
            mTor10 = NuevoMaterial(empresaId, "TOR-PER-10", "Tornillo Persiana 10 x 5/8\"", MaterialType.Unit, null, null, null, 2.50m, 5m, null);
            db.MaterialCatalog.Add(mTor10);
        }

        if (!materiales.TryGetValue("TOR-PER-EMP", out var mTorEmp))
        {
            mTorEmp = NuevoMaterial(empresaId, "TOR-PER-EMP", "Tornillo Empate Persiana 8 x 2 1/2\"", MaterialType.Unit, null, null, null, 4.50m, 5m, null);
            db.MaterialCatalog.Add(mTorEmp);
        }

        RegistrarModelosPersianas(
            db, empresaId, catPersianas.Id,
            mCel.Id, mBal.Id, mMarco.Id, mJamba.Id,
            mCristal.Id, mGoma.Id, mOperador.Id, mRemache.Id,
            mTor10.Id, mTorEmp.Id, mTorInst.Id, mSilicon.Id,
            modelosExistentes: modelos);

        return true;
    }

    private static void RegistrarModelosPersianas(
        AppDbContext db,
        Guid empresaId,
        Guid categoryId,
        Guid celosiaAluId,
        Guid balancinId,
        Guid marcoId,
        Guid jambaId,
        Guid cristalId,
        Guid gomaId,
        Guid operadorId,
        Guid remacheId,
        Guid torPer10Id,
        Guid torPerEmpId,
        Guid torInstId,
        Guid siliconId,
        Dictionary<string, ProductModel>? modelosExistentes)
    {
        if (modelosExistentes is null || !modelosExistentes.ContainsKey("PER-A-ALU"))
        {
            var mod = NuevoModeloPersiana(empresaId, categoryId, "PER-A-ALU", "Persiana Tipo A — Aluminio", 1);
            db.ProductModels.Add(mod);
            db.ProductCutRules.AddRange(ConstruirReglasPersianaTipoA(empresaId, mod.Id, celosiaAluId, balancinId, marcoId, jambaId, cristalId, gomaId, esVidrio: false));
            db.ProductHardwareRules.AddRange(ConstruirHerrajesPersianaTipoA(empresaId, mod.Id, operadorId, remacheId, torPer10Id, torPerEmpId, torInstId, siliconId));
        }

        if (modelosExistentes is null || !modelosExistentes.ContainsKey("PER-A-VID"))
        {
            var mod = NuevoModeloPersiana(empresaId, categoryId, "PER-A-VID", "Persiana Tipo A — Vidrio", 2);
            db.ProductModels.Add(mod);
            db.ProductCutRules.AddRange(ConstruirReglasPersianaTipoA(empresaId, mod.Id, celosiaAluId, balancinId, marcoId, jambaId, cristalId, gomaId, esVidrio: true));
            db.ProductHardwareRules.AddRange(ConstruirHerrajesPersianaTipoA(empresaId, mod.Id, operadorId, remacheId, torPer10Id, torPerEmpId, torInstId, siliconId));
        }

        if (modelosExistentes is null || !modelosExistentes.ContainsKey("PER-AA-ALU"))
        {
            var mod = NuevoModeloPersiana(empresaId, categoryId, "PER-AA-ALU", "Persiana Doble AA — Aluminio", 3);
            db.ProductModels.Add(mod);
            db.ProductCutRules.AddRange(ConstruirReglasPersianaDobleAA(empresaId, mod.Id, celosiaAluId, balancinId, marcoId, jambaId, cristalId, gomaId, esVidrio: false));
            db.ProductHardwareRules.AddRange(ConstruirHerrajesPersianaDobleAA(empresaId, mod.Id, operadorId, remacheId, torPer10Id, torInstId, siliconId));
        }

        if (modelosExistentes is null || !modelosExistentes.ContainsKey("PER-AA-VID"))
        {
            var mod = NuevoModeloPersiana(empresaId, categoryId, "PER-AA-VID", "Persiana Doble AA — Vidrio", 4);
            db.ProductModels.Add(mod);
            db.ProductCutRules.AddRange(ConstruirReglasPersianaDobleAA(empresaId, mod.Id, celosiaAluId, balancinId, marcoId, jambaId, cristalId, gomaId, esVidrio: true));
            db.ProductHardwareRules.AddRange(ConstruirHerrajesPersianaDobleAA(empresaId, mod.Id, operadorId, remacheId, torPer10Id, torInstId, siliconId));
        }
    }

    private static ProductModel NuevoModeloPersiana(Guid empresaId, Guid categoryId, string code, string name, int sortOrder) => new()
    {
        EmpresaId = empresaId,
        CategoryId = categoryId,
        Code = code,
        Name = name,
        DefaultBoardThicknessSixteenths = 0,
        DefaultLaborMode = LaborMode.Percent,
        DefaultLaborValue = 25m,
        DefaultMarginPercent = 30m,
        SortOrder = sortOrder
    };

    // === PERSIANA TIPO A (PERA) ===
    // Cabezal y Alfeizar: ((Ancho - 1/4") / Div) - 1 1/2" (-24/16) | Cant: Div
    // Celosía Aluminio: ((Ancho - 1/4") / Div) - 1 3/4" (-28/16) | Vidrio: ((Ancho - 1/4") / Div) - 1 5/8" (-26/16) x 4"
    // Jambas: Alto - 1/4" (-4/16) | Lisa = Div + 1 | Con Muñón = Div - 1
    // Balancín (2 por cuerpo): <=9 cel (Alto - 3 3/4" [-60]), 10..18 (Alto - 6 1/4" [-100]), >=19 (Alto - 9 1/4" [-148])
    private static ProductCutRule[] ConstruirReglasPersianaTipoA(
        Guid empresaId, Guid modelId,
        Guid celosiaAluId, Guid balancinId, Guid marcoId, Guid jambaId,
        Guid cristalId, Guid gomaId, bool esVidrio)
    {
        var condPreMenosCuarto = CondJson(new RuleCondition(Dim1PreDivideOffsetSixteenths: -4));
        var condHasta9 = CondJson(new RuleCondition(MaxLouverCount: 9));
        var cond10a18 = CondJson(new RuleCondition(MinLouverCount: 10, MaxLouverCount: 18));
        var condDesde19 = CondJson(new RuleCondition(MinLouverCount: 19));

        var reglas = new List<ProductCutRule>
        {
            Regla1D(empresaId, modelId, "Jambas Lisas", jambaId, DimensionAxis.Height, DivisorSource.ConstantOne, -4, 0, QuantityMode.LeafCountPlusOne, 1, null, 1),
            Regla1D(empresaId, modelId, "Jambas Con Muñón", jambaId, DimensionAxis.Height, DivisorSource.ConstantOne, -4, 0, QuantityMode.LeafCountMinusOne, 1, null, 2),
            Regla1D(empresaId, modelId, "Cabezal Marco", marcoId, DimensionAxis.Width, DivisorSource.LeafCount, -24, 0, QuantityMode.PerLeaf, 1, condPreMenosCuarto, 3),
            Regla1D(empresaId, modelId, "Alfeizar Marco", marcoId, DimensionAxis.Width, DivisorSource.LeafCount, -24, 0, QuantityMode.PerLeaf, 1, condPreMenosCuarto, 4),
            Regla1D(empresaId, modelId, "Balancín", balancinId, DimensionAxis.Height, DivisorSource.ConstantOne, -60, 0, QuantityMode.PerLeaf, 2, condHasta9, 5),
            Regla1D(empresaId, modelId, "Balancín", balancinId, DimensionAxis.Height, DivisorSource.ConstantOne, -100, 0, QuantityMode.PerLeaf, 2, cond10a18, 5),
            Regla1D(empresaId, modelId, "Balancín", balancinId, DimensionAxis.Height, DivisorSource.ConstantOne, -148, 0, QuantityMode.PerLeaf, 2, condDesde19, 5),
            Regla1D(empresaId, modelId, "Goma / Vinil Persiana (Jambas)", gomaId, DimensionAxis.Height, DivisorSource.ConstantOne, -4, 0, QuantityMode.PerLeaf, 2, null, 7)
        };

        if (esVidrio)
        {
            reglas.Add(Regla2D(empresaId, modelId, "Celosías Vidrio 4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -26, 0,
                DimensionAxis.None, DivisorSource.ConstantOne, 64, 0,
                QuantityMode.PerLouver, 1, condPreMenosCuarto, 6));
            reglas.Add(Regla1D(empresaId, modelId, "Goma / Vinil Alfeizar", gomaId, DimensionAxis.Width, DivisorSource.LeafCount, -24, 0, QuantityMode.PerLeaf, 1, condPreMenosCuarto, 8));
        }
        else
        {
            reglas.Add(Regla1D(empresaId, modelId, "Celosías Aluminio", celosiaAluId, DimensionAxis.Width, DivisorSource.LeafCount, -28, 0, QuantityMode.PerLouver, 1, condPreMenosCuarto, 6));
        }

        return [.. reglas];
    }

    // === PERSIANA DOBLE AA (PERAA) ===
    // Cabezal y Alfeizar corridos: Ancho - 1/4" (-4/16) | Cant: 1
    // Celosía Aluminio: ((Ancho - 1/4") / Div) - 2" (-32/16) | Vidrio: ((Ancho - 3/8") / Div) - 2" (-32/16) x 4"
    // Jambas: Alto - 5/8" (-10/16) | Lisa = Div + 1 | Con Muñón = Div - 1
    // Balancín (2 por cuerpo): <=9 cel (Alto - 4 1/8" [-66]), 10..18 (Alto - 6 5/8" [-106]), >=19 (Alto - 9 5/8" [-154])
    private static ProductCutRule[] ConstruirReglasPersianaDobleAA(
        Guid empresaId, Guid modelId,
        Guid celosiaAluId, Guid balancinId, Guid marcoId, Guid jambaId,
        Guid cristalId, Guid gomaId, bool esVidrio)
    {
        var condPreAlu = CondJson(new RuleCondition(Dim1PreDivideOffsetSixteenths: -4));
        var condPreVid = CondJson(new RuleCondition(Dim1PreDivideOffsetSixteenths: -6));
        var condHasta9 = CondJson(new RuleCondition(MaxLouverCount: 9));
        var cond10a18 = CondJson(new RuleCondition(MinLouverCount: 10, MaxLouverCount: 18));
        var condDesde19 = CondJson(new RuleCondition(MinLouverCount: 19));

        var reglas = new List<ProductCutRule>
        {
            Regla1D(empresaId, modelId, "Jambas Lisas", jambaId, DimensionAxis.Height, DivisorSource.ConstantOne, -10, 0, QuantityMode.LeafCountPlusOne, 1, null, 1),
            Regla1D(empresaId, modelId, "Jambas Con Muñón", jambaId, DimensionAxis.Height, DivisorSource.ConstantOne, -10, 0, QuantityMode.LeafCountMinusOne, 1, null, 2),
            Regla1D(empresaId, modelId, "Cabezal Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -4, 0, QuantityMode.Fixed, 1, null, 3),
            Regla1D(empresaId, modelId, "Alfeizar Marco", marcoId, DimensionAxis.Width, DivisorSource.ConstantOne, -4, 0, QuantityMode.Fixed, 1, null, 4),
            Regla1D(empresaId, modelId, "Balancín", balancinId, DimensionAxis.Height, DivisorSource.ConstantOne, -66, 0, QuantityMode.PerLeaf, 2, condHasta9, 5),
            Regla1D(empresaId, modelId, "Balancín", balancinId, DimensionAxis.Height, DivisorSource.ConstantOne, -106, 0, QuantityMode.PerLeaf, 2, cond10a18, 5),
            Regla1D(empresaId, modelId, "Balancín", balancinId, DimensionAxis.Height, DivisorSource.ConstantOne, -154, 0, QuantityMode.PerLeaf, 2, condDesde19, 5),
            Regla1D(empresaId, modelId, "Goma / Vinil Persiana (Jambas)", gomaId, DimensionAxis.Height, DivisorSource.ConstantOne, -10, 0, QuantityMode.PerLeaf, 2, null, 7)
        };

        if (esVidrio)
        {
            reglas.Add(Regla2D(empresaId, modelId, "Celosías Vidrio 4\"", cristalId, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.LeafCount, -32, 0,
                DimensionAxis.None, DivisorSource.ConstantOne, 64, 0,
                QuantityMode.PerLouver, 1, condPreVid, 6));
            reglas.Add(Regla1D(empresaId, modelId, "Goma / Vinil Alfeizar", gomaId, DimensionAxis.Width, DivisorSource.ConstantOne, -4, 0, QuantityMode.Fixed, 1, null, 8));
        }
        else
        {
            reglas.Add(Regla1D(empresaId, modelId, "Celosías Aluminio", celosiaAluId, DimensionAxis.Width, DivisorSource.LeafCount, -32, 0, QuantityMode.PerLouver, 1, condPreAlu, 6));
        }

        return [.. reglas];
    }

    private static ProductHardwareRule[] ConstruirHerrajesPersianaTipoA(
        Guid empresaId, Guid modelId,
        Guid operadorId, Guid remacheId, Guid torPer10Id, Guid torPerEmpId,
        Guid torInstId, Guid siliconId)
    {
        var condHasta9 = CondJson(new RuleCondition(MaxLouverCount: 9));
        var cond10a18 = CondJson(new RuleCondition(MinLouverCount: 10, MaxLouverCount: 18));
        var condDesde19 = CondJson(new RuleCondition(MinLouverCount: 19));
        var condAltoHasta44 = CondJson(new RuleCondition(MaxHeightSixteenths: 704)); // <= 44"
        var condAltoMas44 = CondJson(new RuleCondition(MinHeightSixteenths: 705));   // > 44"

        return
        [
            ReglaHerraje(empresaId, modelId, operadorId, HardwareCalculationBasis.PerLeaf, 1m, condHasta9, 1),
            ReglaHerraje(empresaId, modelId, operadorId, HardwareCalculationBasis.PerLeaf, 2m, cond10a18, 2),
            ReglaHerraje(empresaId, modelId, operadorId, HardwareCalculationBasis.PerLeaf, 3m, condDesde19, 3),
            ReglaHerraje(empresaId, modelId, remacheId, HardwareCalculationBasis.PerLouver, 4m, null, 4),
            ReglaHerraje(empresaId, modelId, torPer10Id, HardwareCalculationBasis.PerLeaf, 4m, null, 5),
            ReglaHerraje(empresaId, modelId, torPerEmpId, HardwareCalculationBasis.PerLeafMinusOne, 2m, condAltoHasta44, 6),
            ReglaHerraje(empresaId, modelId, torPerEmpId, HardwareCalculationBasis.PerLeafMinusOne, 3m, condAltoMas44, 7),
            ReglaHerraje(empresaId, modelId, torInstId, HardwareCalculationBasis.PerUnit, 6m, null, 8),
            ReglaHerraje(empresaId, modelId, siliconId, HardwareCalculationBasis.PerimeterFeet, 0.05m, null, 9)
        ];
    }

    private static ProductHardwareRule[] ConstruirHerrajesPersianaDobleAA(
        Guid empresaId, Guid modelId,
        Guid operadorId, Guid remacheId, Guid torPer10Id,
        Guid torInstId, Guid siliconId)
    {
        var condHasta9 = CondJson(new RuleCondition(MaxLouverCount: 9));
        var cond10a18 = CondJson(new RuleCondition(MinLouverCount: 10, MaxLouverCount: 18));
        var condDesde19 = CondJson(new RuleCondition(MinLouverCount: 19));
        var condAltoHasta36 = CondJson(new RuleCondition(MaxHeightSixteenths: 576));                             // <= 36" (E=2 -> 2+6=8)
        var condAlto36a50 = CondJson(new RuleCondition(MinHeightSixteenths: 577, MaxHeightSixteenths: 800));     // 36"..50" (E=3 -> 3+6=9)
        var condAltoMas50 = CondJson(new RuleCondition(MinHeightSixteenths: 801));                               // > 50" (E=4 -> 4+6=10)

        return
        [
            ReglaHerraje(empresaId, modelId, operadorId, HardwareCalculationBasis.PerLeaf, 1m, condHasta9, 1),
            ReglaHerraje(empresaId, modelId, operadorId, HardwareCalculationBasis.PerLeaf, 2m, cond10a18, 2),
            ReglaHerraje(empresaId, modelId, operadorId, HardwareCalculationBasis.PerLeaf, 3m, condDesde19, 3),
            ReglaHerraje(empresaId, modelId, remacheId, HardwareCalculationBasis.PerLouver, 4m, null, 4),
            ReglaHerraje(empresaId, modelId, torPer10Id, HardwareCalculationBasis.PerUnit, 8m, null, 5),
            ReglaHerraje(empresaId, modelId, torPer10Id, HardwareCalculationBasis.PerLeafMinusOne, 8m, condAltoHasta36, 6),
            ReglaHerraje(empresaId, modelId, torPer10Id, HardwareCalculationBasis.PerLeafMinusOne, 9m, condAlto36a50, 7),
            ReglaHerraje(empresaId, modelId, torPer10Id, HardwareCalculationBasis.PerLeafMinusOne, 10m, condAltoMas50, 8),
            ReglaHerraje(empresaId, modelId, torInstId, HardwareCalculationBasis.PerUnit, 6m, null, 9),
            ReglaHerraje(empresaId, modelId, siliconId, HardwareCalculationBasis.PerimeterFeet, 0.05m, null, 10)
        ];
    }
}
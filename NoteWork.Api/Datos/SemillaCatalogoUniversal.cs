using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using NoteWork.Shared.Entidades.Universal;
using NoteWork.Shared.Motor;

namespace NoteWork.Api.Datos;

/// <summary>
/// Siembra el catálogo inicial del Motor Universal para una empresa
/// (Ventanas, Puertas, Persianas, Gabinetes, Closets y Cristales) con descuentos exactos de taller en 1/16".
/// </summary>
public static partial class SemillaCatalogoUniversal
{
    private static readonly JsonSerializerOptions JsonOpciones = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static async Task SembrarSiEstaVacioAsync(AppDbContext db, Guid empresaId)

    {
        var yaTieneCatalogo = await db.ProductCategories
            .IgnoreQueryFilters()
            .AnyAsync(c => c.EmpresaId == empresaId);

        if (yaTieneCatalogo)
        {
            await CalibrarCatalogoExistenteAsync(db, empresaId);
            return;
        }

        // --- 1. CATEGORÍAS (controlan los campos visibles en el formulario móvil) ---
        var catVentanas = new ProductCategory
        {
            EmpresaId = empresaId,
            Code = "WINDOW",
            Name = "Ventanas",
            UsesLeaves = true,
            UsesLowTrack = true,
            DefaultUnit = "in",
            SortOrder = 1
        };

        var catPuertas = new ProductCategory
        {
            EmpresaId = empresaId,
            Code = "DOOR",
            Name = "Puertas",
            UsesLeaves = true,
            UsesLowTrack = true,
            DefaultUnit = "in",
            SortOrder = 2
        };

        var catGabinetes = new ProductCategory
        {
            EmpresaId = empresaId,
            Code = "CABINET",
            Name = "Gabinetes",
            UsesDepth = true,
            UsesDoors = true,
            UsesDrawers = true,
            UsesShelves = true,
            DefaultUnit = "in",
            SortOrder = 3
        };

        var catClosets = new ProductCategory
        {
            EmpresaId = empresaId,
            Code = "CLOSET",
            Name = "Closets",
            UsesDepth = true,
            UsesDoors = true,
            UsesDrawers = true,
            UsesShelves = true,
            DefaultUnit = "in",
            SortOrder = 4
        };

        var catCristales = new ProductCategory
        {
            EmpresaId = empresaId,
            Code = "GLASS",
            Name = "Cristales y Espejos",
            DefaultUnit = "in",
            SortOrder = 5
        };

        db.ProductCategories.AddRange(catVentanas, catPuertas, catGabinetes, catClosets, catCristales);

        // --- 2. CATÁLOGO BASE DE MATERIALES (costos editables por cada empresa) ---
        var aluP65Marco = NuevoMaterial(empresaId, "ALU-P65-MARCO", "Aluminio P-65 Marco / Cabezal (21')", MaterialType.Linear1D, 252m, null, null, 1850m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluP65RielBajo = NuevoMaterial(empresaId, "ALU-P65-RIELB", "Aluminio P-65 Riel Bajo (21')", MaterialType.Linear1D, 252m, null, null, 2100m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluP65Hoja = NuevoMaterial(empresaId, "ALU-P65-HOJA", "Aluminio P-65 Hoja / Llavín (21')", MaterialType.Linear1D, 252m, null, null, 1650m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluP92Marco = NuevoMaterial(empresaId, "ALU-P92-MARCO", "Aluminio P-92 Marco / Cabezal (21')", MaterialType.Linear1D, 252m, null, null, 2450m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluP92RielBajo = NuevoMaterial(empresaId, "ALU-P92-RIELB", "Aluminio P-92 Riel Bajo (21')", MaterialType.Linear1D, 252m, null, null, 2650m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluP92Hoja = NuevoMaterial(empresaId, "ALU-P92-HOJA", "Aluminio P-92 Hoja / Llavín (21')", MaterialType.Linear1D, 252m, null, null, 2250m, 10m, "Blanco,Bronce,Negro,Natural");

        // Perfiles de Puertas Comerciales y Residenciales (21' = 252", Empuje 16' = 192", Roscada 7' = 84")
        var aluPtaMarco = NuevoMaterial(empresaId, "ALU-PTA-MARCO", "Aluminio Puerta Marco (21')", MaterialType.Linear1D, 252m, null, null, 2950m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluPtaHoja = NuevoMaterial(empresaId, "ALU-PTA-HOJA", "Aluminio Puerta Hoja / Jamba (21')", MaterialType.Linear1D, 252m, null, null, 2750m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluPtaTope = NuevoMaterial(empresaId, "ALU-PTA-TOPE", "Aluminio Tope / Junquillo Puerta (21')", MaterialType.Linear1D, 252m, null, null, 980m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluBarraRosc = NuevoMaterial(empresaId, "ALU-BARRA-ROSC", "Barra Roscada Aluminio Puerta (7')", MaterialType.Linear1D, 84m, null, null, 320m, 5m, "Blanco,Bronce,Negro,Natural");
        var aluBarraEmp = NuevoMaterial(empresaId, "ALU-BARRA-EMP", "Barra de Empuje Aluminio Puerta (16')", MaterialType.Linear1D, 192m, null, null, 1850m, 8m, "Blanco,Bronce,Negro,Natural");

        var aluTradMarco = NuevoMaterial(empresaId, "ALU-TRAD-MARCO", "Aluminio Ventana Tradicional Marco / Cabezal (21')", MaterialType.Linear1D, 252m, null, null, 1350m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluTradRiel = NuevoMaterial(empresaId, "ALU-TRAD-RIEL", "Aluminio Ventana Tradicional Riel Inferior (21')", MaterialType.Linear1D, 252m, null, null, 1450m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluTradHoja = NuevoMaterial(empresaId, "ALU-TRAD-HOJA", "Aluminio Ventana Tradicional Hoja / Llavín (21')", MaterialType.Linear1D, 252m, null, null, 1250m, 10m, "Blanco,Bronce,Negro,Natural");
        var aluCanalU = NuevoMaterial(empresaId, "ALU-CANAL-U", "Canaleta U Aluminio 3/4\" para Cristal (21')", MaterialType.Linear1D, 252m, null, null, 680m, 8m, "Blanco,Bronce,Negro,Natural");

        var tuboColgador = NuevoMaterial(empresaId, "TUBO-OVAL", "Tubo Ovalado Colgador Cromado (12')", MaterialType.Linear1D, 144m, null, null, 450m, 5m, "Cromado,Negro");
        var tapacantoPvc = NuevoMaterial(empresaId, "TAPA-PVC", "Tapacanto PVC 1mm (por pie)", MaterialType.Linear1D, null, null, null, 15m, 10m, "Blanco,Roble,Nogal,Gris");
        var gomaCristal = NuevoMaterial(empresaId, "GOMA-CRI", "Goma / Vinil para Cristal (por pie)", MaterialType.Linear1D, null, null, null, 12m, 5m, "Negro,Gris");
        var felpaAluminio = NuevoMaterial(empresaId, "FELPA-ALU", "Felpa Perimetral Sellado Aluminio (por pie)", MaterialType.Linear1D, null, null, null, 8m, 5m, "Negro,Gris");

        var cristal14 = NuevoMaterial(empresaId, "CRI-14", "Cristal Claro 1/4\" (130\" x 84\")", MaterialType.Sheet2D, null, 130m, 84m, 6800m, 12m, "Claro,Bronce,Gris,Esmerilado");
        var melamina34 = NuevoMaterial(empresaId, "MEL-34", "Plancha Melamina 3/4\" (48\" x 96\")", MaterialType.Sheet2D, null, 48m, 96m, 3400m, 12m, "Blanco,Roble,Nogal,Gris,Antracita");
        var fondoMdf14 = NuevoMaterial(empresaId, "MDF-14", "Plancha Fondo MDF 1/4\" (48\" x 96\")", MaterialType.Sheet2D, null, 48m, 96m, 1250m, 10m, "Blanco,Crudo");

        var ruedaVentana = NuevoMaterial(empresaId, "HER-RUEDA-V", "Rueda de Ventana Corrediza", MaterialType.Unit, null, null, null, 95m, 0m, null);
        var guiaVentanaTrad = NuevoMaterial(empresaId, "HER-GUIA-TRAD", "Guía Superior Ventana Tradicional", MaterialType.Unit, null, null, null, 35m, 0m, null);
        var ruedaPuerta = NuevoMaterial(empresaId, "HER-RUEDA-P", "Rueda Pesada Puerta Corrediza", MaterialType.Unit, null, null, null, 240m, 0m, null);
        var pivotePuerta = NuevoMaterial(empresaId, "HER-PIV-PTA", "Pivote / Bisagra Puerta Comercial (Set)", MaterialType.Unit, null, null, null, 850m, 0m, "Blanco,Negro,Plata,Bronce");
        var cerraduraVentana = NuevoMaterial(empresaId, "HER-CERR-V", "Pestillo / Cerradura de Ventana", MaterialType.Unit, null, null, null, 320m, 0m, "Blanco,Negro,Bronce");
        var cerraduraPuerta = NuevoMaterial(empresaId, "HER-CERR-P", "Cerradura de Puerta", MaterialType.Unit, null, null, null, 1150m, 0m, "Blanco,Negro,Plata");
        var bisagraCazoleta = NuevoMaterial(empresaId, "HER-BIS-CAZ", "Bisagra Cazoleta Cierre Suave", MaterialType.Unit, null, null, null, 110m, 0m, null);
        var correderaPar = NuevoMaterial(empresaId, "HER-CORR-PAR", "Corredera Telescópica (Par)", MaterialType.Unit, null, null, null, 420m, 0m, null);
        var tirador = NuevoMaterial(empresaId, "HER-TIRADOR", "Tirador / Jaladera Estándar", MaterialType.Unit, null, null, null, 160m, 0m, "Negro,Plata,Dorado");
        var soporteTubo = NuevoMaterial(empresaId, "HER-SOP-TUBO", "Soporte Lateral para Tubo Ovalado", MaterialType.Unit, null, null, null, 65m, 0m, "Cromado,Negro");

        var tornilloEnsAlu = NuevoMaterial(empresaId, "TOR-ENS-ALU", "Tornillo Ensamblaje Aluminio #8 x 1\"", MaterialType.Unit, null, null, null, 3.50m, 5m, null);
        var tornilloEnsMel = NuevoMaterial(empresaId, "TOR-ENS-MEL", "Tornillo Ensamblaje Melamina / Confirmat 2\"", MaterialType.Unit, null, null, null, 4.00m, 5m, null);
        var tornilloBisagra = NuevoMaterial(empresaId, "TOR-BISAGRA", "Tornillo Herraje / Bisagra 5/8\"", MaterialType.Unit, null, null, null, 2.00m, 5m, null);
        var tornilloInstTarugo = NuevoMaterial(empresaId, "TOR-INST-TAR", "Tornillo Instalación 2 1/2\" + Tarugo 1/4\" (Set)", MaterialType.Unit, null, null, null, 12.00m, 5m, null);
        var siliconSellador = NuevoMaterial(empresaId, "CONS-SILICON", "Tubo de Silicón Sellador 300ml", MaterialType.Unit, null, null, null, 260.00m, 0m, "Transparente,Blanco,Negro,Bronce");
        var remachePop = NuevoMaterial(empresaId, "CONS-REMACHE", "Remache Pop Aluminio 1/8\" x 1/2\"", MaterialType.Unit, null, null, null, 2.50m, 5m, null);
        var escuadraAlu = NuevoMaterial(empresaId, "CONS-ESCUADRA", "Escuadra / Ángulo Ensamblaje Aluminio", MaterialType.Unit, null, null, null, 25.00m, 0m, null);
        var tapatornilloPvc = NuevoMaterial(empresaId, "CONS-TAPATOR", "Tapatornillo Adhesivo PVC", MaterialType.Unit, null, null, null, 1.50m, 5m, "Blanco,Roble,Nogal,Gris,Antracita");
        var topeGoma = NuevoMaterial(empresaId, "CONS-TOPE", "Tope Amortiguador Goma (Puerta / Gaveta)", MaterialType.Unit, null, null, null, 3.00m, 0m, null);

        db.MaterialCatalog.AddRange(
            aluP65Marco, aluP65RielBajo, aluP65Hoja,
            aluP92Marco, aluP92RielBajo, aluP92Hoja,
            aluPtaMarco, aluPtaHoja, aluPtaTope, aluBarraRosc, aluBarraEmp,
            aluTradMarco, aluTradRiel, aluTradHoja, aluCanalU,
            tuboColgador, tapacantoPvc, gomaCristal, felpaAluminio,
            cristal14, melamina34, fondoMdf14,
            ruedaVentana, guiaVentanaTrad, ruedaPuerta, pivotePuerta, cerraduraVentana, cerraduraPuerta,
            bisagraCazoleta, correderaPar, tirador, soporteTubo,
            tornilloEnsAlu, tornilloEnsMel, tornilloBisagra, tornilloInstTarugo,
            siliconSellador, remachePop, escuadraAlu, tapatornilloPvc, topeGoma);

        // --- 3. MODELOS FABRICABLES ---
        var modVentanaP65 = new ProductModel
        {
            EmpresaId = empresaId,
            CategoryId = catVentanas.Id,
            Code = "VENT-P65",
            Name = "Ventana Corrediza P-65",
            DefaultBoardThicknessSixteenths = 0,
            DefaultLaborMode = LaborMode.Percent,
            DefaultLaborValue = 25m,
            DefaultMarginPercent = 30m,
            SortOrder = 1
        };

        var modVentanaP92 = new ProductModel
        {
            EmpresaId = empresaId,
            CategoryId = catVentanas.Id,
            Code = "VENT-P92",
            Name = "Ventana Corrediza P-92",
            DefaultBoardThicknessSixteenths = 0,
            DefaultLaborMode = LaborMode.Percent,
            DefaultLaborValue = 25m,
            DefaultMarginPercent = 30m,
            SortOrder = 2
        };

        var modVentanaTrad = new ProductModel
        {
            EmpresaId = empresaId,
            CategoryId = catVentanas.Id,
            Code = "VENT-TRAD",
            Name = "Ventana Corrediza Tradicional",
            DefaultBoardThicknessSixteenths = 0,
            DefaultLaborMode = LaborMode.Percent,
            DefaultLaborValue = 25m,
            DefaultMarginPercent = 30m,
            SortOrder = 3
        };

        var modPuertaCom = new ProductModel
        {
            EmpresaId = empresaId,
            CategoryId = catPuertas.Id,
            Code = "PTA-COM",
            Name = "Puerta Comercial",
            DefaultBoardThicknessSixteenths = 0,
            DefaultLaborMode = LaborMode.PerSqFt,
            DefaultLaborValue = 180m,
            DefaultMarginPercent = 30m,
            SortOrder = 1
        };

        var modPuertaRes = new ProductModel
        {
            EmpresaId = empresaId,
            CategoryId = catPuertas.Id,
            Code = "PTA-RES",
            Name = "Puerta Residencial",
            DefaultBoardThicknessSixteenths = 0,
            DefaultLaborMode = LaborMode.PerSqFt,
            DefaultLaborValue = 180m,
            DefaultMarginPercent = 30m,
            SortOrder = 2
        };

        var modPuertaCorr = new ProductModel
        {
            EmpresaId = empresaId,
            CategoryId = catPuertas.Id,
            Code = "PTA-CORR",
            Name = "Puerta Corrediza Comercial",
            DefaultBoardThicknessSixteenths = 0,
            DefaultLaborMode = LaborMode.PerSqFt,
            DefaultLaborValue = 180m,
            DefaultMarginPercent = 30m,
            SortOrder = 3
        };

        var modGabineteBase = new ProductModel
        {
            EmpresaId = empresaId,
            CategoryId = catGabinetes.Id,
            Code = "GAB-BASE",
            Name = "Gabinete Base Cocina (3/4\")",
            DefaultBoardThicknessSixteenths = 12,
            DefaultLaborMode = LaborMode.Percent,
            DefaultLaborValue = 35m,
            DefaultMarginPercent = 35m,
            SortOrder = 1
        };

        var modGabineteAereo = new ProductModel
        {
            EmpresaId = empresaId,
            CategoryId = catGabinetes.Id,
            Code = "GAB-AEREO",
            Name = "Gabinete Aéreo / Pared Cocina (3/4\")",
            DefaultBoardThicknessSixteenths = 12,
            DefaultLaborMode = LaborMode.Percent,
            DefaultLaborValue = 35m,
            DefaultMarginPercent = 35m,
            SortOrder = 2
        };

        var modClosetModular = new ProductModel
        {
            EmpresaId = empresaId,
            CategoryId = catClosets.Id,
            Code = "CLOSET-MOD",
            Name = "Closet Modular Melamina (3/4\")",
            DefaultBoardThicknessSixteenths = 12,
            DefaultLaborMode = LaborMode.Percent,
            DefaultLaborValue = 35m,
            DefaultMarginPercent = 35m,
            SortOrder = 1
        };

        var modCristalFijo = new ProductModel
        {
            EmpresaId = empresaId,
            CategoryId = catCristales.Id,
            Code = "CRI-FIJO",
            Name = "Cristal Fijo con Canaleta U",
            DefaultBoardThicknessSixteenths = 0,
            DefaultLaborMode = LaborMode.Percent,
            DefaultLaborValue = 25m,
            DefaultMarginPercent = 30m,
            SortOrder = 1
        };

        var modCristalNeto = new ProductModel
        {
            EmpresaId = empresaId,
            CategoryId = catCristales.Id,
            Code = "CRI-NETO",
            Name = "Cristal / Espejo Corte Neto",
            DefaultBoardThicknessSixteenths = 0,
            DefaultLaborMode = LaborMode.Percent,
            DefaultLaborValue = 20m,
            DefaultMarginPercent = 30m,
            SortOrder = 2
        };

        db.ProductModels.AddRange(
            modVentanaP65, modVentanaP92, modVentanaTrad,
            modPuertaCom, modPuertaRes, modPuertaCorr,
            modGabineteBase, modGabineteAereo,
            modClosetModular,
            modCristalFijo, modCristalNeto);

        // Condiciones JSON reutilizables
        var condRielNormal = CondJson(new RuleCondition(IsLowTrack: false));
        var condRielBajo = CondJson(new RuleCondition(IsLowTrack: true));
        var condHasta3Hojas = CondJson(new RuleCondition(MaxLeafCount: 3));
        var condDesde4Hojas = CondJson(new RuleCondition(MinLeafCount: 4));
        var condConPuertas = CondJson(new RuleCondition(MinDoorCount: 1));
        var condPuertasSinGaveta = CondJson(new RuleCondition(MinDoorCount: 1, MaxDrawerCount: 0));
        var condPuertasConGaveta = CondJson(new RuleCondition(MinDoorCount: 1, MinDrawerCount: 1));
        var condConGavetas = CondJson(new RuleCondition(MinDrawerCount: 1));
        var condConRepisas = CondJson(new RuleCondition(MinShelfCount: 1));

        // --- 4. REGLAS DE CORTE CALIBRADAS (PRECISIÓN 1/16") ---
        db.ProductCutRules.AddRange(
            ConstruirReglasVentanaP65(
                empresaId, modVentanaP65.Id, aluP65Marco.Id, aluP65RielBajo.Id, aluP65Hoja.Id,
                cristal14.Id, gomaCristal.Id, felpaAluminio.Id, condRielNormal, condRielBajo));

        db.ProductCutRules.AddRange(
            ConstruirReglasVentanaP92(
                empresaId, modVentanaP92.Id, aluP92Marco.Id, aluP92RielBajo.Id, aluP92Hoja.Id,
                cristal14.Id, gomaCristal.Id, felpaAluminio.Id, condRielNormal, condRielBajo));

        db.ProductCutRules.AddRange(
            ConstruirReglasVentanaTradicional(
                empresaId, modVentanaTrad.Id, aluTradMarco.Id, aluTradRiel.Id, aluP65RielBajo.Id, aluTradHoja.Id,
                cristal14.Id, gomaCristal.Id, felpaAluminio.Id, condRielNormal, condRielBajo));

        db.ProductCutRules.AddRange(
            ConstruirReglasPuertaComercial(
                empresaId, modPuertaCom.Id, aluPtaMarco.Id, aluPtaHoja.Id, aluPtaTope.Id,
                aluBarraRosc.Id, aluBarraEmp.Id, cristal14.Id, gomaCristal.Id));

        db.ProductCutRules.AddRange(
            ConstruirReglasPuertaResidencial(
                empresaId, modPuertaRes.Id, aluPtaMarco.Id, aluPtaHoja.Id, aluPtaTope.Id,
                aluBarraRosc.Id, aluBarraEmp.Id, cristal14.Id, gomaCristal.Id));

        db.ProductCutRules.AddRange(
            ConstruirReglasPuertaCorrediza(
                empresaId, modPuertaCorr.Id, aluPtaMarco.Id, aluP65RielBajo.Id, aluPtaHoja.Id,
                cristal14.Id, gomaCristal.Id, felpaAluminio.Id, condRielNormal, condRielBajo));

        db.ProductCutRules.AddRange(
            // === GABINETE BASE COCINA (3D) ===
            Regla2D(empresaId, modGabineteBase.Id, "Costados Laterales", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Depth, DivisorSource.ConstantOne, 0, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, 0, 0,
                QuantityMode.Fixed, 2, null, 1),
            Regla2D(empresaId, modGabineteBase.Id, "Piso / Base Interior", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, 0, -2,
                DimensionAxis.Depth, DivisorSource.ConstantOne, 0, 0,
                QuantityMode.Fixed, 1, null, 2),
            Regla2D(empresaId, modGabineteBase.Id, "Amarres Superiores (4\")", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, 0, -2,
                DimensionAxis.None, DivisorSource.ConstantOne, 64, 0,
                QuantityMode.Fixed, 2, null, 3),
            Regla2D(empresaId, modGabineteBase.Id, "Tramos / Repisas Interiores", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, -2, -2,
                DimensionAxis.Depth, DivisorSource.ConstantOne, -16, 0,
                QuantityMode.PerShelf, 1, condConRepisas, 4),
            Regla2D(empresaId, modGabineteBase.Id, "Puertas Frontales", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.DoorCount, -2, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -4, 0,
                QuantityMode.PerDoor, 1, condPuertasSinGaveta, 5),
            Regla2D(empresaId, modGabineteBase.Id, "Puertas Frontales", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.DoorCount, -2, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -118, 0,
                QuantityMode.PerDoor, 1, condPuertasConGaveta, 5),
            Regla2D(empresaId, modGabineteBase.Id, "Tapacanto de Puertas", tapacantoPvc.Id, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.DoorCount, -2, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -4, 0,
                QuantityMode.PerDoor, 1, condPuertasSinGaveta, 6),
            Regla2D(empresaId, modGabineteBase.Id, "Tapacanto de Puertas", tapacantoPvc.Id, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.DoorCount, -2, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -118, 0,
                QuantityMode.PerDoor, 1, condPuertasConGaveta, 6),
            Regla2D(empresaId, modGabineteBase.Id, "Fondo MDF 1/4\"", fondoMdf14.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, -8, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -8, 0,
                QuantityMode.Fixed, 1, null, 7));

        db.ProductCutRules.AddRange(
            ConstruirReglasGavetas(empresaId, modGabineteBase.Id, melamina34.Id, fondoMdf14.Id, tapacantoPvc.Id, condConGavetas, 8));

        db.ProductCutRules.AddRange(
            // === GABINETE AÉREO / PARED COCINA (3D) ===
            Regla2D(empresaId, modGabineteAereo.Id, "Costados Laterales", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Depth, DivisorSource.ConstantOne, 0, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, 0, 0,
                QuantityMode.Fixed, 2, null, 1),
            Regla2D(empresaId, modGabineteAereo.Id, "Techo y Piso Interior", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, 0, -2,
                DimensionAxis.Depth, DivisorSource.ConstantOne, 0, 0,
                QuantityMode.Fixed, 2, null, 2),
            Regla2D(empresaId, modGabineteAereo.Id, "Tramos / Repisas Interiores", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, -2, -2,
                DimensionAxis.Depth, DivisorSource.ConstantOne, -16, 0,
                QuantityMode.PerShelf, 1, condConRepisas, 3),
            Regla2D(empresaId, modGabineteAereo.Id, "Puertas Frontales", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.DoorCount, -2, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -4, 0,
                QuantityMode.PerDoor, 1, condConPuertas, 4),
            Regla2D(empresaId, modGabineteAereo.Id, "Tapacanto de Puertas", tapacantoPvc.Id, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.DoorCount, -2, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -4, 0,
                QuantityMode.PerDoor, 1, condConPuertas, 5),
            Regla2D(empresaId, modGabineteAereo.Id, "Fondo MDF 1/4\"", fondoMdf14.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, -8, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -8, 0,
                QuantityMode.Fixed, 1, null, 6),

            // === CLOSET MODULAR (3D) ===
            Regla2D(empresaId, modClosetModular.Id, "Costados Laterales", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Depth, DivisorSource.ConstantOne, 0, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, 0, 0,
                QuantityMode.Fixed, 2, null, 1),
            Regla2D(empresaId, modClosetModular.Id, "Techo y Base Interior", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, 0, -2,
                DimensionAxis.Depth, DivisorSource.ConstantOne, 0, 0,
                QuantityMode.Fixed, 2, null, 2),
            Regla2D(empresaId, modClosetModular.Id, "Tramos / Repisas", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, -2, -2,
                DimensionAxis.Depth, DivisorSource.ConstantOne, -16, 0,
                QuantityMode.PerShelf, 1, condConRepisas, 3),
            Regla2D(empresaId, modClosetModular.Id, "Puertas de Closet", melamina34.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.DoorCount, -2, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -4, 0,
                QuantityMode.PerDoor, 1, condConPuertas, 4),
            Regla2D(empresaId, modClosetModular.Id, "Tapacanto Puertas Closet", tapacantoPvc.Id, MeasureMode.Perimeter1D,
                DimensionAxis.Width, DivisorSource.DoorCount, -2, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -4, 0,
                QuantityMode.PerDoor, 1, condConPuertas, 5),
            Regla1D(empresaId, modClosetModular.Id, "Tubo Colgador", tuboColgador.Id, DimensionAxis.Width, DivisorSource.ConstantOne, -2, -2, QuantityMode.Fixed, 1, null, 6),
            Regla2D(empresaId, modClosetModular.Id, "Fondo MDF 1/4\"", fondoMdf14.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, -8, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -8, 0,
                QuantityMode.Fixed, 1, null, 7));

        db.ProductCutRules.AddRange(
            ConstruirReglasGavetas(empresaId, modClosetModular.Id, melamina34.Id, fondoMdf14.Id, tapacantoPvc.Id, condConGavetas, 8));

        db.ProductCutRules.AddRange(
            // === CRISTAL FIJO CON CANALETA U ===
            Regla1D(empresaId, modCristalFijo.Id, "Canaleta U Horizontal (Sup/Inf)", aluCanalU.Id, DimensionAxis.Width, DivisorSource.ConstantOne, 0, 0, QuantityMode.Fixed, 2, null, 1),
            Regla1D(empresaId, modCristalFijo.Id, "Canaleta U Vertical (Laterales)", aluCanalU.Id, DimensionAxis.Height, DivisorSource.ConstantOne, -16, 0, QuantityMode.Fixed, 2, null, 2),
            Regla2D(empresaId, modCristalFijo.Id, "Cristal Fijo 1/4\"", cristal14.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, -6, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, -6, 0,
                QuantityMode.Fixed, 1, null, 3),

            // === CRISTAL / ESPEJO CORTE NETO ===
            Regla2D(empresaId, modCristalNeto.Id, "Cristal / Espejo (Corte Exacto)", cristal14.Id, MeasureMode.Rect2D,
                DimensionAxis.Width, DivisorSource.ConstantOne, 0, 0,
                DimensionAxis.Height, DivisorSource.ConstantOne, 0, 0,
                QuantityMode.Fixed, 1, null, 1));

        // --- 5. REGLAS DE HERRAJES, TORNILLERÍA Y CONSUMIBLES ---
        db.ProductHardwareRules.AddRange(
            // === Ventana P-65 ===
            ReglaHerraje(empresaId, modVentanaP65.Id, ruedaVentana.Id, HardwareCalculationBasis.PerLeaf, 2m, null, 1),
            ReglaHerraje(empresaId, modVentanaP65.Id, guiaVentanaTrad.Id, HardwareCalculationBasis.PerLeaf, 2m, null, 2),
            ReglaHerraje(empresaId, modVentanaP65.Id, cerraduraVentana.Id, HardwareCalculationBasis.PerUnit, 2m, condHasta3Hojas, 3),
            ReglaHerraje(empresaId, modVentanaP65.Id, cerraduraVentana.Id, HardwareCalculationBasis.PerUnit, 4m, condDesde4Hojas, 4),
            ReglaHerraje(empresaId, modVentanaP65.Id, escuadraAlu.Id, HardwareCalculationBasis.PerUnit, 4m, null, 5),
            ReglaHerraje(empresaId, modVentanaP65.Id, tornilloEnsAlu.Id, HardwareCalculationBasis.PerUnit, 8m, null, 6),
            ReglaHerraje(empresaId, modVentanaP65.Id, tornilloEnsAlu.Id, HardwareCalculationBasis.PerLeaf, 4m, null, 7),
            ReglaHerraje(empresaId, modVentanaP65.Id, tornilloInstTarugo.Id, HardwareCalculationBasis.PerUnit, 6m, null, 8),
            ReglaHerraje(empresaId, modVentanaP65.Id, remachePop.Id, HardwareCalculationBasis.PerUnit, 4m, null, 9),
            ReglaHerraje(empresaId, modVentanaP65.Id, siliconSellador.Id, HardwareCalculationBasis.PerimeterFeet, 0.05m, null, 10),

            // === Ventana P-92 ===
            ReglaHerraje(empresaId, modVentanaP92.Id, ruedaVentana.Id, HardwareCalculationBasis.PerLeaf, 2m, null, 1),
            ReglaHerraje(empresaId, modVentanaP92.Id, guiaVentanaTrad.Id, HardwareCalculationBasis.PerLeaf, 2m, null, 2),
            ReglaHerraje(empresaId, modVentanaP92.Id, cerraduraVentana.Id, HardwareCalculationBasis.PerUnit, 2m, condHasta3Hojas, 3),
            ReglaHerraje(empresaId, modVentanaP92.Id, cerraduraVentana.Id, HardwareCalculationBasis.PerUnit, 4m, condDesde4Hojas, 4),
            ReglaHerraje(empresaId, modVentanaP92.Id, escuadraAlu.Id, HardwareCalculationBasis.PerUnit, 4m, null, 5),
            ReglaHerraje(empresaId, modVentanaP92.Id, tornilloEnsAlu.Id, HardwareCalculationBasis.PerUnit, 8m, null, 6),
            ReglaHerraje(empresaId, modVentanaP92.Id, tornilloEnsAlu.Id, HardwareCalculationBasis.PerLeaf, 4m, null, 7),
            ReglaHerraje(empresaId, modVentanaP92.Id, tornilloInstTarugo.Id, HardwareCalculationBasis.PerUnit, 6m, null, 8),
            ReglaHerraje(empresaId, modVentanaP92.Id, remachePop.Id, HardwareCalculationBasis.PerUnit, 4m, null, 9),
            ReglaHerraje(empresaId, modVentanaP92.Id, siliconSellador.Id, HardwareCalculationBasis.PerimeterFeet, 0.05m, null, 10),

            // === Ventana Corrediza Tradicional ===
            ReglaHerraje(empresaId, modVentanaTrad.Id, ruedaVentana.Id, HardwareCalculationBasis.PerLeaf, 2m, null, 1),
            ReglaHerraje(empresaId, modVentanaTrad.Id, guiaVentanaTrad.Id, HardwareCalculationBasis.PerLeaf, 2m, null, 2),
            ReglaHerraje(empresaId, modVentanaTrad.Id, cerraduraVentana.Id, HardwareCalculationBasis.PerUnit, 2m, condHasta3Hojas, 3),
            ReglaHerraje(empresaId, modVentanaTrad.Id, cerraduraVentana.Id, HardwareCalculationBasis.PerUnit, 4m, condDesde4Hojas, 4),
            ReglaHerraje(empresaId, modVentanaTrad.Id, tornilloEnsAlu.Id, HardwareCalculationBasis.PerUnit, 8m, null, 5),
            ReglaHerraje(empresaId, modVentanaTrad.Id, tornilloEnsAlu.Id, HardwareCalculationBasis.PerLeaf, 4m, null, 6),
            ReglaHerraje(empresaId, modVentanaTrad.Id, tornilloInstTarugo.Id, HardwareCalculationBasis.PerUnit, 6m, null, 7),
            ReglaHerraje(empresaId, modVentanaTrad.Id, remachePop.Id, HardwareCalculationBasis.PerUnit, 4m, null, 8),
            ReglaHerraje(empresaId, modVentanaTrad.Id, siliconSellador.Id, HardwareCalculationBasis.PerimeterFeet, 0.05m, null, 9),

            // === Puerta Comercial ===
            ReglaHerraje(empresaId, modPuertaCom.Id, pivotePuerta.Id, HardwareCalculationBasis.PerLeaf, 1m, null, 1),
            ReglaHerraje(empresaId, modPuertaCom.Id, cerraduraPuerta.Id, HardwareCalculationBasis.PerUnit, 1m, null, 2),
            ReglaHerraje(empresaId, modPuertaCom.Id, escuadraAlu.Id, HardwareCalculationBasis.PerLeaf, 4m, null, 3),
            ReglaHerraje(empresaId, modPuertaCom.Id, tornilloEnsAlu.Id, HardwareCalculationBasis.PerUnit, 12m, null, 4),
            ReglaHerraje(empresaId, modPuertaCom.Id, tornilloEnsAlu.Id, HardwareCalculationBasis.PerLeaf, 8m, null, 5),
            ReglaHerraje(empresaId, modPuertaCom.Id, tornilloInstTarugo.Id, HardwareCalculationBasis.PerUnit, 8m, null, 6),
            ReglaHerraje(empresaId, modPuertaCom.Id, remachePop.Id, HardwareCalculationBasis.PerUnit, 6m, null, 7),
            ReglaHerraje(empresaId, modPuertaCom.Id, siliconSellador.Id, HardwareCalculationBasis.PerimeterFeet, 0.06m, null, 8),

            // === Puerta Residencial ===
            ReglaHerraje(empresaId, modPuertaRes.Id, pivotePuerta.Id, HardwareCalculationBasis.PerLeaf, 1m, null, 1),
            ReglaHerraje(empresaId, modPuertaRes.Id, cerraduraPuerta.Id, HardwareCalculationBasis.PerUnit, 1m, null, 2),
            ReglaHerraje(empresaId, modPuertaRes.Id, escuadraAlu.Id, HardwareCalculationBasis.PerLeaf, 4m, null, 3),
            ReglaHerraje(empresaId, modPuertaRes.Id, tornilloEnsAlu.Id, HardwareCalculationBasis.PerUnit, 12m, null, 4),
            ReglaHerraje(empresaId, modPuertaRes.Id, tornilloEnsAlu.Id, HardwareCalculationBasis.PerLeaf, 8m, null, 5),
            ReglaHerraje(empresaId, modPuertaRes.Id, tornilloInstTarugo.Id, HardwareCalculationBasis.PerUnit, 8m, null, 6),
            ReglaHerraje(empresaId, modPuertaRes.Id, remachePop.Id, HardwareCalculationBasis.PerUnit, 6m, null, 7),
            ReglaHerraje(empresaId, modPuertaRes.Id, siliconSellador.Id, HardwareCalculationBasis.PerimeterFeet, 0.06m, null, 8),

            // === Puerta Corrediza Comercial ===
            ReglaHerraje(empresaId, modPuertaCorr.Id, ruedaPuerta.Id, HardwareCalculationBasis.PerLeaf, 2m, null, 1),
            ReglaHerraje(empresaId, modPuertaCorr.Id, cerraduraPuerta.Id, HardwareCalculationBasis.PerUnit, 1m, null, 2),
            ReglaHerraje(empresaId, modPuertaCorr.Id, escuadraAlu.Id, HardwareCalculationBasis.PerUnit, 4m, null, 3),
            ReglaHerraje(empresaId, modPuertaCorr.Id, tornilloEnsAlu.Id, HardwareCalculationBasis.PerUnit, 12m, null, 4),
            ReglaHerraje(empresaId, modPuertaCorr.Id, tornilloEnsAlu.Id, HardwareCalculationBasis.PerLeaf, 8m, null, 5),
            ReglaHerraje(empresaId, modPuertaCorr.Id, tornilloInstTarugo.Id, HardwareCalculationBasis.PerUnit, 8m, null, 6),
            ReglaHerraje(empresaId, modPuertaCorr.Id, remachePop.Id, HardwareCalculationBasis.PerUnit, 6m, null, 7),
            ReglaHerraje(empresaId, modPuertaCorr.Id, siliconSellador.Id, HardwareCalculationBasis.PerimeterFeet, 0.06m, null, 8),

            // === Gabinete Base Cocina ===
            ReglaHerraje(empresaId, modGabineteBase.Id, bisagraCazoleta.Id, HardwareCalculationBasis.PerDoor, 2m, condConPuertas, 1),
            ReglaHerraje(empresaId, modGabineteBase.Id, correderaPar.Id, HardwareCalculationBasis.PerDrawer, 1m, condConGavetas, 2),
            ReglaHerraje(empresaId, modGabineteBase.Id, tirador.Id, HardwareCalculationBasis.PerDoor, 1m, condConPuertas, 3),
            ReglaHerraje(empresaId, modGabineteBase.Id, tirador.Id, HardwareCalculationBasis.PerDrawer, 1m, condConGavetas, 4),
            ReglaHerraje(empresaId, modGabineteBase.Id, tornilloEnsMel.Id, HardwareCalculationBasis.PerUnit, 16m, null, 5),
            ReglaHerraje(empresaId, modGabineteBase.Id, tornilloEnsMel.Id, HardwareCalculationBasis.PerDrawer, 8m, condConGavetas, 6),
            ReglaHerraje(empresaId, modGabineteBase.Id, tornilloBisagra.Id, HardwareCalculationBasis.PerDoor, 8m, condConPuertas, 7),
            ReglaHerraje(empresaId, modGabineteBase.Id, tornilloBisagra.Id, HardwareCalculationBasis.PerDrawer, 8m, condConGavetas, 8),
            ReglaHerraje(empresaId, modGabineteBase.Id, tornilloInstTarugo.Id, HardwareCalculationBasis.PerUnit, 4m, null, 9),
            ReglaHerraje(empresaId, modGabineteBase.Id, tapatornilloPvc.Id, HardwareCalculationBasis.PerUnit, 12m, null, 10),
            ReglaHerraje(empresaId, modGabineteBase.Id, topeGoma.Id, HardwareCalculationBasis.PerDoor, 2m, condConPuertas, 11),
            ReglaHerraje(empresaId, modGabineteBase.Id, topeGoma.Id, HardwareCalculationBasis.PerDrawer, 2m, condConGavetas, 12),
            ReglaHerraje(empresaId, modGabineteBase.Id, siliconSellador.Id, HardwareCalculationBasis.PerimeterFeet, 0.03m, null, 13),

            // === Gabinete Aéreo / Pared Cocina ===
            ReglaHerraje(empresaId, modGabineteAereo.Id, bisagraCazoleta.Id, HardwareCalculationBasis.PerDoor, 2m, condConPuertas, 1),
            ReglaHerraje(empresaId, modGabineteAereo.Id, tirador.Id, HardwareCalculationBasis.PerDoor, 1m, condConPuertas, 2),
            ReglaHerraje(empresaId, modGabineteAereo.Id, tornilloEnsMel.Id, HardwareCalculationBasis.PerUnit, 18m, null, 3),
            ReglaHerraje(empresaId, modGabineteAereo.Id, tornilloBisagra.Id, HardwareCalculationBasis.PerDoor, 8m, condConPuertas, 4),
            ReglaHerraje(empresaId, modGabineteAereo.Id, tornilloInstTarugo.Id, HardwareCalculationBasis.PerUnit, 6m, null, 5),
            ReglaHerraje(empresaId, modGabineteAereo.Id, tapatornilloPvc.Id, HardwareCalculationBasis.PerUnit, 16m, null, 6),
            ReglaHerraje(empresaId, modGabineteAereo.Id, topeGoma.Id, HardwareCalculationBasis.PerDoor, 2m, condConPuertas, 7),

            // === Closet Modular ===
            ReglaHerraje(empresaId, modClosetModular.Id, bisagraCazoleta.Id, HardwareCalculationBasis.PerDoor, 3m, condConPuertas, 1),
            ReglaHerraje(empresaId, modClosetModular.Id, correderaPar.Id, HardwareCalculationBasis.PerDrawer, 1m, condConGavetas, 2),
            ReglaHerraje(empresaId, modClosetModular.Id, tirador.Id, HardwareCalculationBasis.PerDoor, 1m, condConPuertas, 3),
            ReglaHerraje(empresaId, modClosetModular.Id, tirador.Id, HardwareCalculationBasis.PerDrawer, 1m, condConGavetas, 4),
            ReglaHerraje(empresaId, modClosetModular.Id, soporteTubo.Id, HardwareCalculationBasis.PerUnit, 2m, null, 5),
            ReglaHerraje(empresaId, modClosetModular.Id, tornilloEnsMel.Id, HardwareCalculationBasis.PerUnit, 20m, null, 6),
            ReglaHerraje(empresaId, modClosetModular.Id, tornilloEnsMel.Id, HardwareCalculationBasis.PerDrawer, 8m, condConGavetas, 7),
            ReglaHerraje(empresaId, modClosetModular.Id, tornilloBisagra.Id, HardwareCalculationBasis.PerDoor, 12m, condConPuertas, 8),
            ReglaHerraje(empresaId, modClosetModular.Id, tornilloBisagra.Id, HardwareCalculationBasis.PerDrawer, 8m, condConGavetas, 9),
            ReglaHerraje(empresaId, modClosetModular.Id, tornilloInstTarugo.Id, HardwareCalculationBasis.PerUnit, 6m, null, 10),
            ReglaHerraje(empresaId, modClosetModular.Id, tapatornilloPvc.Id, HardwareCalculationBasis.PerUnit, 16m, null, 11),
            ReglaHerraje(empresaId, modClosetModular.Id, topeGoma.Id, HardwareCalculationBasis.PerDoor, 2m, condConPuertas, 12),
            ReglaHerraje(empresaId, modClosetModular.Id, topeGoma.Id, HardwareCalculationBasis.PerDrawer, 2m, condConGavetas, 13),

            // === Cristal Fijo con Canaleta U ===
            ReglaHerraje(empresaId, modCristalFijo.Id, siliconSellador.Id, HardwareCalculationBasis.PerimeterFeet, 0.06m, null, 1),
            ReglaHerraje(empresaId, modCristalFijo.Id, tornilloInstTarugo.Id, HardwareCalculationBasis.PerUnit, 6m, null, 2)
        );
        SembrarPersianasInicial(db, empresaId, cristal14, gomaCristal, remachePop, tornilloInstTarugo, siliconSellador);

        await db.SaveChangesAsync();
    }

    private static async Task CalibrarCatalogoExistenteAsync(AppDbContext db, Guid empresaId)
    {
        var huboCambios = false;

        var materiales = (await db.MaterialCatalog
            .Where(m => m.EmpresaId == empresaId)
            .ToListAsync())
            .GroupBy(m => m.Code, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var modelos = (await db.ProductModels
            .Where(m => m.EmpresaId == empresaId)
            .ToListAsync())
            .GroupBy(m => m.Code, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var condRielNormal = CondJson(new RuleCondition(IsLowTrack: false));
        var condRielBajo = CondJson(new RuleCondition(IsLowTrack: true));
        var condHasta3Hojas = CondJson(new RuleCondition(MaxLeafCount: 3));
        var condDesde4Hojas = CondJson(new RuleCondition(MinLeafCount: 4));
        var condPuertasSinGaveta = CondJson(new RuleCondition(MinDoorCount: 1, MaxDrawerCount: 0));
        var condPuertasConGaveta = CondJson(new RuleCondition(MinDoorCount: 1, MinDrawerCount: 1));
        var condConGavetas = CondJson(new RuleCondition(MinDrawerCount: 1));

        materiales.TryGetValue("GOMA-CRI", out var mGoma);
        materiales.TryGetValue("FELPA-ALU", out var mFelpa);
        materiales.TryGetValue("HER-GUIA-TRAD", out var mGuia);
        materiales.TryGetValue("HER-CERR-V", out var mCerrV);

        // 1. Calibrar VENT-TRAD
        if (modelos.TryGetValue("VENT-TRAD", out var modTrad)
            && materiales.TryGetValue("ALU-TRAD-MARCO", out var mTradMarco)
            && materiales.TryGetValue("ALU-TRAD-RIEL", out var mTradRiel)
            && materiales.TryGetValue("ALU-P65-RIELB", out var mRielBajo)
            && materiales.TryGetValue("ALU-TRAD-HOJA", out var mTradHoja)
            && materiales.TryGetValue("CRI-14", out var mCristal)
            && mGoma is not null && mFelpa is not null)
        {
            var reglasTrad = await db.ProductCutRules
                .Where(r => r.EmpresaId == empresaId && r.ProductModelId == modTrad.Id)
                .ToListAsync();

            if (reglasTrad.Any(r => r.PartName == "Horizontales de Hoja Tradicional")
                || !reglasTrad.Any(r => r.PartName == "Goma / Vinil Cristal")
                || !reglasTrad.Any(r => r.PartName == "Cabezal Hoja (Central)"))
            {
                foreach (var r in reglasTrad) r.Eliminado = true;
                db.ProductCutRules.AddRange(ConstruirReglasVentanaTradicional(
                    empresaId, modTrad.Id, mTradMarco.Id, mTradRiel.Id, mRielBajo.Id, mTradHoja.Id,
                    mCristal.Id, mGoma.Id, mFelpa.Id, condRielNormal, condRielBajo));

                var herrajesTrad = await db.ProductHardwareRules
                    .Where(h => h.EmpresaId == empresaId && h.ProductModelId == modTrad.Id)
                    .ToListAsync();

                foreach (var h in herrajesTrad.Where(h => h.MaterialId == mGoma.Id || h.MaterialId == mFelpa.Id))
                    h.Eliminado = true;

                if (mCerrV is not null)
                {
                    var cerrVieja = herrajesTrad.FirstOrDefault(h => h.MaterialId == mCerrV.Id && h.Factor == 1m && string.IsNullOrEmpty(h.ConditionJson));
                    if (cerrVieja is not null)
                    {
                        cerrVieja.Eliminado = true;
                        db.ProductHardwareRules.AddRange(
                            ReglaHerraje(empresaId, modTrad.Id, mCerrV.Id, HardwareCalculationBasis.PerUnit, 2m, condHasta3Hojas, 3),
                            ReglaHerraje(empresaId, modTrad.Id, mCerrV.Id, HardwareCalculationBasis.PerUnit, 4m, condDesde4Hojas, 4));
                    }
                }

                huboCambios = true;
            }
        }

        // 2. Calibrar VENT-P65
        if (modelos.TryGetValue("VENT-P65", out var modP65)
            && materiales.TryGetValue("ALU-P65-MARCO", out var mP65Marco)
            && materiales.TryGetValue("ALU-P65-RIELB", out var mP65RielB)
            && materiales.TryGetValue("ALU-P65-HOJA", out var mP65Hoja)
            && materiales.TryGetValue("CRI-14", out var mCriP65)
            && mGoma is not null && mFelpa is not null)
        {
            var reglasP65 = await db.ProductCutRules
                .Where(r => r.EmpresaId == empresaId && r.ProductModelId == modP65.Id)
                .ToListAsync();

            if (reglasP65.Any(r => r.PartName == "Horizontales de Hoja")
                || reglasP65.Any(r => r.PartName == "Lateral Marco" && r.Dim1OffsetSixteenths == -8)
                || !reglasP65.Any(r => r.PartName == "Goma / Vinil Cristal"))
            {
                foreach (var r in reglasP65) r.Eliminado = true;
                db.ProductCutRules.AddRange(ConstruirReglasVentanaP65(
                    empresaId, modP65.Id, mP65Marco.Id, mP65RielB.Id, mP65Hoja.Id,
                    mCriP65.Id, mGoma.Id, mFelpa.Id, condRielNormal, condRielBajo));

                var herrajesP65 = await db.ProductHardwareRules
                    .Where(h => h.EmpresaId == empresaId && h.ProductModelId == modP65.Id)
                    .ToListAsync();

                foreach (var h in herrajesP65.Where(h => h.MaterialId == mGoma.Id || h.MaterialId == mFelpa.Id))
                    h.Eliminado = true;

                if (mGuia is not null && !herrajesP65.Any(h => h.MaterialId == mGuia.Id))
                    db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modP65.Id, mGuia.Id, HardwareCalculationBasis.PerLeaf, 2m, null, 2));

                if (mCerrV is not null)
                {
                    var cerrVieja = herrajesP65.FirstOrDefault(h => h.MaterialId == mCerrV.Id && h.Factor == 1m && string.IsNullOrEmpty(h.ConditionJson));
                    if (cerrVieja is not null)
                    {
                        cerrVieja.Eliminado = true;
                        db.ProductHardwareRules.AddRange(
                            ReglaHerraje(empresaId, modP65.Id, mCerrV.Id, HardwareCalculationBasis.PerUnit, 2m, condHasta3Hojas, 3),
                            ReglaHerraje(empresaId, modP65.Id, mCerrV.Id, HardwareCalculationBasis.PerUnit, 4m, condDesde4Hojas, 4));
                    }
                }

                huboCambios = true;
            }
        }

        // 3. Calibrar PTA-CORR
        if (modelos.TryGetValue("PTA-CORR", out var modPta)
            && materiales.TryGetValue("ALU-PTA-MARCO", out var mPtaMarco)
            && materiales.TryGetValue("ALU-P65-RIELB", out var mPtaRielB)
            && materiales.TryGetValue("ALU-PTA-HOJA", out var mPtaHoja)
            && materiales.TryGetValue("CRI-14", out var mCriPta)
            && mGoma is not null && mFelpa is not null)
        {
            var reglasPta = await db.ProductCutRules
                .Where(r => r.EmpresaId == empresaId && r.ProductModelId == modPta.Id)
                .ToListAsync();

            if (reglasPta.Any(r => r.PartName == "Horizontales Hoja Puerta")
                || !reglasPta.Any(r => r.PartName == "Goma / Vinil Cristal"))
            {
                foreach (var r in reglasPta) r.Eliminado = true;
                db.ProductCutRules.AddRange(ConstruirReglasPuertaCorrediza(
                    empresaId, modPta.Id, mPtaMarco.Id, mPtaRielB.Id, mPtaHoja.Id,
                    mCriPta.Id, mGoma.Id, mFelpa.Id, condRielNormal, condRielBajo));

                var herrajesPta = await db.ProductHardwareRules
                    .Where(h => h.EmpresaId == empresaId && h.ProductModelId == modPta.Id)
                    .ToListAsync();

                foreach (var h in herrajesPta.Where(h => h.MaterialId == mGoma.Id || h.MaterialId == mFelpa.Id))
                    h.Eliminado = true;

                huboCambios = true;
            }
        }

        // 4. Muebles 3D: gavetas, tapacanto y holgura de repisas
        if (materiales.TryGetValue("MEL-34", out var mMel) && materiales.TryGetValue("MDF-14", out var mMdf))
        {
            materiales.TryGetValue("TAPA-PVC", out var mTapa);

            foreach (var codeMob in new[] { "GAB-BASE", "GAB-AEREO", "CLOSET-MOD" })
            {
                if (!modelos.TryGetValue(codeMob, out var modMob)) continue;

                var reglasMob = await db.ProductCutRules
                    .Where(r => r.EmpresaId == empresaId && r.ProductModelId == modMob.Id)
                    .ToListAsync();

                var repisa = reglasMob.FirstOrDefault(r =>
                    r.PartName.Contains("Repisas", StringComparison.OrdinalIgnoreCase) && r.Dim1OffsetSixteenths == 0);
                if (repisa is not null)
                {
                    repisa.Dim1OffsetSixteenths = -2;
                    huboCambios = true;
                }

                if (codeMob == "GAB-BASE")
                {
                    var puertaVieja = reglasMob.FirstOrDefault(r =>
                        r.PartName == "Puertas Frontales"
                        && r.Dim2OffsetSixteenths == -4
                        && (string.IsNullOrEmpty(r.ConditionJson) || !r.ConditionJson.Contains("MaxDrawerCount")));

                    if (puertaVieja is not null)
                    {
                        puertaVieja.ConditionJson = condPuertasSinGaveta;
                        db.ProductCutRules.Add(Regla2D(empresaId, modMob.Id, "Puertas Frontales", mMel.Id, MeasureMode.Rect2D,
                            DimensionAxis.Width, DivisorSource.DoorCount, -2, 0,
                            DimensionAxis.Height, DivisorSource.ConstantOne, -118, 0,
                            QuantityMode.PerDoor, 1, condPuertasConGaveta, puertaVieja.SortOrder));
                        huboCambios = true;
                    }

                    var tapaVieja = reglasMob.FirstOrDefault(r =>
                        r.PartName == "Tapacanto de Puertas"
                        && r.Dim2OffsetSixteenths == -4
                        && (string.IsNullOrEmpty(r.ConditionJson) || !r.ConditionJson.Contains("MaxDrawerCount")));

                    if (tapaVieja is not null && mTapa is not null)
                    {
                        tapaVieja.ConditionJson = condPuertasSinGaveta;
                        db.ProductCutRules.Add(Regla2D(empresaId, modMob.Id, "Tapacanto de Puertas", mTapa.Id, MeasureMode.Perimeter1D,
                            DimensionAxis.Width, DivisorSource.DoorCount, -2, 0,
                            DimensionAxis.Height, DivisorSource.ConstantOne, -118, 0,
                            QuantityMode.PerDoor, 1, condPuertasConGaveta, tapaVieja.SortOrder));
                        huboCambios = true;
                    }
                }

                if (codeMob is "GAB-BASE" or "CLOSET-MOD" && mTapa is not null)
                {
                    if (!reglasMob.Any(r => r.PartName == "Laterales de Gaveta"))
                    {
                        db.ProductCutRules.AddRange(ConstruirReglasGavetas(
                            empresaId, modMob.Id, mMel.Id, mMdf.Id, mTapa.Id, condConGavetas, reglasMob.Count + 1));
                        huboCambios = true;
                    }
                    else if (!reglasMob.Any(r => r.PartName == "Tapacanto de Gavetas"))
                    {
                        db.ProductCutRules.Add(Regla2D(empresaId, modMob.Id, "Tapacanto de Gavetas", mTapa.Id, MeasureMode.Perimeter1D,
                            DimensionAxis.Width, DivisorSource.ConstantOne, -2, 0,
                            DimensionAxis.None, DivisorSource.ConstantOne, 112, 0,
                            QuantityMode.PerDrawer, 1, condConGavetas, reglasMob.Count + 1));
                        huboCambios = true;
                    }
                }
            }
        }

        // 5. Categoría Cristales y Espejos
        var existeGlass = await db.ProductCategories
            .IgnoreQueryFilters()
            .AnyAsync(c => c.EmpresaId == empresaId && c.Code == "GLASS");

        if (!existeGlass && materiales.TryGetValue("CRI-14", out var mCriGlass))
        {
            if (!materiales.TryGetValue("ALU-CANAL-U", out var mCanalU))
            {
                mCanalU = NuevoMaterial(empresaId, "ALU-CANAL-U", "Canaleta U Aluminio 3/4\" para Cristal (21')", MaterialType.Linear1D, 252m, null, null, 680m, 8m, "Blanco,Bronce,Negro,Natural");
                db.MaterialCatalog.Add(mCanalU);
            }

            var catCristales = new ProductCategory
            {
                EmpresaId = empresaId,
                Code = "GLASS",
                Name = "Cristales y Espejos",
                DefaultUnit = "in",
                SortOrder = 5
            };
            db.ProductCategories.Add(catCristales);

            var modFijo = new ProductModel
            {
                EmpresaId = empresaId,
                CategoryId = catCristales.Id,
                Code = "CRI-FIJO",
                Name = "Cristal Fijo con Canaleta U",
                DefaultBoardThicknessSixteenths = 0,
                DefaultLaborMode = LaborMode.Percent,
                DefaultLaborValue = 25m,
                DefaultMarginPercent = 30m,
                SortOrder = 1
            };

            var modNeto = new ProductModel
            {
                EmpresaId = empresaId,
                CategoryId = catCristales.Id,
                Code = "CRI-NETO",
                Name = "Cristal / Espejo Corte Neto",
                DefaultBoardThicknessSixteenths = 0,
                DefaultLaborMode = LaborMode.Percent,
                DefaultLaborValue = 20m,
                DefaultMarginPercent = 30m,
                SortOrder = 2
            };

            db.ProductModels.AddRange(modFijo, modNeto);

            db.ProductCutRules.AddRange(
                Regla1D(empresaId, modFijo.Id, "Canaleta U Horizontal (Sup/Inf)", mCanalU.Id, DimensionAxis.Width, DivisorSource.ConstantOne, 0, 0, QuantityMode.Fixed, 2, null, 1),
                Regla1D(empresaId, modFijo.Id, "Canaleta U Vertical (Laterales)", mCanalU.Id, DimensionAxis.Height, DivisorSource.ConstantOne, -16, 0, QuantityMode.Fixed, 2, null, 2),
                Regla2D(empresaId, modFijo.Id, "Cristal Fijo 1/4\"", mCriGlass.Id, MeasureMode.Rect2D,
                    DimensionAxis.Width, DivisorSource.ConstantOne, -6, 0,
                    DimensionAxis.Height, DivisorSource.ConstantOne, -6, 0,
                    QuantityMode.Fixed, 1, null, 3),
                Regla2D(empresaId, modNeto.Id, "Cristal / Espejo (Corte Exacto)", mCriGlass.Id, MeasureMode.Rect2D,
                    DimensionAxis.Width, DivisorSource.ConstantOne, 0, 0,
                    DimensionAxis.Height, DivisorSource.ConstantOne, 0, 0,
                    QuantityMode.Fixed, 1, null, 1));

            if (materiales.TryGetValue("CONS-SILICON", out var mSil))
                db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modFijo.Id, mSil.Id, HardwareCalculationBasis.PerimeterFeet, 0.06m, null, 1));
            if (materiales.TryGetValue("TOR-INST-TAR", out var mTor))
                db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modFijo.Id, mTor.Id, HardwareCalculationBasis.PerUnit, 6m, null, 2));

            huboCambios = true;
        }

        // 6. Ventana Corrediza P-92 (CORMEDP92)
        if (!modelos.ContainsKey("VENT-P92")
            && materiales.TryGetValue("CRI-14", out var mCriP92)
            && mGoma is not null && mFelpa is not null)
        {
            var catVentana = await db.ProductCategories
                .FirstOrDefaultAsync(c => c.EmpresaId == empresaId && c.Code == "WINDOW");

            if (catVentana is not null)
            {
                if (!materiales.TryGetValue("ALU-P92-MARCO", out var mP92Marco))
                {
                    mP92Marco = NuevoMaterial(empresaId, "ALU-P92-MARCO", "Aluminio P-92 Marco / Cabezal (21')", MaterialType.Linear1D, 252m, null, null, 2450m, 10m, "Blanco,Bronce,Negro,Natural");
                    db.MaterialCatalog.Add(mP92Marco);
                }

                if (!materiales.TryGetValue("ALU-P92-RIELB", out var mP92RielB))
                {
                    mP92RielB = NuevoMaterial(empresaId, "ALU-P92-RIELB", "Aluminio P-92 Riel Bajo (21')", MaterialType.Linear1D, 252m, null, null, 2650m, 10m, "Blanco,Bronce,Negro,Natural");
                    db.MaterialCatalog.Add(mP92RielB);
                }

                if (!materiales.TryGetValue("ALU-P92-HOJA", out var mP92Hoja))
                {
                    mP92Hoja = NuevoMaterial(empresaId, "ALU-P92-HOJA", "Aluminio P-92 Hoja / Llavín (21')", MaterialType.Linear1D, 252m, null, null, 2250m, 10m, "Blanco,Bronce,Negro,Natural");
                    db.MaterialCatalog.Add(mP92Hoja);
                }

                var modP92 = new ProductModel
                {
                    EmpresaId = empresaId,
                    CategoryId = catVentana.Id,
                    Code = "VENT-P92",
                    Name = "Ventana Corrediza P-92",
                    DefaultBoardThicknessSixteenths = 0,
                    DefaultLaborMode = LaborMode.Percent,
                    DefaultLaborValue = 25m,
                    DefaultMarginPercent = 30m,
                    SortOrder = 2
                };
                db.ProductModels.Add(modP92);

                db.ProductCutRules.AddRange(ConstruirReglasVentanaP92(
                    empresaId, modP92.Id, mP92Marco.Id, mP92RielB.Id, mP92Hoja.Id,
                    mCriP92.Id, mGoma.Id, mFelpa.Id, condRielNormal, condRielBajo));

                if (materiales.TryGetValue("HER-RUEDA-V", out var mRuedaV))
                    db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modP92.Id, mRuedaV.Id, HardwareCalculationBasis.PerLeaf, 2m, null, 1));
                if (mGuia is not null)
                    db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modP92.Id, mGuia.Id, HardwareCalculationBasis.PerLeaf, 2m, null, 2));
                if (mCerrV is not null)
                {
                    db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modP92.Id, mCerrV.Id, HardwareCalculationBasis.PerUnit, 2m, condHasta3Hojas, 3));
                    db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modP92.Id, mCerrV.Id, HardwareCalculationBasis.PerUnit, 4m, condDesde4Hojas, 4));
                }
                if (materiales.TryGetValue("CONS-ESCUADRA", out var mEsc))
                    db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modP92.Id, mEsc.Id, HardwareCalculationBasis.PerUnit, 4m, null, 5));
                if (materiales.TryGetValue("TOR-ENS-ALU", out var mTorEns))
                {
                    db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modP92.Id, mTorEns.Id, HardwareCalculationBasis.PerUnit, 8m, null, 6));
                    db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modP92.Id, mTorEns.Id, HardwareCalculationBasis.PerLeaf, 4m, null, 7));
                }
                if (materiales.TryGetValue("TOR-INST-TAR", out var mTorInst))
                    db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modP92.Id, mTorInst.Id, HardwareCalculationBasis.PerUnit, 6m, null, 8));
                if (materiales.TryGetValue("CONS-REMACHE", out var mRem))
                    db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modP92.Id, mRem.Id, HardwareCalculationBasis.PerUnit, 4m, null, 9));
                if (materiales.TryGetValue("CONS-SILICON", out var mSilP92))
                    db.ProductHardwareRules.Add(ReglaHerraje(empresaId, modP92.Id, mSilP92.Id, HardwareCalculationBasis.PerimeterFeet, 0.05m, null, 10));

                huboCambios = true;
            }
        }

        // 7. Puertas Comercial y Residencial (PUECOMRES)
        if ((!modelos.ContainsKey("PTA-COM") || !modelos.ContainsKey("PTA-RES"))
            && materiales.TryGetValue("ALU-PTA-MARCO", out var mDoorMarco)
            && materiales.TryGetValue("ALU-PTA-HOJA", out var mDoorHoja)
            && materiales.TryGetValue("CRI-14", out var mDoorCri)
            && mGoma is not null)
        {
            var catDoor = await db.ProductCategories
                .FirstOrDefaultAsync(c => c.EmpresaId == empresaId && c.Code == "DOOR");

            if (catDoor is not null)
            {
                if (!materiales.TryGetValue("ALU-PTA-TOPE", out var mDoorTope))
                {
                    mDoorTope = NuevoMaterial(empresaId, "ALU-PTA-TOPE", "Aluminio Tope / Junquillo Puerta (21')", MaterialType.Linear1D, 252m, null, null, 980m, 10m, "Blanco,Bronce,Negro,Natural");
                    db.MaterialCatalog.Add(mDoorTope);
                }

                if (!materiales.TryGetValue("ALU-BARRA-ROSC", out var mBarraRosc))
                {
                    mBarraRosc = NuevoMaterial(empresaId, "ALU-BARRA-ROSC", "Barra Roscada Aluminio Puerta (7')", MaterialType.Linear1D, 84m, null, null, 320m, 5m, "Blanco,Bronce,Negro,Natural");
                    db.MaterialCatalog.Add(mBarraRosc);
                }

                if (!materiales.TryGetValue("ALU-BARRA-EMP", out var mBarraEmp))
                {
                    mBarraEmp = NuevoMaterial(empresaId, "ALU-BARRA-EMP", "Barra de Empuje Aluminio Puerta (16')", MaterialType.Linear1D, 192m, null, null, 1850m, 8m, "Blanco,Bronce,Negro,Natural");
                    db.MaterialCatalog.Add(mBarraEmp);
                }

                if (!materiales.TryGetValue("HER-PIV-PTA", out var mPivPta))
                {
                    mPivPta = NuevoMaterial(empresaId, "HER-PIV-PTA", "Pivote / Bisagra Puerta Comercial (Set)", MaterialType.Unit, null, null, null, 850m, 0m, "Blanco,Negro,Plata,Bronce");
                    db.MaterialCatalog.Add(mPivPta);
                }

                if (modelos.TryGetValue("PTA-CORR", out var modCorrExistente))
                    modCorrExistente.SortOrder = 3;

                if (!modelos.ContainsKey("PTA-COM"))
                {
                    var modCom = new ProductModel
                    {
                        EmpresaId = empresaId,
                        CategoryId = catDoor.Id,
                        Code = "PTA-COM",
                        Name = "Puerta Comercial",
                        DefaultBoardThicknessSixteenths = 0,
                        DefaultLaborMode = LaborMode.PerSqFt,
                        DefaultLaborValue = 180m,
                        DefaultMarginPercent = 30m,
                        SortOrder = 1
                    };
                    db.ProductModels.Add(modCom);

                    db.ProductCutRules.AddRange(ConstruirReglasPuertaComercial(
                        empresaId, modCom.Id, mDoorMarco.Id, mDoorHoja.Id, mDoorTope.Id,
                        mBarraRosc.Id, mBarraEmp.Id, mDoorCri.Id, mGoma.Id));

                    AgregarHerrajesPuertaBatiente(db, empresaId, modCom.Id, mPivPta.Id, materiales);
                }

                if (!modelos.ContainsKey("PTA-RES"))
                {
                    var modRes = new ProductModel
                    {
                        EmpresaId = empresaId,
                        CategoryId = catDoor.Id,
                        Code = "PTA-RES",
                        Name = "Puerta Residencial",
                        DefaultBoardThicknessSixteenths = 0,
                        DefaultLaborMode = LaborMode.PerSqFt,
                        DefaultLaborValue = 180m,
                        DefaultMarginPercent = 30m,
                        SortOrder = 2
                    };
                    db.ProductModels.Add(modRes);

                    db.ProductCutRules.AddRange(ConstruirReglasPuertaResidencial(
                        empresaId, modRes.Id, mDoorMarco.Id, mDoorHoja.Id, mDoorTope.Id,
                        mBarraRosc.Id, mBarraEmp.Id, mDoorCri.Id, mGoma.Id));

                    AgregarHerrajesPuertaBatiente(db, empresaId, modRes.Id, mPivPta.Id, materiales);
                }

                huboCambios = true;
            }
        }
        // 8. Persianas Tipo A (PERA) y Doble AA (PERAA)
        if (await CalibrarPersianasExistentesAsync(db, empresaId, materiales, modelos))
            huboCambios = true;

        if (huboCambios)
            await db.SaveChangesAsync();
    }

    private static ProductCutRule[] ConstruirReglasGavetas(
        Guid empresaId, Guid modelId, Guid melaminaId, Guid fondoMdfId, Guid tapacantoId, string condConGavetas, int sortBase) =>
    [
        Regla2D(empresaId, modelId, "Laterales de Gaveta", melaminaId, MeasureMode.Rect2D,
            DimensionAxis.Depth, DivisorSource.ConstantOne, -32, 0,
            DimensionAxis.None, DivisorSource.ConstantOne, 96, 0,
            QuantityMode.PerDrawer, 2, condConGavetas, sortBase),
        Regla2D(empresaId, modelId, "Frente/Trasera Caja Gaveta", melaminaId, MeasureMode.Rect2D,
            DimensionAxis.Width, DivisorSource.ConstantOne, -16, -4,
            DimensionAxis.None, DivisorSource.ConstantOne, 96, 0,
            QuantityMode.PerDrawer, 2, condConGavetas, sortBase + 1),
        Regla2D(empresaId, modelId, "Fondo de Gaveta MDF 1/4\"", fondoMdfId, MeasureMode.Rect2D,
            DimensionAxis.Width, DivisorSource.ConstantOne, -16, -2,
            DimensionAxis.Depth, DivisorSource.ConstantOne, -32, 0,
            QuantityMode.PerDrawer, 1, condConGavetas, sortBase + 2),
        Regla2D(empresaId, modelId, "Frente Exterior Gaveta", melaminaId, MeasureMode.Rect2D,
            DimensionAxis.Width, DivisorSource.ConstantOne, -2, 0,
            DimensionAxis.None, DivisorSource.ConstantOne, 112, 0,
            QuantityMode.PerDrawer, 1, condConGavetas, sortBase + 3),
        Regla2D(empresaId, modelId, "Tapacanto de Gavetas", tapacantoId, MeasureMode.Perimeter1D,
            DimensionAxis.Width, DivisorSource.ConstantOne, -2, 0,
            DimensionAxis.None, DivisorSource.ConstantOne, 112, 0,
            QuantityMode.PerDrawer, 1, condConGavetas, sortBase + 4)
    ];

    // --- HELPERS INTERNOS ---

    private static string CondJson(RuleCondition condition) =>
        JsonSerializer.Serialize(condition, JsonOpciones);

    private static MaterialCatalogItem NuevoMaterial(
        Guid empresaId, string code, string name, MaterialType tipo,
        decimal? lengthIn, decimal? widthIn, decimal? heightIn,
        decimal unitCost, decimal wastePercent, string? colors) => new()
        {
            EmpresaId = empresaId,
            Code = code,
            Name = name,
            MaterialType = tipo,
            CommercialLengthInches = lengthIn,
            CommercialWidthInches = widthIn,
            CommercialHeightInches = heightIn,
            UnitCost = unitCost,
            DefaultWastePercent = wastePercent,
            ColorOptions = colors,
            IsActive = true
        };

    private static ProductCutRule Regla1D(
        Guid empresaId, Guid modelId, string partName, Guid materialId,
        DimensionAxis axis, DivisorSource divisor, int offsetSixteenths, int thicknessMult,
        QuantityMode qtyMode, int qtyFactor, string? conditionJson, int sortOrder) => new()
        {
            EmpresaId = empresaId,
            ProductModelId = modelId,
            PartName = partName,
            MaterialId = materialId,
            MeasureMode = MeasureMode.Length1D,
            Dim1Axis = axis,
            Dim1DivisorSource = divisor,
            Dim1CustomDivisor = 1m,
            Dim1OffsetSixteenths = offsetSixteenths,
            Dim1ThicknessMultiplier = thicknessMult,
            Dim2Axis = DimensionAxis.None,
            Dim2DivisorSource = DivisorSource.ConstantOne,
            Dim2CustomDivisor = 1m,
            QuantityMode = qtyMode,
            QuantityFactor = qtyFactor,
            ConditionJson = conditionJson,
            SortOrder = sortOrder
        };

    private static ProductCutRule Regla2D(
        Guid empresaId, Guid modelId, string partName, Guid materialId, MeasureMode mode,
        DimensionAxis dim1Axis, DivisorSource dim1Div, int dim1Offset, int dim1ThickMult,
        DimensionAxis dim2Axis, DivisorSource dim2Div, int dim2Offset, int dim2ThickMult,
        QuantityMode qtyMode, int qtyFactor, string? conditionJson, int sortOrder) => new()
        {
            EmpresaId = empresaId,
            ProductModelId = modelId,
            PartName = partName,
            MaterialId = materialId,
            MeasureMode = mode,
            Dim1Axis = dim1Axis,
            Dim1DivisorSource = dim1Div,
            Dim1CustomDivisor = 1m,
            Dim1OffsetSixteenths = dim1Offset,
            Dim1ThicknessMultiplier = dim1ThickMult,
            Dim2Axis = dim2Axis,
            Dim2DivisorSource = dim2Div,
            Dim2CustomDivisor = 1m,
            Dim2OffsetSixteenths = dim2Offset,
            Dim2ThicknessMultiplier = dim2ThickMult,
            QuantityMode = qtyMode,
            QuantityFactor = qtyFactor,
            ConditionJson = conditionJson,
            SortOrder = sortOrder
        };

    private static ProductHardwareRule ReglaHerraje(
        Guid empresaId, Guid modelId, Guid materialId,
        HardwareCalculationBasis basis, decimal factor, string? conditionJson, int sortOrder) => new()
        {
            EmpresaId = empresaId,
            ProductModelId = modelId,
            MaterialId = materialId,
            CalculationBasis = basis,
            Factor = factor,
            ConditionJson = conditionJson,
            SortOrder = sortOrder
        };
}
db = db.getSiblingDB("dikshith_stationary");

db.createCollection("stationary_items");

db.stationary_items.createIndex(
  { catalogCode: 1 },
  { unique: true, name: "ux_stationary_catalogCode" }
);

db.stationary_items.insertMany([
  {
    catalogCode: "DS-NB-001",
    shelfLabel: "Spiral lecture notebook",
    stationaryType: "Notebook",
    materialGrade: "80 gsm ruled paper",
    writingSpec: "Single-line ruling",
    formatSize: "A4",
    bundleCount: 6,
    shadeSet: "Ocean blue cover",
    rackSlot: "N1",
    restockFloor: 30,
    availableUnits: 180,
    retailRupees: NumberDecimal("72.00"),
    examKitReady: true,
    lastCheckedUtc: new Date()
  },
  {
    catalogCode: "DS-PEN-002",
    shelfLabel: "Fast-dry gel pen trio",
    stationaryType: "Pen",
    materialGrade: "Refillable polymer barrel",
    writingSpec: "0.5 mm black gel",
    formatSize: "3-pack",
    bundleCount: 3,
    shadeSet: "Black ink",
    rackSlot: "P2",
    restockFloor: 45,
    availableUnits: 260,
    retailRupees: NumberDecimal("54.00"),
    examKitReady: true,
    lastCheckedUtc: new Date()
  },
  {
    catalogCode: "DS-MRK-003",
    shelfLabel: "Whiteboard marker set",
    stationaryType: "Marker",
    materialGrade: "Low-odor dry erase ink",
    writingSpec: "Chisel tip",
    formatSize: "4-pack",
    bundleCount: 4,
    shadeSet: "Black blue red green",
    rackSlot: "M1",
    restockFloor: 20,
    availableUnits: 96,
    retailRupees: NumberDecimal("135.00"),
    examKitReady: false,
    lastCheckedUtc: new Date()
  },
  {
    catalogCode: "DS-ART-004",
    shelfLabel: "Graphite drawing pencil roll",
    stationaryType: "Pencil",
    materialGrade: "Cedar wood casing",
    writingSpec: "HB to 6B grades",
    formatSize: "8-piece roll",
    bundleCount: 8,
    shadeSet: "Graphite",
    rackSlot: "A3",
    restockFloor: 18,
    availableUnits: 74,
    retailRupees: NumberDecimal("210.00"),
    examKitReady: false,
    lastCheckedUtc: new Date()
  },
  {
    catalogCode: "DS-FILE-005",
    shelfLabel: "Document file sleeve",
    stationaryType: "File",
    materialGrade: "Transparent polypropylene",
    writingSpec: "Top-load pocket",
    formatSize: "A4",
    bundleCount: 12,
    shadeSet: "Clear",
    rackSlot: "F4",
    restockFloor: 40,
    availableUnits: 320,
    retailRupees: NumberDecimal("96.00"),
    examKitReady: false,
    lastCheckedUtc: new Date()
  },
  {
    catalogCode: "DS-GEO-006",
    shelfLabel: "Geometry compact kit",
    stationaryType: "Geometry",
    materialGrade: "Stainless steel compass",
    writingSpec: "Scale protractor divider",
    formatSize: "Box kit",
    bundleCount: 1,
    shadeSet: "Matte silver",
    rackSlot: "G1",
    restockFloor: 25,
    availableUnits: 112,
    retailRupees: NumberDecimal("165.00"),
    examKitReady: true,
    lastCheckedUtc: new Date()
  }
]);

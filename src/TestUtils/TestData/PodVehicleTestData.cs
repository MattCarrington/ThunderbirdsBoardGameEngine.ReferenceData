using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.KnownIdentities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Model;
using ThunderbirdsBoardGameEngine.ReferenceData.Testing.Fakes;

namespace ThunderbirdsBoardGameEngine.ReferenceData.Testing.TestData
{
    public class PodVehicleTestData
    {
        public static FakePodVehicleDefinitionCatalog CreatePodVehicleCatalog()
        {
            var mole = new ReferencePodVehicleDefinition(
                code: KnownPodVehicleCodes.Mole,
                displayName: "Mole"
            );

            var excavator = new ReferencePodVehicleDefinition(
                code: new PodVehicleCode("excavator"),
                displayName: "Excavator"
            );

            var mobileCrane = new ReferencePodVehicleDefinition(
                code: new PodVehicleCode("mobile-crane"),
                displayName: "Mobile Crane"
            );

            var laserCutter = new ReferencePodVehicleDefinition(
                code: new PodVehicleCode("laser-cutter"),
                displayName: "Laser Cutter"
            );

            var elevatorCars = new ReferencePodVehicleDefinition(
                code: new PodVehicleCode("elevator-cars"),
                displayName: "Elevator Cars"
            );

            return new FakePodVehicleDefinitionCatalog(mole, excavator, mobileCrane, laserCutter, elevatorCars);
        }
    }
}

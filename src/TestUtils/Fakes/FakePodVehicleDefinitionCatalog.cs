using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Model;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;

namespace ThunderbirdsBoardGameEngine.ReferenceData.Testing.Fakes
{
    public class FakePodVehicleDefinitionCatalog : IPodVehicleDefinitionCatalog
    {
        private readonly FrozenDictionary<PodVehicleCode, ReferencePodVehicleDefinition> _podVehicles;

        public FakePodVehicleDefinitionCatalog(params ReferencePodVehicleDefinition[] podVehicles)
        {
            _podVehicles = podVehicles.ToFrozenDictionary(podVehicle => podVehicle.Code);
        }

        public bool Exists(PodVehicleCode code)
        {
            return _podVehicles.ContainsKey(code);
        }

        public ImmutableArray<ReferencePodVehicleDefinition> GetAll()
        {
            return _podVehicles.Values.ToImmutableArray();
        }

        public ReferencePodVehicleDefinition GetByCode(PodVehicleCode code)
        {
            return _podVehicles[code];
        }

        public bool TryGetByCode(PodVehicleCode code, [NotNullWhen(true)] out ReferencePodVehicleDefinition? definition)
        {
            return _podVehicles.TryGetValue(code, out definition);
        }
    }
}

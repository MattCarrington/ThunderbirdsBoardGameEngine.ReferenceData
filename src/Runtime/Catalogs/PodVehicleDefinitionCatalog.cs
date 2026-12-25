using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Model;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;

namespace ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Catalogs
{
    internal class PodVehicleDefinitionCatalog : IPodVehicleDefinitionCatalog
    {
        private readonly FrozenDictionary<PodVehicleCode, ReferencePodVehicleDefinition> _byCode;
        private readonly ImmutableArray<ReferencePodVehicleDefinition> _podVehicles;

        public PodVehicleDefinitionCatalog(ReferenceDataSnapshot snapshot)
        {
            ArgumentNullException.ThrowIfNull(snapshot);

            _byCode = snapshot.PodVehicleDefinitions
                .ToDictionary(p => p.Code)
                .ToFrozenDictionary();

            _podVehicles = snapshot.PodVehicleDefinitions.ToImmutableArray();
        }

        public bool Exists(PodVehicleCode code)
        {
            return _byCode.ContainsKey(code);
        }

        public ImmutableArray<ReferencePodVehicleDefinition> GetAll()
        {
            return _podVehicles;
        }

        public ReferencePodVehicleDefinition GetByCode(PodVehicleCode code)
        {
            if (!_byCode.TryGetValue(code, out var definition))
            {
                throw new KeyNotFoundException($"Pod vehicle with code '{code}' not found.");
            }

            return definition;
        }

        public bool TryGetByCode(PodVehicleCode code, [NotNullWhen(true)] out ReferencePodVehicleDefinition? definition)
        {
            return _byCode.TryGetValue(code, out definition);
        }
    }
}

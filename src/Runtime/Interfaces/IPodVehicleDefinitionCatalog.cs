using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Model;

namespace ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces
{
    /// <summary>
    /// Provides lookup and enumeration access to reference pod vehicle definitions.
    /// </summary>
    public interface IPodVehicleDefinitionCatalog
    {
        /// <summary>
        /// Gets the pod vehicle definition associated with the specified code.
        /// </summary>
        /// <param name="code">The code to look up.</param>
        /// <param name="definition">When this method returns <see langword="true"/>, the matching definition; otherwise, <see langword="null"/>.</param>
        /// <returns><see langword="true"/> if a definition with the specified code is found; otherwise, <see langword="false"/>.</returns>
        bool TryGetByCode(
            PodVehicleCode code,
            [NotNullWhen(true)]
            out ReferencePodVehicleDefinition? definition);

        /// <summary>
        /// Gets all reference pod vehicle definitions.
        /// </summary>
        /// <returns>An immutable array containing all reference pod vehicle definitions.</returns>
        ImmutableArray<ReferencePodVehicleDefinition> GetAll();

        /// <summary>
        /// Gets the pod vehicle definition with the specified code.
        /// </summary>
        /// <param name="code">The code identifying the pod vehicle definition.</param>
        /// <returns>The pod vehicle definition associated with <paramref name="code"/>.</returns>
        ReferencePodVehicleDefinition GetByCode(PodVehicleCode code);

        /// <summary>
        /// Determines whether a definition exists for the specified pod vehicle code.
        /// </summary>
        /// <param name="code">The pod vehicle code to search for.</param>
        /// <returns>true if a definition exists for the specified code; otherwise, false.</returns>
        bool Exists(PodVehicleCode code);
    }
}
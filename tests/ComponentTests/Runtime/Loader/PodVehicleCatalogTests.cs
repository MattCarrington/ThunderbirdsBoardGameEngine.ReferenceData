using Microsoft.Extensions.DependencyInjection;
using ThunderbirdsBoardGameEngine.ReferenceData.ComponentTests.Helpers;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Enums;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using Xunit;

namespace ThunderbirdsBoardGameEngine.ReferenceData.ComponentTests.Loader
{
    public class PodVehicleCatalogTests
    {
        [Fact]
        public void CanLoadAllPodVehicleDefinitions()
        {
            // Arrange
            using var provider = ReferenceDataTestHost.BuildServiceProvider();

            var catalog = provider.GetRequiredService<IPodVehicleDefinitionCatalog>();

            // Act            
            var result = catalog.GetAll();

            // Assert
            Assert.NotEmpty(result);
            Assert.Equal(10, result.Length);
        }

        [Fact]
        public void CanLoadKnownPodVehicleDefinition()
        {
            // Arrange
            using var provider = ReferenceDataTestHost.BuildServiceProvider();

            var catalog = provider.GetRequiredService<IPodVehicleDefinitionCatalog>();

            // Act            
            var result = catalog.TryGetByCode(new PodVehicleCode("domo"), out var definition);

            // Assert
            Assert.True(result);
            Assert.NotNull(definition);
            Assert.Equal("domo", definition.Code.ToString());
            Assert.Equal("DOMO", definition.DisplayName);
        }
    }
}

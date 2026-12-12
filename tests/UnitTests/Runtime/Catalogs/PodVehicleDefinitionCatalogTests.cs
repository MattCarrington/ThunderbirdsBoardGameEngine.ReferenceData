using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Catalogs;
using ThunderbirdsBoardGameEngine.ReferenceData.Testing.Builders;
using Xunit;

namespace ThunderbirdsBoardGameEngine.ReferenceData.Runtime.UnitTests.Catalogs
{
    public class PodVehicleDefinitionCatalogTests
    {
        [Fact]
        public void Constructor_WithNullSnapshot_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new PodVehicleDefinitionCatalog(null!));
        }

        [Fact]
        public void TryGetByCode_WithExistingCode_ReturnsTrueAndDefinition()
        {
            // Arrange
            var catalog = CreateCatalog();

            var code = new PodVehicleCode("pod-vehicle-2");

            // Act
            var result = catalog.TryGetByCode(code, out var definition);

            // Assert
            Assert.True(result);
            Assert.NotNull(definition);
            Assert.Equal(code, definition.Code);
            Assert.Equal("Pod Vehicle 2", definition.DisplayName);
        }

        [Fact]
        public void TryGetByCode_WithNonExistingCode_ReturnsFalseAndNull()
        {
            // Arrange
            var catalog = CreateCatalog();

            var code = new PodVehicleCode("non-existing-code");

            // Act
            var result = catalog.TryGetByCode(code, out var definition);

            // Assert
            Assert.False(result);
            Assert.Null(definition);
        }

        [Fact]
        public void GetAll_WhenCalled_ReturnsAllThunderbirds()
        {
            // Arrange
            var catalog = CreateCatalog();

            // Act
            var result = catalog.GetAll();

            // Assert
            Assert.Equal(2, result.Length);

            Assert.Contains(
                result,
                t => t.Code == new PodVehicleCode("pod-vehicle-1") && t.DisplayName == "Pod Vehicle 1");

            Assert.Contains(
                result,
                t => t.Code == new PodVehicleCode("pod-vehicle-2") && t.DisplayName == "Pod Vehicle 2");
        }

        [Fact]
        public void GetByCode_WithExistingCode_ReturnsDefinition()
        {
            // Arrange
            var catalog = CreateCatalog();

            var code = new PodVehicleCode("pod-vehicle-1");
            // Act
            var definition = catalog.GetByCode(code);

            // Assert
            Assert.NotNull(definition);
            Assert.Equal(code, definition.Code);
            Assert.Equal("Pod Vehicle 1", definition.DisplayName);
        }

        [Fact]
        public void GetByCode_WithNonExistingCode_ThrowsKeyNotFoundException()
        {
            // Arrange
            var catalog = CreateCatalog();

            var code = new PodVehicleCode("non-existing-code");

            // Act & Assert
            Assert.Throws<KeyNotFoundException>(() => catalog.GetByCode(code));
        }

        [Fact]
        public void Exists_WithExistingCode_ReturnsTrue()
        {
            // Arrange
            var catalog = CreateCatalog();

            // Act
            var result = catalog.Exists(new PodVehicleCode("pod-vehicle-1"));

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void Exists_WithNonExistingCode_ReturnsFalse()
        {
            // Arrange
            var catalog = CreateCatalog();

            // Act
            var result = catalog.Exists(new PodVehicleCode("non-existing-code"));

            // Assert
            Assert.False(result);
        }

        private static PodVehicleDefinitionCatalog CreateCatalog()
        {
            var snapshot = new ReferenceDataSnapshotBuilder()
                .WithPodVehicle("pod-vehicle-1", "Pod Vehicle 1")
                .WithPodVehicle("pod-vehicle-2", "Pod Vehicle 2")
                .Build();

            return new PodVehicleDefinitionCatalog(snapshot);
        }
    }
}

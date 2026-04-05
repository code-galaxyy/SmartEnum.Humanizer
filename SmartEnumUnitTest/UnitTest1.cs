using System.ComponentModel;
using Xunit;
using SmartEnum.Humanizer;

namespace SmartEnum.Humanizer.Tests
{
    public enum TestEnum
    {
        [Description("With Desc")]
        WithDescription,

        WithoutDescription,

        Simple
    }

    public class HumanizerTests
    {
        [Fact]
        public void Should_Return_Description_When_Attribute_Present()
        {
            // Arrange
            var val = TestEnum.WithDescription;

            // Act
            var result = val.ToHumanizedString();

            // Assert
            Assert.Equal("With Desc", result);
        }

        [Fact]
        public void Should_Split_PascalCase_When_Description_Missing()
        {
            // Arrange
            var val = TestEnum.WithoutDescription;

            // Act
            var result = val.ToHumanizedString();

            // Assert
            Assert.Equal("Without Description", result);
        }

        [Fact]
        public void Should_Handle_Single_Word_Without_Space()
        {
            // Arrange
            var val = TestEnum.Simple;

            // Act
            var result = val.ToHumanizedString();

            // Assert
            Assert.Equal("Simple", result);
        }

        [Fact]
        public void Should_Cache_Results_Correctly()
        {
            // First call (populates cache)
            var result1 = TestEnum.WithDescription.ToHumanizedString();

            // Second call (hits cache)
            var result2 = TestEnum.WithDescription.ToHumanizedString();

            Assert.Equal(result1, result2);
            Assert.Equal("With Desc", result2);
        }
    }
}
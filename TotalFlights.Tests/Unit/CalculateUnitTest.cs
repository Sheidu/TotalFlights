using TotalFlights.DTOs;
using TotalFlights.Services;

namespace TotalFlights.Tests.Unit
{
    public class CalculateUnitTest
    {
        [Fact]
        public void Simple()
        {
            var service = new CalculateService();

            var result = service.CalculatePath(new List<ItemDTO>
            {
                new ItemDTO { SourceCode = "A", DestinationCode = "B" }
            });

            var expected = new ItemDTO { SourceCode = "A", DestinationCode = "B" };
            Assert.Equal(expected.SourceCode, result.SourceCode);
            Assert.Equal(expected.DestinationCode, result.DestinationCode);
        }

        [Fact]
        public void Simple2()
        {
            var service = new CalculateService();

            var result = service.CalculatePath(new List<ItemDTO>
            {
                new ItemDTO { SourceCode = "B", DestinationCode = "C" },
                new ItemDTO { SourceCode = "A", DestinationCode = "B" }
            });

            var expected = new ItemDTO { SourceCode = "A", DestinationCode = "C" };
            Assert.Equal(expected.SourceCode, result.SourceCode);
            Assert.Equal(expected.DestinationCode, result.DestinationCode);
        }

        [Fact]
        public void Long()
        {
            var service = new CalculateService();

            var result = service.CalculatePath(new List<ItemDTO>
            {
                new ItemDTO { SourceCode = "D", DestinationCode = "E" },
                new ItemDTO { SourceCode = "B", DestinationCode = "C" },
                new ItemDTO { SourceCode = "A", DestinationCode = "B" },
                new ItemDTO { SourceCode = "C", DestinationCode = "D" }
            });

            var expected = new ItemDTO { SourceCode = "A", DestinationCode = "E" };
            Assert.Equal(expected.SourceCode, result.SourceCode);
            Assert.Equal(expected.DestinationCode, result.DestinationCode);
        }

        [Fact]
        public void MultipleValidPaths()
        {
            var service = new CalculateService();

            var ex = Assert.Throws<InvalidOperationException>(() => service.CalculatePath(new List<ItemDTO>
            {
                new ItemDTO { SourceCode = "I", DestinationCode = "E" },
                new ItemDTO { SourceCode = "B", DestinationCode = "C" },
                new ItemDTO { SourceCode = "A", DestinationCode = "B" },
                new ItemDTO { SourceCode = "C", DestinationCode = "D" }
            }));
            Assert.Equal("Multiple valid flight paths found.", ex.Message);
        }

        [Fact]
        public void DuplicateStart()
        {
            var service = new CalculateService();

            var ex = Assert.Throws<InvalidOperationException>(() => service.CalculatePath(new List<ItemDTO>
            {
                new ItemDTO { SourceCode = "A", DestinationCode = "B" },
                new ItemDTO { SourceCode = "A", DestinationCode = "C" }
            }));
            Assert.Equal($"Duplicate starts found: A", ex.Message);
        }

        [Fact]
        public void DuplicateStart2()
        {
            var service = new CalculateService();

            var ex = Assert.Throws<InvalidOperationException>(() => service.CalculatePath(new List<ItemDTO>
            {
                new ItemDTO { SourceCode = "A", DestinationCode = "B" },
                new ItemDTO { SourceCode = "B", DestinationCode = "C" },
                new ItemDTO { SourceCode = "B", DestinationCode = "D" }
            }));
            Assert.Equal($"Duplicate starts found: B", ex.Message);
        }

        [Fact]
        public void DuplicateEnd()
        {
            var service = new CalculateService();

            var ex = Assert.Throws<InvalidOperationException>(() => service.CalculatePath(new List<ItemDTO>
            {
                new ItemDTO { SourceCode = "A", DestinationCode = "B" },
                new ItemDTO { SourceCode = "C", DestinationCode = "B" }
            }));
            Assert.Equal($"Duplicate ends found: B", ex.Message);
        }

        [Fact]
        public void EmptyCodes()
        {
            var service = new CalculateService();

            var ex = Assert.Throws<InvalidOperationException>(() => service.CalculatePath(new List<ItemDTO>
            {
                new ItemDTO { SourceCode = "", DestinationCode = "B" },
                new ItemDTO { SourceCode = "B", DestinationCode = "C" }
            }));
            Assert.Equal($"Empty source or destination codes found in pairs: (, B)", ex.Message);
        }
    }
}

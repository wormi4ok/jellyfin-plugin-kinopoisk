using KinopoiskUnofficialInfo.ApiClient;
using Xunit;

namespace Jellyfin.Plugin.Kinopoisk.Tests
{
    public class PersonInfoTests
    {
        [Fact]
        public void ShouldSkipStaffWithoutName()
        {
            var staff = new[]
            {
                new StaffResponse { StaffId = 1, NameRu = "Тимоти Шаламе" },
                new StaffResponse { StaffId = 2, NameRu = " ", NameEn = "" },
                new StaffResponse { StaffId = 3, NameEn = "Josh Safdie" }
            };

            var persons = staff.ToPersonInfos();

            Assert.Collection(persons,
                p => { Assert.Equal("Тимоти Шаламе", p.Name); Assert.Equal(1, p.SortOrder); },
                p => { Assert.Equal("Josh Safdie", p.Name); Assert.Equal(2, p.SortOrder); });
        }
    }
}

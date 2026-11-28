using MarkUnit;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests.MarkUnit.NET
{
    [TestClass]
    public class StringHelperFixture
    {
        [DataTestMethod]
        [DataRow("ABC", "", true)]
        [DataRow(null, null, true)]
        [DataRow(null, "", true)]
        [DataRow(null, "A", false)]
        [DataRow("ABC", null, true)]
        [DataRow("ABC", "A", false)]
        [DataRow("ABC", "A*", true)]
        [DataRow("ABC", "*A*", true)]
        [DataRow("ABC", "*B*", true)]
        [DataRow("ABC", "B*", false)]
        [DataRow("ABC", "*C", true)]
        [DataRow("ABC", "*C*", true)]
        [DataRow("ABC", "*", true)]
        [DataRow("", "*", true)]
        [DataRow("ABC", "**", true)]
        [DataRow("ABC", "A*C", true)]
        [DataRow("ABBC", "A*B*C", true)]
        [DataRow("ABC", "A*D", false)]
        [DataRow("abc", "A*C", true)]
        [DataRow("XY.Data.Services", "XY.*.Services", true)]
        [DataRow("XY.Services", "XY.*.Services", false)]
        [DataRow("XY.Services.dll", "XY.*.dll", true)]
        [DataRow("A.B", "A.B", true)]
        [DataRow("AxB", "A.B", false)]
        [DataRow("A(1)", "A(*)", true)]

        public void Matches_Should_TreatAsteriskAsWildcardAnywhere(string text, string pattern, bool expectedResult)
        {
            var matches = text.Matches(pattern);
            Assert.AreEqual(expectedResult, matches);
        }
    }
}
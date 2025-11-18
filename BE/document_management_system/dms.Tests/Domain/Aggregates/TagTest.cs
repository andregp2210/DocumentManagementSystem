using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Aggregates;
using dms.Domain.Exceptions;
using dms.Domain.Exceptions.Errors;

namespace dms.Tests.Domain.Aggregates
{
    [TestClass]
    public class TagTest
    {
        [TestMethod]
        public void Tag_ShouldBe_Created()
        {
            string tagValue = "valid_tag";
            var tag = new Tag($"#{tagValue}");

            Assert.AreNotEqual(Guid.Empty, tag.Id);
            Assert.AreEqual(tagValue, tag.Value);
        }
        [TestMethod]
        public void Tag_Should_RemoveTagSymbol()
        {
            string tagValue = "valid_tag";
            var tag = new Tag($"#{tagValue}");

            Assert.AreNotEqual(Guid.Empty, tag.Id);
            Assert.AreEqual(tagValue, tag.Value);
        }
        [TestMethod]
        public void Tag_ShouldBe_Normalized()
        {
            string tagValue = "VALID_TAG";
            var tag = new Tag($"#{tagValue}");

            Assert.AreNotEqual(Guid.Empty, tag.Id);
            Assert.AreEqual(tagValue.ToLowerInvariant(), tag.Value);
        }
        [TestMethod]
        public void Tag_ShouldBe_Trimed()
        {
            string tagValue = "valid_tag";
            var tag = new Tag($" #{tagValue} ");

            Assert.AreNotEqual(Guid.Empty, tag.Id);
            Assert.AreEqual(tagValue, tag.Value);
        }
        [TestMethod]
        public void Tag_Should_NormalizeValue_EvenIf_OrigianlInput_IsLonger()
        {
            string tagValue = "VALID_TAG";
            var tag = new Tag($"  #{tagValue}  ");

            Assert.AreNotEqual(Guid.Empty, tag.Id);
            Assert.AreEqual(tagValue.ToLowerInvariant(), tag.Value);
        }
        [TestMethod]
        public void Tag_Should_RemoveAll_Starting_TagSymbols()
        {
            string tagValue = "tag";
            var tag = new Tag($"##{tagValue}");

            Assert.AreNotEqual(Guid.Empty, tag.Id);
            Assert.AreEqual(tagValue, tag.Value);
        }
        [TestMethod]
        public void Validate_Should_ReturnError_When_TagIsEmpty()
        {
            var ex = Assert.ThrowsException<DomainException>(() => new Tag(""));
            var error = TagErrors.Empty();

            Assert.AreEqual(error.Code, ex.ErrorCode);
        }
        [TestMethod]
        public void Validate_Should_ReturnError_When_TagLimitIsExceeded()
        {
            var ex = Assert.ThrowsException<DomainException>(() => new Tag("#1234567890123456"));
            var error = TagErrors.LimitExceeded(15);

            Assert.AreEqual(error.Code, ex.ErrorCode);
        }
        [TestMethod]
        public void Validate_Should_ReturnError_When_TagHasInvalidFormat()
        {
            var ex = Assert.ThrowsException<DomainException>(() => new Tag("#tag%"));
            var error = TagErrors.InvalidFormat();

            Assert.AreEqual(error.Code, ex.ErrorCode);
        }
        [TestMethod]
        public void Validate_Should_ReturnError_When_TagIsBlacklisted()
        {
            string value = "#stupid";
            var ex = Assert.ThrowsException<DomainException>(() => new Tag(value));
            var error = TagErrors.Blacklisted(value);

            Assert.AreEqual(error.Code, ex.ErrorCode);
        }
    }
}

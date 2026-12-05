using Maple2.Model.Validators;

namespace Maple2.Server.Tests.Validators;

public class GuildNameValidatorTests {
    [TestCase("혁명부", true)]
    [TestCase("Guild123", true)]
    [TestCase("혁명Guild123", true)]
    [TestCase("가힣", true)]
    [TestCase("", false)]
    [TestCase("혁명 부", false)]
    [TestCase("혁명부\n", false)]
    [TestCase("혁명부", false)]
    [TestCase("Guild-123", false)]
    public void ValidGuildName(string name, bool expected) {
        Assert.That(GuildNameValidator.ValidName(name), Is.EqualTo(expected));
    }

    [TestCase("학생회장", true)]
    [TestCase("학생부회장", true)]
    [TestCase("매화의 가조", true)]
    [TestCase("난초의 무조", true)]
    [TestCase("국화의 극조", true)]
    [TestCase("죽목의 미조", true)]
    [TestCase("Team1 회장", true)]
    [TestCase("1", true)]
    [TestCase("12345678901234장", true)]
    [TestCase("123456789012345장", false)]
    [TestCase("", false)]
    [TestCase(" 학생회장", false)]
    [TestCase("학생회장 ", false)]
    [TestCase("학생  회장", false)]
    [TestCase("학생\t회장", false)]
    [TestCase("학생\u00a0회장", false)]
    [TestCase("학생회장\n", false)]
    public void ValidRankName(string name, bool expected) {
        Assert.That(GuildNameValidator.ValidRankName(name), Is.EqualTo(expected));
    }
}

using AnhTuanPhan.EditorToolkit.BatchRename;
using NUnit.Framework;

namespace AnhTuanPhan.EditorToolkit.Tests
{
    public class RenameRuleTests
    {
        [Test]
        public void Apply_FindAndReplace_ReplacesEveryOccurrence()
        {
            var rule = new RenameRule { Find = "Old", Replace = "New" };

            Assert.That(rule.Apply("Old_Button_Old", 0), Is.EqualTo("New_Button_New"));
        }

        [Test]
        public void Apply_PrefixAndSuffix_WrapTheName()
        {
            var rule = new RenameRule { Prefix = "UI_", Suffix = "_Icon" };

            Assert.That(rule.Apply("Coin", 0), Is.EqualTo("UI_Coin_Icon"));
        }

        [Test]
        public void Apply_Numbering_UsesStartNumberIndexAndPadding()
        {
            var rule = new RenameRule { UseNumbering = true, StartNumber = 1, NumberPadding = 3, NumberSeparator = "_" };

            Assert.That(rule.Apply("Enemy", 0), Is.EqualTo("Enemy_001"));
            Assert.That(rule.Apply("Enemy", 9), Is.EqualTo("Enemy_010"));
        }

        [Test]
        public void Apply_AllRulesTogether_RunInDocumentedOrder()
        {
            var rule = new RenameRule
            {
                Find = "tmp",
                Replace = "final",
                Prefix = "SFX_",
                UseNumbering = true,
                StartNumber = 5,
                NumberPadding = 2
            };

            Assert.That(rule.Apply("hit_tmp", 1), Is.EqualTo("SFX_hit_final_06"));
        }

        [Test]
        public void Apply_EmptyFind_LeavesNameUnchanged()
        {
            var rule = new RenameRule { Find = string.Empty, Replace = "X" };

            Assert.That(rule.Apply("Player", 0), Is.EqualTo("Player"));
        }

        [TestCase("Player", true)]
        [TestCase("", false)]
        [TestCase("   ", false)]
        [TestCase("Bad/Name", false)]
        [TestCase("What?", false)]
        public void IsValidName_RejectsEmptyAndFileSystemCharacters(string name, bool expected)
        {
            Assert.That(RenameRule.IsValidName(name), Is.EqualTo(expected));
        }

        [Test]
        public void FindDuplicates_IsCaseInsensitive()
        {
            var duplicates = RenameRule.FindDuplicates(new[] { "Coin", "coin", "Gem" });

            // Query through the set itself: that is how the window checks names, with the set's comparer.
            Assert.That(duplicates.Contains("Coin"), Is.True);
            Assert.That(duplicates.Contains("COIN"), Is.True);
            Assert.That(duplicates.Contains("Gem"), Is.False);
        }
    }
}

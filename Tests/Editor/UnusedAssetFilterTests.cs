using AnhTuanPhan.EditorToolkit.UnusedAssets;
using NUnit.Framework;

namespace AnhTuanPhan.EditorToolkit.Tests
{
    public class UnusedAssetFilterTests
    {
        [TestCase("Assets/Art/Hero.png")]
        [TestCase("Assets/Audio/Music/Theme.ogg")]
        [TestCase("Assets/Prefabs/Enemy.prefab")]
        public void IsCandidate_RegularAssets_AreCandidates(string path)
        {
            Assert.That(UnusedAssetFilter.IsCandidate(path), Is.True);
        }

        [TestCase("Assets/Scripts/Player.cs")]
        [TestCase("Assets/Scripts/Game.asmdef")]
        [TestCase("Assets/Shaders/Toon.shadergraph")]
        [TestCase("Assets/Plugins/Android/lib.aar")]
        [TestCase("Assets/Tools/Editor/Icon.png")]
        [TestCase("Assets/StreamingAssets/config.json")]
        [TestCase("Packages/com.unity.ugui/Runtime/Image.png")]
        [TestCase("")]
        public void IsCandidate_CodeSpecialFoldersAndPackages_AreSkipped(string path)
        {
            Assert.That(UnusedAssetFilter.IsCandidate(path), Is.False);
        }

        [Test]
        public void IsCandidate_AcceptsWindowsSeparators()
        {
            Assert.That(UnusedAssetFilter.IsCandidate("Assets\\Art\\Hero.png"), Is.True);
            Assert.That(UnusedAssetFilter.IsCandidate("Assets\\Tools\\Editor\\Icon.png"), Is.False);
        }

        [TestCase("Assets/Resources/Config.asset", true)]
        [TestCase("Assets/Game/Resources/UI/Popup.prefab", true)]
        [TestCase("Assets/MyResources/Popup.prefab", false)]
        public void IsInResourcesFolder_MatchesWholeFolderNameOnly(string path, bool expected)
        {
            Assert.That(UnusedAssetFilter.IsInResourcesFolder(path), Is.EqualTo(expected));
        }
    }

    public class FileSizeFormatterTests
    {
        [TestCase(0L, "0 B")]
        [TestCase(512L, "512 B")]
        [TestCase(1536L, "1.5 KB")]
        [TestCase(5L * 1024 * 1024, "5 MB")]
        public void Format_PicksTheLargestFittingUnit(long bytes, string expected)
        {
            Assert.That(FileSizeFormatter.Format(bytes), Is.EqualTo(expected));
        }
    }
}

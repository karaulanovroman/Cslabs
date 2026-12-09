using NUnit.Framework;
using sem_1_lab_09_rpg_character;

namespace sem_1_lab_09_rpg_character.Tests;

public class CharacterTests
{
    [Test]
    public void Constructor_ValidArguments_SetsInitialValues()
    {
        var character = new Character("Aria", 100);

        Assert.That(character.Name, Is.EqualTo("Aria"));
        Assert.That(character.MaxHealth, Is.EqualTo(100));
        Assert.That(character.Health, Is.EqualTo(100));
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Constructor_EmptyName_ThrowsArgumentException(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => new Character(invalidName, 100));
    }

    [TestCase(0)]
    [TestCase(-50)]
    public void Constructor_NonPositiveMaxHealth_ThrowsArgumentException(int invalidHealth)
    {
        Assert.Throws<ArgumentException>(() => new Character("Aria", invalidHealth));
    }

    [Test]
    public void TakeDamage_DoesNotMakeHealthNegative()
    {
        var character = new Character("Mage", 100);
        character.TakeDamage(150);
        Assert.That(character.Health, Is.EqualTo(0));
    }

    [Test]
    public void TakeDamage_NegativeDamage_ThrowsArgumentException()
    {
        var character = new Character("Aria", 100);
        Assert.Throws<ArgumentException>(() => character.TakeDamage(-10));
    }

    [Test]
    public void TakeDamage_AccountsForDefense_WithoutHealing()
    {
        string tempFile = Path.GetTempFileName();
        try
        {
            File.WriteAllText(tempFile, "Aria|Mage|100|1|0|50|12|10");
            var character = Character.LoadFromFile(tempFile);

            // Урон меньше защиты (5 < 10) — здоровье не должно вырасти
            character.TakeDamage(5);
            Assert.That(character.Health, Is.EqualTo(100));

            // Урон больше защиты (25 - 10 = 15) — здоровье уменьшается на 15
            character.TakeDamage(25);
            Assert.That(character.Health, Is.EqualTo(85));
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Test]
    public void Heal_DoesNotExceedMaxHealth()
    {
        var character = new Character("Aria", 100);
        character.TakeDamage(30);

        character.Heal(50);

        Assert.That(character.Health, Is.EqualTo(100));
    }

    [Test]
    public void Heal_NegativeAmount_ThrowsArgumentException()
    {
        var character = new Character("Aria", 100);
        Assert.Throws<ArgumentException>(() => character.Heal(-20));
    }

    [Test]
    public void GainExperienceAndLevelUp_ValidFlow_IncreasesStats()
    {
        var character = new Character("Aria", 100);
        character.GainExperience(120);

        character.LevelUp();

        Assert.That(character.Level, Is.EqualTo(1));
        Assert.That(character.Experience, Is.EqualTo(20));
        Assert.That(character.Strength, Is.EqualTo(1));
        Assert.That(character.Defense, Is.EqualTo(1));
    }

    [Test]
    public void LevelUp_NotEnoughExperience_ThrowsInvalidOperationException()
    {
        var character = new Character("Aria", 100);
        character.GainExperience(99);

        Assert.Throws<InvalidOperationException>(() => character.LevelUp());
    }

    [Test]
    public void GainAndSpendGold_ValidOperations_UpdatesGold()
    {
        var character = new Character("Aria", 100);
        character.GainGold(100);

        character.SpendGold(40);

        Assert.That(character.Gold, Is.EqualTo(60));
    }

    [Test]
    public void SpendGold_MoreThanAvailable_ThrowsInvalidOperationException()
    {
        var character = new Character("Aria", 100);
        character.GainGold(30);

        Assert.Throws<InvalidOperationException>(() => character.SpendGold(50));
    }

    [Test]
    public void ChooseClass_ValidAndInvalidValues_WorksCorrectly()
    {
        var character = new Character("Aria", 100);
        character.ChooseClass("Mage");

        Assert.That(character.CharClass, Is.EqualTo("Mage"));
        Assert.Throws<ArgumentException>(() => character.ChooseClass(""));
    }

    [Test]
    public void LoadFromFile_ValidFile_ParsesAllProperties()
    {
        string tempFile = Path.GetTempFileName();
        try
        {
            File.WriteAllText(tempFile, "Aria|Mage|100|1|0|50|12|5");
            var character = Character.LoadFromFile(tempFile);

            Assert.That(character.Name, Is.EqualTo("Aria"));
            Assert.That(character.CharClass, Is.EqualTo("Mage"));
            Assert.That(character.MaxHealth, Is.EqualTo(100));
            Assert.That(character.Health, Is.EqualTo(100));
            Assert.That(character.Level, Is.EqualTo(1));
            Assert.That(character.Experience, Is.EqualTo(0));
            Assert.That(character.Gold, Is.EqualTo(50));
            Assert.That(character.Strength, Is.EqualTo(12));
            Assert.That(character.Defense, Is.EqualTo(5));
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Test]
    public void LoadFromFile_CorruptedFile_ThrowsFormatException()
    {
        string tempFile = Path.GetTempFileName();
        try
        {
            File.WriteAllText(tempFile, "Aria|Mage|100");
            Assert.Throws<FormatException>(() => Character.LoadFromFile(tempFile));
        }
        finally
        {
            File.Delete(tempFile);
        }
    }
}

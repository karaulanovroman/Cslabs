using GameReplay;
using NUnit.Framework;
using System.IO;
using System.Numerics;
using System.Text;

namespace sem_1_lab_12_tests;

public class WorldTests
{
    [Test]
    public void Interact_ChangesPlayerHealthDependingOnObject()
    {
        World world = LoadWorld();
        GameObject monster = world.FindAt(5, 1)!;
        GameObject campfire = world.FindAt(5, 4)!;

        monster.Interact(world.Player);
        Assert.That(world.Player.Health, Is.EqualTo(20));

        campfire.Interact(world.Player);
        Assert.That(world.Player.Health, Is.EqualTo(25));
    }

    [Test]
    public void Interact_TwiceWithSameChest_ReportsDifferentResults()
    {
        World world = LoadWorld();
        GameObject chest = world.FindAt(7, 3)!;

        string firstResult = chest.Interact(world.Player);
        string secondResult = chest.Interact(world.Player);

        Assert.That(secondResult, Is.Not.EqualTo(firstResult));
    }

    [Test]
    public void Chest_WhenOpened_ChangesMapSymbolAndMapRows()
    {
        World world = LoadWorld();
        GameObject chest = world.FindAt(7, 3)!;

        Assert.That(chest.MapSymbol, Is.EqualTo('C'));
        Assert.That(world.GetMapRows()[3][7], Is.EqualTo('C'));

        chest.Interact(world.Player);

        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
        Assert.That(world.GetMapRows()[3][7], Is.EqualTo('c'));
        Assert.That(world.GetMapRows()[5][9], Is.EqualTo('C')); // Второй сундук остался закрытым
    }

    [Test]
    public void PlayerHealth_StaysWithinZeroAndThirty()
    {
        var player = new Player();
        var monster = new Monster(0, 0);
        var campfire = new CampFire(0, 0);

        // Лечение при полном здоровье не поднимает выше 30
        campfire.Interact(player);
        Assert.That(player.Health, Is.EqualTo(30));

        // 4 удара по 10 урона опускают здоровье до 0, но не в минус
        for (int i = 0; i < 4; i++)
        {
            monster.Interact(player);
        }
        Assert.That(player.Health, Is.EqualTo(0));

        // Костёр всё ещё лечит персонажа с 0 HP
        campfire.Interact(player);
        Assert.That(player.Health, Is.EqualTo(5));
    }

    [Test]
    public void FindAt_EmptyWallPlayerOrOutOfBounds_ReturnsNull()
    {
        World world = LoadWorld();

        Assert.That(world.FindAt(0, 0), Is.Null);   // Стена '#'
        Assert.That(world.FindAt(2, 2), Is.Null);   // Игрок 'P'
        Assert.That(world.FindAt(1, 1), Is.Null);   // Пустая клетка '.'
        Assert.That(world.FindAt(-1, 0), Is.Null);  // Выход за границы слева
        Assert.That(world.FindAt(12, 2), Is.Null);  // Выход за границы справа
        Assert.That(world.FindAt(0, 7), Is.Null);   // Выход за границы снизу
    }

    [Test]
    public void AppendGameEvent_FormatsAndAppendsLineToStringBuilder()
    {
        var sb = new StringBuilder();
        sb.AppendGameEvent(1, 5, 4, "Сундук открыт");

        Assert.That(sb.ToString(), Is.EqualTo($"Ход 1 | (5, 4) | Сундук открыт{Environment.NewLine}"));
    }

    [Test]
    public void GameSession_StepAndGetFrame_UpdatesStateCorrectly()
    {
        string worldPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "world.txt");
        string tempInteractions = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(tempInteractions, new[] { "7|3", "5|1", "12|2" });
            var session = new GameSession(worldPath, tempInteractions);

            // До первого хода
            ReplayFrame initialFrame = session.GetFrame();
            Assert.That(initialFrame.Health, Is.EqualTo(30));
            Assert.That(initialFrame.CompletedSteps, Is.EqualTo(0));
            Assert.That(initialFrame.TotalSteps, Is.EqualTo(3));
            Assert.That(initialFrame.LastTarget, Is.Null);
            Assert.That(initialFrame.LogText, Is.Empty);

            // Ход 1: открываем сундук (7, 3)
            session.Step();
            ReplayFrame afterStep1 = session.GetFrame();
            Assert.That(afterStep1.CompletedSteps, Is.EqualTo(1));
            Assert.That(afterStep1.LastTarget, Is.EqualTo(new ReplayCell(7, 3)));
            Assert.That(afterStep1.MapRows[3][7], Is.EqualTo('c'));

            // Ход 2: атака монстра (5, 1)
            session.Step();
            Assert.That(session.GetFrame().Health, Is.EqualTo(20));

            // Ход 3: выход за границы карты (12, 2) + завершение сценария
            session.Step();
            ReplayFrame finalFrame = session.GetFrame();
            Assert.That(finalFrame.CompletedSteps, Is.EqualTo(3));
            Assert.That(finalFrame.LogText, Does.Contain("Итоговое здоровье 20"));

            // Повторный Step() после завершения не меняет состояние
            session.Step();
            Assert.That(session.GetFrame().CompletedSteps, Is.EqualTo(3));
        }
        finally
        {
            File.Delete(tempInteractions);
        }
    }

    private static World LoadWorld()
    {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "world.txt");
        return World.Load(path);
    }
}

using HelixJump.Gameplay;
using NUnit.Framework;

namespace HelixJump.Tests
{
    public sealed class RunProgressTests
    {
        [Test]
        public void AHeightAtTheBoundaryDoesNotClearTheFloor()
        {
            var progress = new RunProgress(new[] { 4f, 2f, 0f }, -4f);
            progress.ObserveHeight(4f);
            Assert.That(progress.FloorsPassed, Is.Zero);
            progress.ObserveHeight(3.99f);
            Assert.That(progress.FloorsPassed, Is.EqualTo(1));
        }

        [Test]
        public void FallingAcrossMultipleFloorsCreditsEveryFloorOnlyOnce()
        {
            var progress = new RunProgress(new[] { 4f, 2f, 0f }, -4f);
            progress.ObserveHeight(1f);
            progress.ObserveHeight(3f);
            progress.ObserveHeight(1f);
            Assert.That(progress.FloorsPassed, Is.EqualTo(2));
            progress.ObserveHeight(-1f);
            Assert.That(progress.FloorsPassed, Is.EqualTo(3));
        }

        [Test]
        public void FinishNeedsAllFloorsAndFreezesTheState()
        {
            var progress = new RunProgress(new[] { 4f, 2f }, -4f);
            Assert.That(progress.TryWin(), Is.False);
            progress.ObserveHeight(1f);
            Assert.That(progress.TryWin(), Is.True);
            progress.ObserveHeight(-10f);
            Assert.That(progress.Status, Is.EqualTo(RunStatus.Won));
            Assert.That(progress.TryWin(), Is.False);
        }

        [Test]
        public void MissingFinishEndsTheRunWithoutAllowingAWin()
        {
            var progress = new RunProgress(new[] { 4f }, -4f);
            progress.ObserveHeight(-5f);
            Assert.That(progress.Status, Is.EqualTo(RunStatus.Lost));
            Assert.That(progress.TryWin(), Is.False);
        }

        [Test]
        public void TowerWithNoIntermediateFloorsCanStillFinish()
        {
            var progress = new RunProgress(new float[0], -4f);
            Assert.That(progress.TryWin(), Is.True);
        }

        [Test]
        public void InvalidFloorOrderingIsRejected()
        {
            Assert.That(() => new RunProgress(new[] { 2f, 4f }, -4f), Throws.ArgumentException);
            Assert.That(() => new RunProgress(new[] { -5f }, -4f), Throws.ArgumentException);
        }
    }
}

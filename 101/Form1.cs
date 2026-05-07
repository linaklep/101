using System;
using System.Windows.Forms;

namespace _101
{
    public partial class Form1 : Form
    {
        private IState _currentState;

        public Form1()
        {
            InitializeComponent();
            _currentState = new UnlockedState(); // Початковий стан
        }

        private void btnPlay_Click(object sender, EventArgs e) => _currentState.Play();
        private void btnStop_Click(object sender, EventArgs e) => _currentState.Stop();
        private void btnPause_Click(object sender, EventArgs e) => _currentState.Pause();
        private void btnRepeat_Click(object sender, EventArgs e) => _currentState.Repeat();

        private void rbUnlocked_CheckedChanged(object sender, EventArgs e)
        {
            if (rbUnlocked.Checked) _currentState = new UnlockedState();
        }

        private void rbLocked_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLocked.Checked) _currentState = new LockedState();
        }

        private void rbLowBattery_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLowBattery.Checked) _currentState = new LowBatteryState();
        }
    }

    // Паттерн State
    public interface IState
    {
        void Play(); void Stop(); void Pause(); void Repeat();
    }

    public class UnlockedState : IState
    {
        public void Play() => MessageBox.Show("Грає радіо...");
        public void Stop() => MessageBox.Show("Зупинено.");
        public void Pause() => MessageBox.Show("Пауза.");
        public void Repeat() => MessageBox.Show("Повтор включено.");
    }

    public class LockedState : IState
    {
        public void Play() => MessageBox.Show("ПОЯВА ЕКРАНУ РОЗБЛОКУВАННЯ");
        public void Stop() => MessageBox.Show("ПОЯВА ЕКРАНУ РОЗБЛОКУВАННЯ");
        public void Pause() => MessageBox.Show("ПОЯВА ЕКРАНУ РОЗБЛОКУВАННЯ");
        public void Repeat() => MessageBox.Show("ПОЯВА ЕКРАНУ РОЗБЛОКУВАННЯ");
    }

    public class LowBatteryState : IState
    {
        public void Play() => MessageBox.Show("ПОВІДОМЛЕННЯ ПРО ЗАРЯДКУ");
        public void Stop() => MessageBox.Show("ПОВІДОМЛЕННЯ ПРО ЗАРЯДКУ");
        public void Pause() => MessageBox.Show("ПОВІДОМЛЕННЯ ПРО ЗАРЯДКУ");
        public void Repeat() => MessageBox.Show("ПОВІДОМЛЕННЯ ПРО ЗАРЯДКУ");
    }
}
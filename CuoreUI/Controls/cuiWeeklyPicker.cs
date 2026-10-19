using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CuoreUI.Controls
{
    public partial class cuiWeeklyPicker : UserControl
    {
        private cuiButton[] _dayButtons;
        private List<DayOfWeek> _days = new List<DayOfWeek>();

        private Color _checkedBackground = Color.Empty;
        private Color _hoverBackground = Color.Empty;
        private Color _normalBackground = Color.Empty;
        private Color _pressedBackground = Color.Empty;
        private Color _checkedForeColor = Color.Empty;
        private Color _hoverForeColor = Color.Empty;
        private Color _normalForeColor = Color.Empty;
        private Color _pressedForeColor = Color.Empty;
        private Color _checkedImageTint = Color.Empty;
        private Color _hoverImageTint = Color.Empty;
        private Color _normalImageTint = Color.Empty;
        private Color _pressedImageTint = Color.Empty;

        [Category("Weekly Picker - Background")]
        public Color CheckedBackground { get { return _checkedBackground; } set { _checkedBackground = value; ApplyButtonStyles(); } }

        [Category("Weekly Picker - Background")]
        public Color HoverBackground { get { return _hoverBackground; } set { _hoverBackground = value; ApplyButtonStyles(); } }

        [Category("Weekly Picker - Background")]
        public Color NormalBackground { get { return _normalBackground; } set { _normalBackground = value; ApplyButtonStyles(); } }

        [Category("Weekly Picker - Background")]
        public Color PressedBackground { get { return _pressedBackground; } set { _pressedBackground = value; ApplyButtonStyles(); } }

        [Category("Weekly Picker - ForeColor")]
        public Color CheckedForeColor { get { return _checkedForeColor; } set { _checkedForeColor = value; ApplyButtonStyles(); } }

        [Category("Weekly Picker - ForeColor")]
        public Color HoverForeColor { get { return _hoverForeColor; } set { _hoverForeColor = value; ApplyButtonStyles(); } }

        [Category("Weekly Picker - ForeColor")]
        public Color NormalForeColor { get { return _normalForeColor; } set { _normalForeColor = value; ApplyButtonStyles(); } }

        [Category("Weekly Picker - ForeColor")]
        public Color PressedForeColor { get { return _pressedForeColor; } set { _pressedForeColor = value; ApplyButtonStyles(); } }

        [Category("Weekly Picker - Image Tint")]
        public Color CheckedImageTint { get { return _checkedImageTint; } set { _checkedImageTint = value; ApplyButtonStyles(); } }

        [Category("Weekly Picker - Image Tint")]
        public Color HoverImageTint { get { return _hoverImageTint; } set { _hoverImageTint = value; ApplyButtonStyles(); } }

        [Category("Weekly Picker - Image Tint")]
        public Color NormalImageTint { get { return _normalImageTint; } set { _normalImageTint = value; ApplyButtonStyles(); } }

        [Category("Weekly Picker - Image Tint")]
        public Color PressedImageTint { get { return _pressedImageTint; } set { _pressedImageTint = value; ApplyButtonStyles(); } }

        [Browsable(false)]
        public List<DayOfWeek> Days
        {
            get { return new List<DayOfWeek>(_days); }
            set
            {
                _days = value != null ? value.Distinct().ToList() : new List<DayOfWeek>();
                UpdateButtonChecks();
            }
        }

        public event EventHandler<DayChangedEventArgs> DayChanged;

        public cuiWeeklyPicker()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            _dayButtons = new cuiButton[]
            {
        sundayButton,
        mondayButton,
        tuesdayButton,
        wednesdayButton,
        thursdayButton,
        fridayButton,
        saturdayButton
            };

            for (int i = 0; i < _dayButtons.Length; i++)
            {
                DayOfWeek day = (DayOfWeek)i;
                var btn = _dayButtons[i];
                btn.Tag = day;
                btn.CheckButton = true;          // tetap perlu
                btn.Click -= DayButton_Click;
                btn.Click += DayButton_Click;
            }

            UpdateButtonChecks();
            ApplyButtonStyles();
        }

        private void DayButton_Click(object sender, EventArgs e)
        {
            cuiButton button = sender as cuiButton;
            if (button == null || !(button.Tag is DayOfWeek)) return;

            DayOfWeek day = (DayOfWeek)button.Tag;
            bool isChecked = !_days.Contains(day);

            if (isChecked)
                _days.Add(day);
            else
                _days.Remove(day);

            button.BeginInvoke(new Action(() =>
            {
                button.Checked = isChecked;
            }));

            EventHandler<DayChangedEventArgs> handler = DayChanged;
            if (handler != null)
                handler(this, new DayChangedEventArgs(day, isChecked, Days));
        }

        private void UpdateButtonChecks()
        {
            if (_dayButtons == null) return;

            foreach (cuiButton button in _dayButtons)
            {
                if (button == null || !(button.Tag is DayOfWeek)) continue;
                button.Checked = _days.Contains((DayOfWeek)button.Tag);
            }
        }

        private void ApplyButtonStyles()
        {
            if (_dayButtons == null) return;

            foreach (cuiButton button in _dayButtons)
            {
                if (button == null) continue;

                if (CheckedBackground != Color.Empty) button.CheckedBackground = CheckedBackground;
                if (HoverBackground != Color.Empty) button.HoverBackground = HoverBackground;
                if (NormalBackground != Color.Empty) button.NormalBackground = NormalBackground;
                if (PressedBackground != Color.Empty) button.PressedBackground = PressedBackground;

                if (CheckedForeColor != Color.Empty) button.CheckedForeColor = CheckedForeColor;
                if (HoverForeColor != Color.Empty) button.HoverForeColor = HoverForeColor;
                if (NormalForeColor != Color.Empty) button.NormalForeColor = NormalForeColor;
                if (PressedForeColor != Color.Empty) button.PressedForeColor = PressedForeColor;

                if (CheckedImageTint != Color.Empty) button.CheckedImageTint = CheckedImageTint;
                if (HoverImageTint != Color.Empty) button.HoverImageTint = HoverImageTint;
                if (NormalImageTint != Color.Empty) button.NormalImageTint = NormalImageTint;
                if (PressedImageTint != Color.Empty) button.PressedImageTint = PressedImageTint;
            }
        }
    }

    public class DayChangedEventArgs : EventArgs
    {
        public DayOfWeek Day { get; private set; }
        public bool Checked { get; private set; }
        public List<DayOfWeek> Days { get; private set; }

        public DayChangedEventArgs(DayOfWeek day, bool isChecked, List<DayOfWeek> days)
        {
            Day = day;
            Checked = isChecked;
            Days = days != null ? new List<DayOfWeek>(days) : new List<DayOfWeek>();
        }
    }
}
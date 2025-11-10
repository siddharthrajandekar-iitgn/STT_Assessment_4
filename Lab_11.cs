using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab_11
{
    public partial class Form1 : Form
    {
        // Define delegates for custom events
        public delegate void ColorChangedEventHandler(object sender, ColorEventArgs e);
        public delegate void TextChangedEventHandler(object sender, EventArgs e);

        // Define custom events
        public event ColorChangedEventHandler ColorChangedEvent;
        public event TextChangedEventHandler TextChangedEventCustom;

        public Form1()
        {
            InitializeComponent();

            // Step 4: Subscribe multiple methods to ColorChangedEvent
            ColorChangedEvent += UpdateLabelColor;
            ColorChangedEvent += ShowNotification;

            // Step 5: Subscribe one method to TextChangedEvent
            TextChangedEventCustom += UpdateLabelText;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0; // default selection
        }

        // Step 6: Raise the ColorChangedEvent when button is clicked
        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string selectedColor = comboBox1.SelectedItem.ToString();
                ColorEventArgs colorArgs = new ColorEventArgs(selectedColor);
                OnColorChanged(colorArgs); // raise event
            }
            else
            {
                MessageBox.Show("Please select a color first!");
            }
        }

        // Step 7: Raise the TextChangedEvent when button is clicked
        private void btnChangeText_Click(object sender, EventArgs e)
        {
            OnTextChanged(EventArgs.Empty);
        }

        // Step 8: Event invokers
        protected virtual void OnColorChanged(ColorEventArgs e)
        {
            ColorChangedEvent?.Invoke(this, e); // multicast call
        }

        protected virtual void OnTextChanged(EventArgs e)
        {
            TextChangedEventCustom?.Invoke(this, e);
        }

        // Step 9: Subscriber Methods
        private void UpdateLabelColor(object sender, ColorEventArgs e)
        {
            switch (e.ColorName)
            {
                case "Red":
                    label1.ForeColor = Color.Red;
                    break;
                case "Blue":
                    label1.ForeColor = Color.Blue;
                    break;
                case "Green":
                    label1.ForeColor = Color.Green;
                    break;
                default:
                    label1.ForeColor = Color.Black;
                    break;
            }
        }

        private void ShowNotification(object sender, ColorEventArgs e)
        {
            MessageBox.Show($"Color changed to: {e.ColorName}", "Notification");
        }

        private void UpdateLabelText(object sender, EventArgs e)
        {
            label1.Text = $"Updated: {DateTime.Now}";
        }

        // Unused event handlers from designer
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }

    // Define custom EventArgs for color
    public class ColorEventArgs : EventArgs
    {
        public string ColorName { get; }

        public ColorEventArgs(string colorName)
        {
            ColorName = colorName;
        }
    }
}

namespace SmartAttendanceSystem.Helpers;

public static class UiHelper
{
    public static readonly Color Primary = Color.FromArgb(41, 98, 255);
    public static readonly Color PrimaryDark = Color.FromArgb(25, 72, 200);
    public static readonly Color Background = Color.FromArgb(245, 247, 252);

    public static void StylePrimaryButton(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = Primary;
        btn.ForeColor = Color.White;
        btn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;
        btn.Height = 40;
    }

    public static void StyleSecondaryButton(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.BorderColor = Primary;
        btn.BackColor = Color.White;
        btn.ForeColor = Primary;
        btn.Font = new Font("Segoe UI", 10F);
        btn.Cursor = Cursors.Hand;
        btn.Height = 38;
    }

    public static Panel CreateHeader(string title, string subtitle)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Primary
        };
        panel.Controls.Add(new Label
        {
            Text = title,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 12)
        });
        panel.Controls.Add(new Label
        {
            Text = subtitle,
            ForeColor = Color.FromArgb(220, 230, 255),
            Font = new Font("Segoe UI", 9F),
            AutoSize = true,
            Location = new Point(22, 44)
        });
        return panel;
    }
}

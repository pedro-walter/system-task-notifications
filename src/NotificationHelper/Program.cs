using System;
using System.IO;
using System.Windows;
using System.Windows.Forms;
using Microsoft.Toolkit.Uwp.Notifications;
using NotificationShared;
using MessageBox = System.Windows.MessageBox;

namespace NotificationHelper;

class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        try
        {
            // Initialize logging - save in Logs subfolder next to executable
            var exeDir = AppDomain.CurrentDomain.BaseDirectory;
            var logDir = Path.Combine(exeDir, "Logs");
            Logger.Initialize(logDir);

            Logger.Info("NotificationHelper started");
            Logger.Info($"Args: {string.Join(" ", args)}");

            // Parse command line arguments
            var options = ParseArguments(args);

            if (options == null)
            {
                Logger.Error("Failed to parse arguments");
                return 1;
            }

            // Execute the requested mode
            return ExecuteMode(options);
        }
        catch (Exception ex)
        {
            Logger.Error("Unhandled exception in NotificationHelper", ex);
            return 1;
        }
    }

    static NotificationOptions? ParseArguments(string[] args)
    {
        var options = new NotificationOptions();

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i].ToLower())
            {
                case "--mode":
                    if (i + 1 < args.Length)
                        options.Mode = args[++i];
                    break;
                case "--title":
                    if (i + 1 < args.Length)
                        options.Title = args[++i];
                    break;
                case "--message":
                    if (i + 1 < args.Length)
                        options.Message = args[++i];
                    break;
                case "--buttons":
                    if (i + 1 < args.Length)
                        options.Buttons = args[++i];
                    break;
                case "--button1":
                    if (i + 1 < args.Length)
                        options.Button1Text = args[++i];
                    break;
                case "--button2":
                    if (i + 1 < args.Length)
                        options.Button2Text = args[++i];
                    break;
            }
        }

        return options;
    }

    static int ExecuteMode(NotificationOptions options)
    {
        Logger.Info($"Executing mode: {options.Mode}");

        try
        {
            return options.Mode?.ToLower() switch
            {
                "msgbox" => ShowMessageBox(options),
                "winforms" => ShowWinFormsDialog(options),
                "wpf" => ShowWpfWindow(options),
                "toast" => ShowToastNotification(options),
                _ => ShowMessageBox(options) // Default to message box
            };
        }
        catch (Exception ex)
        {
            Logger.Error($"Error executing mode {options.Mode}", ex);
            return 1;
        }
    }

    static int ShowMessageBox(NotificationOptions options)
    {
        Logger.Info("Showing MessageBox");

        var buttons = options.Buttons?.ToLower() switch
        {
            "okcancel" => System.Windows.Forms.MessageBoxButtons.OKCancel,
            "yesno" => System.Windows.Forms.MessageBoxButtons.YesNo,
            _ => System.Windows.Forms.MessageBoxButtons.OK
        };

        var result = System.Windows.Forms.MessageBox.Show(
            options.Message,
            options.Title,
            buttons,
            System.Windows.Forms.MessageBoxIcon.Information);

        Logger.Info($"MessageBox result: {result}");
        return (int)result;
    }

    static int ShowWinFormsDialog(NotificationOptions options)
    {
        Logger.Info("Showing WinForms dialog");

        var form = new Form
        {
            Text = options.Title,
            Width = 400,
            Height = 200,
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var label = new Label
        {
            Text = options.Message,
            AutoSize = false,
            Width = 360,
            Height = 80,
            Left = 20,
            Top = 20,
            TextAlign = ContentAlignment.MiddleLeft
        };

        form.Controls.Add(label);

        // Determine button configuration
        bool hasTwoButtons = !string.IsNullOrEmpty(options.Button2Text) ||
                             (options.Buttons?.ToLower() is "okcancel" or "yesno");

        if (hasTwoButtons)
        {
            // Get button texts
            string button1 = options.Button1Text ?? (options.Buttons?.ToLower() == "yesno" ? "Yes" : "OK");
            string button2 = options.Button2Text ?? (options.Buttons?.ToLower() == "yesno" ? "No" : "Cancel");

            var button1Control = new Button
            {
                Text = button1,
                DialogResult = DialogResult.OK,
                Left = 190,
                Top = 120,
                Width = 100
            };

            var button2Control = new Button
            {
                Text = button2,
                DialogResult = DialogResult.Cancel,
                Left = 300,
                Top = 120,
                Width = 100
            };

            form.Controls.Add(button1Control);
            form.Controls.Add(button2Control);
            form.AcceptButton = button1Control;
            form.CancelButton = button2Control;
        }
        else
        {
            // Single button
            string buttonText = options.Button1Text ?? "OK";
            var okButton = new Button
            {
                Text = buttonText,
                DialogResult = DialogResult.OK,
                Left = 150,
                Top = 120,
                Width = 100
            };

            form.Controls.Add(okButton);
            form.AcceptButton = okButton;
        }

        var result = form.ShowDialog();
        Logger.Info($"WinForms result: {result}");
        return (int)result;
    }

    static int ShowWpfWindow(NotificationOptions options)
    {
        Logger.Info("Showing WPF window");

        var app = new System.Windows.Application();
        var window = new Window
        {
            Title = options.Title,
            Width = 450,
            MinHeight = 180,
            MaxHeight = 600,
            SizeToContent = SizeToContent.Height,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ResizeMode = ResizeMode.NoResize
        };

        var stackPanel = new System.Windows.Controls.StackPanel
        {
            Margin = new Thickness(20, 20, 20, 30)  // Extra bottom margin for buttons
        };

        var textBlock = new System.Windows.Controls.TextBlock
        {
            Text = options.Message,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 20),
            MaxWidth = 410  // Width minus margins
        };

        stackPanel.Children.Add(textBlock);

        // Determine button configuration
        bool hasTwoButtons = !string.IsNullOrEmpty(options.Button2Text) ||
                             (options.Buttons?.ToLower() is "okcancel" or "yesno");

        int dialogResult = 0;

        if (hasTwoButtons)
        {
            // Get button texts
            string button1 = options.Button1Text ?? (options.Buttons?.ToLower() == "yesno" ? "Yes" : "OK");
            string button2 = options.Button2Text ?? (options.Buttons?.ToLower() == "yesno" ? "No" : "Cancel");

            var buttonPanel = new System.Windows.Controls.StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                Margin = new Thickness(0, 10, 0, 0)  // Top margin for button panel
            };

            var button1Control = new System.Windows.Controls.Button
            {
                Content = button1,
                Width = 100,
                Height = 30,
                Margin = new Thickness(0, 0, 10, 0)
            };

            var button2Control = new System.Windows.Controls.Button
            {
                Content = button2,
                Width = 100,
                Height = 30
            };

            button1Control.Click += (s, e) =>
            {
                dialogResult = 1;  // OK/Yes
                window.Close();
            };

            button2Control.Click += (s, e) =>
            {
                dialogResult = 2;  // Cancel/No
                window.Close();
            };

            buttonPanel.Children.Add(button1Control);
            buttonPanel.Children.Add(button2Control);
            stackPanel.Children.Add(buttonPanel);
        }
        else
        {
            // Single button
            string buttonText = options.Button1Text ?? "OK";
            var button = new System.Windows.Controls.Button
            {
                Content = buttonText,
                Width = 100,
                Height = 30,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                Margin = new Thickness(0, 10, 0, 0)  // Top margin for button
            };

            button.Click += (s, e) =>
            {
                dialogResult = 1;  // OK
                window.Close();
            };

            stackPanel.Children.Add(button);
        }

        window.Content = stackPanel;

        app.Run(window);
        Logger.Info($"WPF window closed with result: {dialogResult}");
        return dialogResult;
    }

    static int ShowToastNotification(NotificationOptions options)
    {
        Logger.Info("Showing Toast notification");

        var toastContent = new ToastContentBuilder()
            .AddText(options.Title)
            .AddText(options.Message);

        // Determine button configuration
        bool hasTwoButtons = !string.IsNullOrEmpty(options.Button2Text) ||
                             (options.Buttons?.ToLower() is "okcancel" or "yesno");

        if (hasTwoButtons)
        {
            // Get button texts
            string button1 = options.Button1Text ?? (options.Buttons?.ToLower() == "yesno" ? "Yes" : "OK");
            string button2 = options.Button2Text ?? (options.Buttons?.ToLower() == "yesno" ? "No" : "Cancel");

            toastContent.AddButton(new ToastButton()
                .SetContent(button1)
                .AddArgument("action", "button1"));
            toastContent.AddButton(new ToastButton()
                .SetContent(button2)
                .AddArgument("action", "button2"));
        }
        else if (!string.IsNullOrEmpty(options.Button1Text))
        {
            // Single custom button
            toastContent.AddButton(new ToastButton()
                .SetContent(options.Button1Text)
                .AddArgument("action", "button1"));
        }

        toastContent.Show();
        Logger.Success("Toast notification displayed");

        // Keep the process alive briefly so the toast can be displayed
        System.Threading.Thread.Sleep(1000);

        return 0;
    }
}

class NotificationOptions
{
    public string Mode { get; set; } = "msgbox";
    public string Title { get; set; } = "Notification";
    public string Message { get; set; } = "Message";
    public string? Buttons { get; set; }
    public string? Button1Text { get; set; }
    public string? Button2Text { get; set; }
}

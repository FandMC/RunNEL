/*
<RunNEL>
Copyright (C) <2025>  <RunNEL>

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.
*/
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using RunNEL.Component;

using Windows.UI;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage.Pickers;
using Serilog;

namespace RunNEL.Page
{
    public sealed partial class HomePage : Microsoft.UI.Xaml.Controls.Page
    {
        public static string PageTitle => "概括";

        private static readonly Dictionary<char, Color> McColors = new()
        {
            { '0', Color.FromArgb(255, 0, 0, 0) },
            { '1', Color.FromArgb(255, 0, 0, 170) },
            { '2', Color.FromArgb(255, 0, 170, 0) },
            { '3', Color.FromArgb(255, 0, 170, 170) },
            { '4', Color.FromArgb(255, 170, 0, 0) },
            { '5', Color.FromArgb(255, 170, 0, 170) },
            { '6', Color.FromArgb(255, 255, 170, 0) }, 
            { '7', Color.FromArgb(255, 170, 170, 170) },
            { '8', Color.FromArgb(255, 85, 85, 85) }, 
            { '9', Color.FromArgb(255, 85, 85, 255) }, 
            { 'a', Color.FromArgb(255, 85, 255, 85) }, 
            { 'b', Color.FromArgb(255, 85, 255, 255) },
            { 'c', Color.FromArgb(255, 255, 85, 85) },
            { 'd', Color.FromArgb(255, 255, 85, 255) }, 
            { 'e', Color.FromArgb(255, 255, 255, 85) }, 
            { 'f', Color.FromArgb(255, 255, 255, 255) },
        };

        public HomePage()
        {
            InitializeComponent();
            Loaded += HomePage_Loaded;
        }

        private void HomePage_Loaded(object sender, RoutedEventArgs e)
        {
            UsernameText.Text = "Guest";
            UserIdText.Text = "开源版本";
            CreatedAtText.Text = "N/A";
            LastLoginText.Text = "N/A";
        }

        private static string FormatDateTime(DateTime? dt)
        {
            if (dt == null) return "从未";
            return dt.Value.ToLocalTime().ToString("yyyy/MM/dd HH:mm");
        }

        private static void ApplyMinecraftText(TextBlock textBlock, string text)
        {
            textBlock.Inlines.Clear();
            if (string.IsNullOrEmpty(text))
            {
                textBlock.Inlines.Add(new Run { Text = "普通用户" });
                return;
            }

            var currentColor = Color.FromArgb(255, 170, 170, 170); // 默认灰色
            var isBold = false;
            var isItalic = false;
            var currentText = string.Empty;

            void PushText()
            {
                if (string.IsNullOrEmpty(currentText)) return;
                var run = new Run
                {
                    Text = currentText,
                    Foreground = new SolidColorBrush(currentColor),
                    FontWeight = isBold ? FontWeights.Bold : FontWeights.Normal,
                    FontStyle = isItalic ? Windows.UI.Text.FontStyle.Italic : Windows.UI.Text.FontStyle.Normal
                };
                textBlock.Inlines.Add(run);
                currentText = string.Empty;
            }

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '§' && i + 1 < text.Length)
                {
                    var code = char.ToLower(text[i + 1]);
                    PushText();

                    if (McColors.TryGetValue(code, out var color))
                    {
                        currentColor = color;
                    }
                    else if (code == 'l')
                    {
                        isBold = true;
                    }
                    else if (code == 'o')
                    {
                        isItalic = true;
                    }
                    else if (code == 'r')
                    {
                        currentColor = Color.FromArgb(255, 170, 170, 170);
                        isBold = false;
                        isItalic = false;
                    }
                    i++;
                }
                else
                {
                    currentText += text[i];
                }
            }
            PushText();

            if (textBlock.Inlines.Count == 0)
            {
                textBlock.Inlines.Add(new Run { Text = "普通用户" });
            }
        }

        private void WebKeyButton_Click(object sender, RoutedEventArgs e)
        {
            NotificationHost.ShowGlobal("登录系统已移除", ToastLevel.Warning);
        }

        private void AvatarButton_Click(object sender, RoutedEventArgs e)
        {
            NotificationHost.ShowGlobal("登录系统已移除", ToastLevel.Warning);
        }

        private void LoadAvatarFromBase64(string base64)
        {
            try
            {
                var bytes = Convert.FromBase64String(base64);
                using var ms = new MemoryStream(bytes);
                var bitmap = new BitmapImage
                {
                    DecodePixelWidth = 112,
                    DecodePixelHeight = 112
                };
                bitmap.SetSource(ms.AsRandomAccessStream());
                AvatarImage.Source = bitmap;
                AvatarImageBorder.Visibility = Visibility.Visible;
                AvatarBorder.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "加载头像失败");
            }
        }

        private async System.Threading.Tasks.Task ShowWebKeyDialogAsync(string key)
        {
            var keyBox = new TextBox
            {
                Text = key,
                IsReadOnly = true,
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            var copyButton = new Button
            {
                Content = "复制密钥",
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 12, 0, 0)
            };
            copyButton.Click += (s, e) =>
            {
                var dp = new DataPackage();
                dp.SetText(key);
                Clipboard.SetContent(dp);
                NotificationHost.ShowGlobal("密钥已复制", ToastLevel.Success);
            };

            var content = new StackPanel
            {
                Children =
                {
                    keyBox,
                    copyButton,
                    new TextBlock
                    {
                        Text = "该密钥 5 分钟后失效，仅可使用一次",
                        FontSize = 12,
                        Foreground = new SolidColorBrush(Colors.Gray),
                        HorizontalAlignment = HorizontalAlignment.Center,
                        Margin = new Thickness(0, 8, 0, 0)
                    }
                }
            };

            var dialog = new ThemedContentDialog
            {
                XamlRoot = this.XamlRoot,
                Title = "网页登录密钥",
                Content = content,
                CloseButtonText = "关闭"
            };

            await dialog.ShowAsync();
        }
    }
}

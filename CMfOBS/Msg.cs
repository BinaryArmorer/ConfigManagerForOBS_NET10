using CMfOBS.Resources;
using System;
using System.Windows;

namespace CMfOBS
{
    public static class Msg
    {
        public static void Info(string message)
        {
            MessageBox.Show(message, Strings.MsgTitleInfo, MessageBoxButton.OK, MessageBoxImage.Information);
        }
        public static void Error(string message, Exception ?ex = null)
        {
            MessageBox.Show(message + "\n" + ex, Strings.MsgTitleError, MessageBoxButton.OK, MessageBoxImage.Error);
        }
        public static void Warning(string message)
        {
             MessageBox.Show(message, Strings.MsgTitleWarning, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        public static MessageBoxResult Question(string message)
        { 
             return MessageBox.Show(message, Strings.MsgTitleConfirm, MessageBoxButton.YesNo, MessageBoxImage.Question);
        }
    }
}
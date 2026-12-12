using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using CMfOBS.Resources;
using Microsoft.Win32;

namespace CMfOBS
{
    public partial class MainWindow : Window
    {
        private string obsConfigPath = AppSettingsControl.Load().OBSconfigDir;
        private string cmfConfigsPath = AppSettingsControl.Load().CMFconfigsDir;

        public MainWindow()
        {
            InitializeComponent();
            DirControl.CreateEmptyDir(cmfConfigsPath);
            DirControl.CreateEmptyDir(obsConfigPath);
            setupWatcher();
            UpdateListBox();
        }

        //private void setupWatcher()
        //{
        //    //Обновление списка при изменении состояния директории ConfigsFolderPath
        //    var watcher = new FileSystemWatcher(cmfConfigsPath);
        //    watcher.NotifyFilter = NotifyFilters.DirectoryName;
        //    watcher.EnableRaisingEvents = true;
        //    watcher.Created += (s, e) => Dispatcher.Invoke(UpdateListBox);
        //    watcher.Deleted += (s, e) => Dispatcher.Invoke(UpdateListBox);
        //    watcher.Renamed += (s, e) => Dispatcher.Invoke(UpdateListBox);
        //}

        private FileSystemWatcher ?_watcher;

        private void setupWatcher()
        {
            // Останавливаем и освобождаем старый
            if (_watcher != null)
            {
                _watcher.EnableRaisingEvents = false;
                _watcher.Created -= OnFsChanged;
                _watcher.Deleted -= OnFsChanged;
                _watcher.Renamed -= OnFsChanged;
                _watcher.Dispose();
                _watcher = null;
            }

            _watcher = new FileSystemWatcher(cmfConfigsPath)
            {
                NotifyFilter = NotifyFilters.DirectoryName
            };
            _watcher.Created += OnFsChanged;
            _watcher.Deleted += OnFsChanged;
            _watcher.Renamed += OnFsChanged;
            _watcher.EnableRaisingEvents = true;
        }
        private void OnFsChanged(object s, FileSystemEventArgs e) => Dispatcher.Invoke(UpdateListBox);

        private void UpdateListBox()
        {
            listBoxConfigs.Items.Clear();

            foreach (string folder in Directory.GetDirectories(cmfConfigsPath))
            {
                listBoxConfigs.Items.Add(System.IO.Path.GetFileName(folder));
            }
        }

        private void ReloadPaths()
        {
            obsConfigPath = AppSettingsControl.Load().OBSconfigDir;
            cmfConfigsPath = AppSettingsControl.Load().CMFconfigsDir;

            DirControl.CreateEmptyDir(cmfConfigsPath);
            
            setupWatcher();

            UpdateListBox();
        }

        private bool CheckValidConfigName()
        {
            string configName = textBoxConfigName.Text;
            int counterInvalidName = 0;

            if (string.IsNullOrWhiteSpace(configName)) // Проверяем, что строка не пустая и не состоит только из пробелов
            {
                Msg.Warning(Strings.MsgConfigNameEmpty);
                counterInvalidName++;
            }
            else if (configName.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0) // Возвращает индекс запрещённого символа (от 0 и выше), либо -1, если таких символов нет
            {
                Msg.Warning(Strings.MsgConfigNameInvalidChars);
                counterInvalidName++;
            }
            else if (configName.Length > 100) //Название не может быть длиннее 100 символов
            {
                Msg.Warning(Strings.MsgConfigNameTooLong);
                counterInvalidName++;
            }

            if (counterInvalidName == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void btCreateConfig_Click(object sender, RoutedEventArgs e)
        {
            if (CheckValidConfigName() == true)
            {
                foreach (string conf in listBoxConfigs.Items)
                {
                    if (textBoxConfigName.Text == conf)
                    {
                        MessageBoxResult result = Msg.Question(Strings.MsgConfigAlreadyExistOverwrite);

                        if (result == MessageBoxResult.Yes)
                        {
                            try
                            {
                                DirControl.RecursiveDelDir(conf);
                            }
                            catch (Exception ex)
                            {
                                Msg.Error(Strings.MsgConfigDeleteError, ex);
                                return;
                            }
                        }
                        else if (result == MessageBoxResult.No)
                        {
                            return;
                        }
                    }
                }

                try
                {
                    DirControl.RecursiveCopyDir(obsConfigPath, System.IO.Path.Combine(cmfConfigsPath, textBoxConfigName.Text));
                    Msg.Info(Strings.MsgConfigCreated);
                }
                catch (Exception ex)
                {
                    Msg.Error(Strings.MsgConfigCreateError, ex);
                }
            }

            UpdateListBox();
        }

        private void btCloneConfig_Click(object sender, RoutedEventArgs e)
        {
            if (CheckValidConfigName() == true)
            {
                if (listBoxConfigs.SelectedItem == null)
                {
                    Msg.Warning(Strings.MsgSelectConfigToClone);
                    return;
                }

                foreach (string conf in listBoxConfigs.Items)
                {
                    if (textBoxConfigName.Text == conf)
                    {
                        Msg.Warning(Strings.MsgConfigAlreadyExists);
                        return;
                    }
                }

                try
                {
                    DirControl.RecursiveCopyDir(System.IO.Path.Combine(cmfConfigsPath, listBoxConfigs.SelectedItem.ToString()!), System.IO.Path.Combine(cmfConfigsPath, textBoxConfigName.Text)); // В данном случае сыграл переход с .NET Framework 4.8 на .NET 10, поэтому ошибка с возможным null заглушенна ! знаком, проверка происходит в условиях выше
                    Msg.Info(Strings.MsgConfigCloned);
                }
                catch (Exception ex)
                {
                    Msg.Error(Strings.MsgConfigCloneError, ex);
                }
            }

            UpdateListBox();
        }

        private void btDeleteConfig_Click(object sender, RoutedEventArgs e)
        {
            if (listBoxConfigs.SelectedItem == null)
            {
                Msg.Warning(Strings.MsgSelectConfigToDelete);
                return;
            }

            MessageBoxResult result = Msg.Question(Strings.MsgConfigDeleteConfirm + " \"" + listBoxConfigs.SelectedItem.ToString() + "\" ?");

            if (result == MessageBoxResult.Yes)
            {
                try
                { 
                    DirControl.RecursiveDelDir(System.IO.Path.Combine(cmfConfigsPath, listBoxConfigs.SelectedItem.ToString()!)); // В данном случае сыграл переход с .NET Framework 4.8 на .NET 10, поэтому ошибка с возможным null заглушенна ! знаком, проверка происходит в условиях выше
                    Msg.Info(Strings.MsgConfigDeleted);
                }
                catch (Exception ex)
                {
                    Msg.Error(Strings.MsgConfigDeleteError, ex);
                }
            }

            UpdateListBox();
        }

        private void btApplyConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (listBoxConfigs.SelectedItem == null)
                {
                    Msg.Warning(Strings.MsgSelectConfigToApply);
                    return;
                }

                DirControl.RecursiveDelDir(obsConfigPath);
                DirControl.RecursiveCopyDir(System.IO.Path.Combine(cmfConfigsPath, listBoxConfigs.SelectedItem.ToString()!), obsConfigPath); // В данном случае сыграл переход с .NET Framework 4.8 на .NET 10, поэтому ошибка с возможным null заглушенна ! знаком, проверка происходит в условиях выше

                Msg.Info(Strings.MsgConfigApplied);
            }
            catch (Exception ex)
            {
                Msg.Error(Strings.MsgConfigApplyError, ex);
            }
        }

        private void btOpenConfigsFolder_Click(object sender, RoutedEventArgs e)
        {
            DirControl.OpenDir(cmfConfigsPath);
        }
        private void btOpenOBSconfig_Click(object sender, RoutedEventArgs e)
        {
            DirControl.OpenDir(obsConfigPath);
        }
        private void btSpecifyOBSconfigFolder_Click(object sender, RoutedEventArgs e)
        {
            AppSettingsControl.Save(DirControl.SelectDir(Strings.selectDirObsConfig), AppSettingsControl.Load().CMFconfigsDir);

            ReloadPaths();
        }
        private void btSpecifySaveFolderForConfigs_Click(object sender, RoutedEventArgs e)
        {
            AppSettingsControl.Save(AppSettingsControl.Load().OBSconfigDir, DirControl.SelectDir(Strings.selectDirCmfConfigs));

            ReloadPaths();
        }

        private void listBoxConfigs_SelectionChanged(object sender, SelectionChangedEventArgs e) //Удобства наименовния
        {
            if (listBoxConfigs.SelectedItem != null)
            {
                textBoxConfigName.Text = listBoxConfigs.SelectedItem.ToString();
            }
        }
        private void btClearTextBoxConfigName_Click(object sender, RoutedEventArgs e) //Удобства наименовния
        {
            textBoxConfigName.Text = "";
        }

    }
}
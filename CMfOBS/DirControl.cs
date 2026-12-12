using CMfOBS.Resources;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMfOBS
{
    public static class DirControl
    {
        public static void RecursiveCopyDir(string source, string destination) // Рекурсивное копирование папки
        {
            Directory.CreateDirectory(destination);

            foreach (string file in Directory.GetFiles(source))
            {
                File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), true);
            }

            foreach (string dir in Directory.GetDirectories(source))
            {
                RecursiveCopyDir(dir, Path.Combine(destination, Path.GetFileName(dir)));
            }
        }

        public static void RecursiveDelDir(string targetForDelete) // Рекурсивное удаление папки
        {
            if (Directory.Exists(targetForDelete))
            {
                Directory.Delete(targetForDelete, true);
            }
        }

        public static void CreateEmptyDir(string path)
        {
            if (Directory.Exists(path) == false)
            {
                Directory.CreateDirectory(path);
            }
        }

        public static void OpenDir(string targetForOpen) // Рекурсивное удаление папки
        {
            if (Directory.Exists(targetForOpen))
            {
                Process.Start("explorer.exe", targetForOpen);
            }
            else
            {
                Directory.CreateDirectory(targetForOpen);
                Process.Start("explorer.exe", targetForOpen);
            }
        }

        public static string SelectDir(string title, string? endFolder = null)
        {
            if (endFolder == null)
            {
                return selectFolder();
            }
            else
            {
                return Path.Combine(selectFolder(), endFolder);
            }

            string selectFolder()
            {
                OpenFolderDialog dialog = new()
                {
                    Multiselect = false,
                    Title = title
                };

                dialog.ShowDialog();

                return dialog.FolderName;
            }
        }
    }
}

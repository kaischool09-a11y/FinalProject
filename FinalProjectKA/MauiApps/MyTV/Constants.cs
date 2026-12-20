using System;
using System.IO;
using Microsoft.Maui.Storage;
using SQLite;

namespace MyTV
{
    public class Constants
    {
        public const string DatabaseFilename = "MyTv.db3";

        public const SQLiteOpenFlags Flags =
            SQLiteOpenFlags.ReadWrite |
            SQLiteOpenFlags.Create |
            SQLiteOpenFlags.SharedCache;

        public static string DatabasePath =>
            Path.Combine(
                FileSystem.AppDataDirectory,
                DatabaseFilename);
    }
}
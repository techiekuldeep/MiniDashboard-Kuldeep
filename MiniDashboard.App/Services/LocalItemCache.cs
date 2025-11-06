using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using MiniDashboard.App.ViewModels;

namespace MiniDashboard.App.Services
{
    public class LocalItemCache
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public LocalItemCache(string? appFolderName = null)
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                string.IsNullOrWhiteSpace(appFolderName) ? "MiniDashboard" : appFolderName
            );
            Directory.CreateDirectory(folder);
            _filePath = Path.Combine(folder, "items.json");
        }

        public async Task SaveAsync(IEnumerable<ItemViewModel> items)
        {
            try
            {
                using var fs = File.Create(_filePath);
                await JsonSerializer.SerializeAsync(fs, items, _jsonOptions).ConfigureAwait(false);
                await fs.FlushAsync().ConfigureAwait(false);
            }
            catch
            {
                // cache best-effort: swallow errors to avoid breaking UI flows
            }
        }

        public async Task<List<ItemViewModel>?> LoadAsync()
        {
            try
            {
                if (!File.Exists(_filePath)) return null;
                using var fs = File.OpenRead(_filePath);
                var result = await JsonSerializer.DeserializeAsync<List<ItemViewModel>>(fs, _jsonOptions).ConfigureAwait(false);
                return result;
            }
            catch
            {
                return null;
            }
        }
    }
}
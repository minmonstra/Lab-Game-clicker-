using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using System.Text.Json.Serialization;

namespace Lab_2
{
    public class PlayerSaver : ISaveList<CPlayer>
    {
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions { WriteIndented = true };

        public CPlayer Load(string path)
        {
            CPlayer player = new CPlayer();
            if (!File.Exists(path))
                return player;

            PlayerData data = JsonSerializer.Deserialize<PlayerData>(File.ReadAllText(path), _options);
            if (data != null)
                player.Restore(data);
            return player;
        }

        public void Save(CPlayer player, string path)
        {
            File.WriteAllText(path, JsonSerializer.Serialize(player.GetData(), _options));
        }
    }

}

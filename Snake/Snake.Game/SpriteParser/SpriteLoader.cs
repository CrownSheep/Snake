using System.IO;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;

namespace Snake.SpriteParser;

public static class SpriteLoader
{
    public static SpriteConfig LoadConfig(string path)
    {
        string json;
        using (var stream = TitleContainer.OpenStream(path))
        using (var reader = new StreamReader(stream))
        {
            json = reader.ReadToEnd();
        }

        return JsonConvert.DeserializeObject<SpriteConfig>(json);
    }
}
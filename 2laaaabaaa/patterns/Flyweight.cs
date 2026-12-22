using System.Collections.Generic;

namespace _2laaaabaaa.patterns
{
    public class CharacterStyle
    {
        public string Font { get; }
        public string Color { get; }
        public CharacterStyle(string font, string color) { Font = font; Color = color; }
    }

    public class CharacterFactory
    {
        private readonly Dictionary<string, CharacterStyle> _pool = new Dictionary<string, CharacterStyle>();

        public CharacterStyle GetStyle(string font, string color)
        {
            string key = $"{font}_{color}";
            if (!_pool.ContainsKey(key)) _pool[key] = new CharacterStyle(font, color);
            return _pool[key];
        }

        public IEnumerable<string> GetPoolKeys() => _pool.Keys; // <--- ДОБАВЛЕНО
        public int PoolSize => _pool.Count;
    }
}
using System.Drawing;
using System.Threading.Tasks;
using System.IO;

namespace _2laaaabaaa.patterns
{
    public interface IImage
    {
        Task<Image> DisplayAsync();
    }

    public class RealImage : IImage
    {
        private readonly string _filename;
        public RealImage(string filename) => _filename = filename;

        public async Task<Image> DisplayAsync()
        {
            await Task.Delay(2000); // Имитация тяжелой загрузки

            using (var stream = new FileStream(_filename, FileMode.Open, FileAccess.Read))
            {
                return Image.FromStream(stream);
            }
        }
    }

    public class ImageProxy : IImage
    {
        private readonly string _filename;
        private Image _cachedImage;

        public ImageProxy(string filename) => _filename = filename;

        public async Task<Image> DisplayAsync()
        {
            if (_cachedImage == null)
            {
                var realImage = new RealImage(_filename);
                _cachedImage = await realImage.DisplayAsync();
            }
            return _cachedImage;
        }
    }
}
using YoutubeDLSharp;

class Program
{
    static async Task Main(string[] args)
    {
        var ytdl = new YoutubeDL
        {
            YoutubeDLPath = $"YOUR_PATH",
            OutputFolder = "Downloads",
            OutputFileTemplate = "%(title)s.%(ext)s",
            FFmpegPath = $"YOUR_PATH"
        };

        //format string for 4k video
        var format = "bestvideo[height=2160]+bestaudio/best[height=2160]";
        var videoUrl = $"YOUR_URL";

        var result = await ytdl.RunVideoDownload(videoUrl, format);

        if (result.Success)
        {
            Console.WriteLine("Video was downloaded");
            Console.WriteLine($"{result.Data}");
        }
        else
        {
            Console.WriteLine("Download failed");
            Console.WriteLine(result.ErrorOutput);
        }
    }
}

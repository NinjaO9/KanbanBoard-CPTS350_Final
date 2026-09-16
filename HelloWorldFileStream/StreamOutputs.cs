using System.Text;

namespace HelloWorldFileStream;

/// <summary>
///  Collection on save functions for streams
/// </summary>
public class StreamOutputs
{
    /// <summary>
    /// Writing content to the file specified via filename
    /// </summary>
    /// <param name="content">content of stream</param>
    /// <param name="filename">filename to write into</param>
    /// <returns></returns>
    public static int Save(string content, string filename)
    {
        var res = 0;
        try
        {
            var fs = new FileStream(filename, FileMode.Create, FileAccess.Write);
            res = Save(fs, content);
            fs.Dispose();
            fs = null;
        }
        catch (System.IO.DirectoryNotFoundException)
        {
            Console.WriteLine("Directory not found:");
            res = 1;
        }
        catch (System.IO.FileLoadException)
        {
            Console.WriteLine("File could not be loaded:");
            res = 1;
        }
        catch (System.IO.IOException)
        {
            Console.WriteLine("Invalid directory name:");
            res = 1;
        }
        return res;
    }

    /// <summary>
    /// Saves content into a memory stream
    /// </summary>
    /// <param name="content">content to store into memory</param>
    /// <returns></returns>
    public static int Save(string content)
    {
        var s = new MemoryStream();
        Save(s, content);
        return 0;
    }

    private static int Save(Stream stream, string content)
    {
        if (!stream.CanWrite) return 1;

        byte[] buffer = Encoding.UTF8.GetBytes(content);
        stream.Write(buffer);
        return 0;
    }
}
using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Collections.Generic;
#nullable enable
namespace SSPIW;

public class SSPIW
{
  public static byte OutputMode = (byte)OutputType.None;
  public static List<byte> last_errors_code = new List<byte> { };
  
  public static T Load<T>(string path, string file_name)
  {
    try
    {
      string path2 = file_name.Trim();
      string tocnodir = Path.Combine(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path), path2);
      if (File.Exists(tocnodir))
        return JsonSerializer.Deserialize<T>(File.ReadAllText(tocnodir), (JsonSerializerOptions) null);
      Console.ForegroundColor = ConsoleColor.DarkRed;
      Console.WriteLine("SSPIW: Не найден файл!");
      Console.ResetColor();
      return default (T);
    }
    catch
    {
      Console.ForegroundColor = ConsoleColor.DarkRed;
      Console.WriteLine("SSPIW: Фатальная ошибка!");
      Console.ResetColor();
      return default (T);
    }
  }
  public static void Save(string file_name, object file_data, string path)
  {
    try
    {
      string normaldir;
      string directory;
      
      file_name = file_name.Trim();
      
      if (string.IsNullOrWhiteSpace(path)) { directory = AppDomain.CurrentDomain.BaseDirectory; }
      else
      {
        directory = path; 
      }
      
      string directoryPath = Path.GetDirectoryName(path);
      
      if (string.IsNullOrWhiteSpace(path))
      {
        normaldir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, file_name);
      }
      else
      {
        normaldir = Path.Combine(path, file_name);
      }
      
      try
      {
        JsonSerializerOptions serializerOptions = new JsonSerializerOptions()
        {
          Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
          WriteIndented = true
        };
        
        
        
        Directory.CreateDirectory(directory);
        string contents = JsonSerializer.Serialize<object>(file_data, serializerOptions);
        File.WriteAllText(normaldir, contents);
        
      }
      catch
      {
        switch (OutputMode)
        {
          case (byte)OutputType.ConsoleAndList:
          {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("SSPIW: Ошибка передачи данных!");
            Console.ResetColor();
            last_errors_code.Insert(0, 2);
            break;
          }
          case (byte)OutputType.List:
          {
            last_errors_code.Insert(0, 2);
            break;
          }
          case (byte)OutputType.None:
          {
            break;
          }
        }
        
      }
    }
    catch
    {
      switch (OutputMode)
      {
        case (byte)OutputType.ConsoleAndList:
        {
          Console.ForegroundColor = ConsoleColor.DarkRed;
          Console.WriteLine("SSPIW: Ошибка передачи данных!");
          Console.ResetColor();
          last_errors_code.Insert(0, 2);
          break;
        }
        case (byte)OutputType.List:
        {
          last_errors_code.Insert(0, 2);
          break;
        }
        case (byte)OutputType.None:
        {
          break;
        }
      }


    }

  
    
  }
  /// <summary>
  /// Задаёт в OutputMode
  /// </summary>
  public enum OutputType : byte
  {
    None = 0,
    List = 1,
    ConsoleAndList = 2,
  }
  
}

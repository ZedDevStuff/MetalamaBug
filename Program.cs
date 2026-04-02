using XenoAtom.Logging;
using XenoAtom.Logging.Writers;

namespace MetalamaBug;

public partial class Program
{
    public static Logger Logger { get; internal set; }
    [LogFormatter("[{Timestamp:yyyy-MM-dd HH:mm:ss}] [{Level}] [{LoggerName}]{? [{EventId}]?} {Text}{? | {Exception}?}")]
    public static partial LogFormatter MyLogFormatter { get; }
    static void Main(string[] args)
    {
        LogManager.Initialize(new()
        {
            RootLogger =
            {
                MinimumLevel = LogLevel.Info,
                Writers =
                {
                    new StreamLogWriter(Console.OpenStandardOutput())
                    {
                        Formatter = MyLogFormatter with
                        {
                            LevelFormat = LogLevelFormat.Long,
                        }
                    }
                }
            }
        });
        Logger = LogManager.GetLogger("Program");
        SayHello();
    }

    [XenoLogAspect]
    static void SayHello()
    {
        Logger.Info("Hello, World!");
    }
}

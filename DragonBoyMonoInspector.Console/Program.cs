using DragonBoyMonoInspector.Console;
using MonoInspector;
using System.Diagnostics;

System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("vi-VN");

if (args.Length == 0)
{
    Console.WriteLine("Error: No command line arguments provided. Please specify the process to start.");
    return;
}
var proc = Process.Start(args[0]);
if (proc == null)
{
    Console.WriteLine($"Error: Failed to start process '{args[0]}'.");
    return;
}

var inspector = new Inspector(proc);

var isMonoModuleLoaded = await inspector.IsMonoModuleLoaded();

if (isMonoModuleLoaded)
{
    using var cts = new CancellationTokenSource();
    var token = cts.Token;

    var game = new Game(inspector);
    Console.WriteLine("Press 'q' to exit the loop.");
    var loopTask = Task.Run(async () =>
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                if (game.ServerScreenInGameCanvas == IntPtr.Zero)
                {
                    Console.WriteLine("Waiting for GameCanvas.serverScreen to be initialized...");
                    await Task.Delay(100, token);
                    continue;
                }
                if (game.Login_NewFunction == IntPtr.Zero)
                {
                    Console.WriteLine("Waiting for GameCanvas.serverScreen.Login_New to be initialized...");
                    await Task.Delay(100, token);
                    continue;
                }

                Console.Clear();
                Console.WriteLine("Waiting for 5 seconds...");
                await Task.Delay(5000, token);

                Console.WriteLine($"Invoked Login_New 0x{game.Login_NewFunction:X} on GameCanvas.serverScreen 0x{game.ServerScreenInGameCanvas:X}");

                inspector.RuntimeInvoke(game.ServerScreenInGameCanvas, game.Login_NewFunction);

                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error : {ex.Message}");
            }
        }
    }, token);


    while (!loopTask.IsCompleted)
    {
        if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Q)
        {
            cts.Cancel();
            break;
        }
        await Task.Delay(100);
    }
    await loopTask;
}

try
{
    var player = new Player(inspector);

    using var cts = new CancellationTokenSource();
    var token = cts.Token;

    Console.WriteLine("Press 'q' to exit the loop.");
    var loopTask = Task.Run(async () =>
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                Console.SetCursorPosition(0, 3);
                Console.WriteLine($"Player Name: {player.Name} [{player.Power.ToString("N0", System.Globalization.CultureInfo.CurrentCulture)}]".PadRight(80));
                Console.WriteLine($"Player X: {player.X}".PadRight(80));
                Console.WriteLine($"Player Y: {player.Y}".PadRight(80));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error : {ex.Message}");
            }
            await Task.Delay(500, token);
        }
    }, token);

    while (!loopTask.IsCompleted)
    {
        if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Q)
        {
            cts.Cancel();
            break;
        }
        await Task.Delay(100);
    }
    await loopTask;
}
catch (Exception ex)
{
    Console.WriteLine($"Error : {ex.Message}");
}

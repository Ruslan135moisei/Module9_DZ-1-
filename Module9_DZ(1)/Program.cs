using System;
class TV
{
    public void On() => Console.WriteLine("TV включен");
    public void Off() => Console.WriteLine("TV выключен");
    public void SetChannel(int c) => Console.WriteLine($"Канал TV: {c}");
}
class AudioSystem
{
    public void On() => Console.WriteLine("Аудиосистема включена");
    public void Off() => Console.WriteLine("Аудиосистема выключена");
    public void SetVolume(int v) => Console.WriteLine($"Громкость: {v}");
}
class DVDPlayer
{
    public void Play() => Console.WriteLine("DVD воспроизводится");
    public void Pause() => Console.WriteLine("DVD на паузе");
    public void Stop() => Console.WriteLine("DVD остановлен");
}
class GameConsole
{
    public void On() => Console.WriteLine("Игровая консоль включена");
    public void StartGame(string g) => Console.WriteLine($"Запуск игры: {g}");
}
class HomeTheaterFacade
{
    TV tv;
    AudioSystem audio;
    DVDPlayer dvd;
    GameConsole console;
    public HomeTheaterFacade(TV t, AudioSystem a, DVDPlayer d, GameConsole c)
    {
        tv = t;
        audio = a;
        dvd = d;
        console = c;
    }
    public void WatchMovie()
    {
        Console.WriteLine("\n«Режим просмотра фильма»");
        tv.On();
        audio.On();
        dvd.Play();
        audio.SetVolume(8);
    }
    public void StopMovie()
    {
        Console.WriteLine("\n«Завершение фильма»");
        dvd.Stop();
        audio.Off();
        tv.Off();
    }
    public void PlayGame(string name)
    {
        Console.WriteLine("\n«Режим игры»");
        console.On();
        tv.On();
        audio.On();
        console.StartGame(name);
        audio.SetVolume(10);
    }
    public void ListenMusic()
    {
        Console.WriteLine("\n«Режим прослушивания музыки»");
        tv.On();
        audio.On();
        audio.SetVolume(6);
        Console.WriteLine("TV переключен на аудиовход");
    }
    public void SetVolume(int level)
    {
        audio.SetVolume(level);
    }
    public void TurnOffAll()
    {
        Console.WriteLine("\n«Отключение всей системы»");
        tv.Off();
        audio.Off();
        dvd.Stop();
        Console.WriteLine("Всё выключено");
    }
}
class Program
{
    static void Main()
    {
        var tv = new TV();
        var audio = new AudioSystem();
        var dvd = new DVDPlayer();
        var console = new GameConsole();
        var home = new HomeTheaterFacade(tv, audio, dvd, console);
        home.WatchMovie();
        home.SetVolume(5);
        home.StopMovie();
        home.PlayGame("GTA V");
        home.ListenMusic();
        home.TurnOffAll();
    }
}
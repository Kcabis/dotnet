namespace ConsoleApp1.Lab;
using System;
// class Program
// {
//     static void Main(string[] args)
//     {
//         Phone phone = new();
//         phone.RecordVideo();
//         phone.TakePicture();
//         phone.PlayMovie();
//         phone.PlayMusic();
//     }
// }
public interface IMediaPlayer
{
    void PlayMusic();
    void PlayMovie();
}
public interface ICamera
{
    void TakePicture();
    void RecordVideo();
}
public class Phone : IMediaPlayer, ICamera
{
    public void PlayMusic()
    {
        Console.WriteLine(" I Guess he is Playing his favourite music");
    }
    public void PlayMovie()
    {
        Console.WriteLine(" Oh WOW! HE is Playing favourite movie");
    }
    public void TakePicture()
    {
        Console.WriteLine("What about taking a beautiful picture?");
    }
    public void RecordVideo()
    {
        Console.WriteLine("Why not shoot a cinematic video?");
    }
}

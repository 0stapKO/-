using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.Pkcs;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace ThreeCylinders
{
    public partial class MainWindow : Window
    {
        private int[] times1 = { 3, 2, 4, 5, 2, 5 };
        private int[] times2 = { 2, 3, 3, 6, 2, 4 };
        private int[] times3 = { 4, 2, 2, 5, 3, 3 };
        //private int[] times1 = { 1, 2, 1, 1, 1, 1, 2, 1, 1, 1, 1, 2, };
        //private int[] times2 = { 1, 1, 1, 1, 2, 1, 2, 1, 1, 1, 1, 1, };
        //private int[] times3 = { 2, 1, 1, 1, 1, 1, 1, 2, 1, 2, 1, 1, };


        private Queue<int> timeQueue1 = new Queue<int>();
        private Queue<int> timeQueue2 = new Queue<int>();
        private Queue<int> timeQueue3 = new Queue<int>();

        private bool thread1Working = false;
        private bool thread2Working = false;
        private bool thread3Working = false;

        private Random random = new Random();

        private bool isStarted = false;

        private int n;

        private int completedCycles = 0;
        private readonly object lockObj = new object();

        private DispatcherTimer timer;
        public MainWindow()
        {
            timeQueue1.Enqueue(times1[0]);
            timeQueue2.Enqueue(times2[0]);
            timeQueue3.Enqueue(times3[0]);
            n = Math.Min(times1.Length, Math.Min(times2.Length, times3.Length));

            //timeQueue1.Enqueue(random.Next(2, 6));
            //timeQueue2.Enqueue(random.Next(2, 6));
            //timeQueue3.Enqueue(random.Next(2, 6));
            //n = 10;


            InitializeComponent();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isStarted)
            {
                isStarted = true;
                StartButton.Content = "Running...";
                StartButton.IsEnabled = false;
                StatusLabel.Content = "Симуляція запущена...";
                StartThreads();
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private SemaphoreSlim sem1 = new SemaphoreSlim(0, 10);
        private SemaphoreSlim sem2 = new SemaphoreSlim(0, 10);
        private SemaphoreSlim sem3 = new SemaphoreSlim(0, 10);

        private void StartThreads()
        {
            sem1.Release();
            sem2.Release();
            sem3.Release();


            Thread thread1 = new Thread(() =>
            {
                for (int i = 1; i <= n; i++)
                {
                    sem1.Wait();
                    if (timeQueue1.Count > 0)
                    {
                        thread1Working = true;
                        Thread.Sleep(1000 * timeQueue1.Dequeue());
                        thread1Working = false;
                        if (i < n) timeQueue2.Enqueue(times2[i]);
                        //if(i < n) timeQueue2.Enqueue(random.Next(2, 6));
                        sem2.Release();
                    }
                }
                OnThreadCompleted();
            });

            Thread thread2 = new Thread(() =>
            {
                for (int i = 1; i <= n; i++)
                {
                    sem2.Wait();
                    if (timeQueue2.Count > 0)
                    {
                        thread2Working = true;
                        Thread.Sleep(1000 * timeQueue2.Dequeue());
                        thread2Working = false;
                        if (i < n) timeQueue3.Enqueue(times3[i]);
                        //if(i < n) timeQueue3.Enqueue(random.Next(2, 6));
                        sem3.Release();
                    }
                }
                OnThreadCompleted();
            });

            Thread thread3 = new Thread(() =>
            {
                for (int i = 1; i <= n; i++)
                {
                    sem3.Wait();
                    //Console.WriteLine(3);
                    if (timeQueue3.Count > 0)
                    {
                        thread3Working = true;
                        Thread.Sleep(1000 * timeQueue3.Dequeue());
                        thread3Working = false;
                        if (i < n) timeQueue1.Enqueue(times1[i]);
                        //if (i < n) timeQueue1.Enqueue(random.Next(2, 6));
                        sem1.Release();
                    }
                }
                OnThreadCompleted();
            });

            thread1.Start();
            thread2.Start();
            thread3.Start();

            StartVisualization();
        }

        private void OnThreadCompleted()
        {
            lock (lockObj)
            {
                completedCycles++;
                if (completedCycles == 3)
                {
                    timer.Stop();
                    Dispatcher.Invoke(() =>
                    {
                        StatusLabel.Content = "Симуляція завершена!";
                        StartButton.Content = "Завершено";
                        StartButton.IsEnabled = true;
                    });
                }
            }
        }

        private void StartVisualization()
        {
            UpdateCylinder(Cylinder1, thread1Working);
            UpdateCylinder(Cylinder2, thread2Working);
            UpdateCylinder(Cylinder3, thread3Working);

            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (s, e) =>
            {
                UpdateCylinder(Cylinder1, thread1Working);
                UpdateCylinder(Cylinder2, thread2Working);
                UpdateCylinder(Cylinder3, thread3Working);
            };
            timer.Start();
        }

        private void UpdateCylinder(StackPanel cylinder, bool isWorking)
        {
            var segment = new Border
            {
                Height = 20,
                Background = isWorking ? Brushes.Blue : Brushes.Red,
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(2, 1, 2, 1)
            };

            cylinder.Children.Add(segment);

            if (cylinder.Children.Count > 16)
            {
                cylinder.Children.RemoveAt(0);
            }
        }
    }
}
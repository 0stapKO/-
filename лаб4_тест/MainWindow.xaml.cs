
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.IO;

namespace ThreeCylinders
{
    public partial class MainWindow : Window
    {
        private Canvas canvas1, canvas2, canvas3;
        private List<Rectangle> cylinder1 = new List<Rectangle>();
        private List<Rectangle> cylinder2 = new List<Rectangle>();
        private List<Rectangle> cylinder3 = new List<Rectangle>();

        private double[] initialWorkTimes = { 2.0, 3.0, 1.5 };

        private double[] currentWorkTimes = new double[3];

        private Queue<double>[] timeQueues = new Queue<double>[3];
        private readonly object[] queueLocks = new object[3];

        private AutoResetEvent[] timeReceivedEvents = new AutoResetEvent[3];

        private enum ThreadState { Waiting, Working, WaitingForTime, Idle }
        private ThreadState[] threadStates = new ThreadState[3];

        private int segmentHeight = 15;
        private int[] currentSegments = new int[3];

        private CancellationTokenSource cancellationTokenSource;

        private Label[] timeLabels = new Label[3];
        private Label[] statusLabels = new Label[3];
        private Label[] queueLabels = new Label[3];

        private List<string> simulationLogs = new List<string>();
        private int simulationRun = 0;

        public MainWindow()
        {
            InitializeComponent();
            SetupUI();
            InitializeVisualization();
        }

        private void SetupUI()
        {
            this.Title = "Візуалізація роботи потоків";
            this.Width = 1000;
            this.Height = 750;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;

            var mainGrid = new Grid();

            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(10, 10, 10, 10),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var startBtn = new Button
            {
                Content = "Почати симуляцію",
                Padding = new Thickness(20, 10, 20, 10),
                Margin = new Thickness(5, 5, 5, 5),
                FontSize = 14
            };
            startBtn.Click += StartSimulation_Click;

            var stopBtn = new Button
            {
                Content = "Зупинити",
                Padding = new Thickness(20, 10, 20, 10),
                Margin = new Thickness(5, 5, 5, 5),
                FontSize = 14
            };
            stopBtn.Click += StopSimulation_Click;

            var clearBtn = new Button
            {
                Content = "Очистити",
                Padding = new Thickness(20, 10, 20, 10),
                Margin = new Thickness(5, 5, 5, 5),
                FontSize = 14
            };
            clearBtn.Click += ClearVisualization_Click;

            var randomBtn = new Button
            {
                Content = "Рандомні інтервали",
                Padding = new Thickness(20, 10, 20, 10),
                Margin = new Thickness(5, 5, 5, 5),
                FontSize = 14
            };
            randomBtn.Click += RandomIntervals_Click;

            var logBtn = new Button
            {
                Content = "Показати логи",
                Padding = new Thickness(20, 10, 20, 10),
                Margin = new Thickness(5, 5, 5, 5),
                FontSize = 14
            };
            logBtn.Click += ShowLogs_Click;

            buttonPanel.Children.Add(startBtn);
            buttonPanel.Children.Add(stopBtn);
            buttonPanel.Children.Add(clearBtn);
            buttonPanel.Children.Add(randomBtn);
            buttonPanel.Children.Add(logBtn);

            var cylindersPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(20, 20, 20, 20)
            };

            for (int i = 0; i < 3; i++)
            {
                var cylinderContainer = new StackPanel
                {
                    Margin = new Thickness(15, 0, 15, 0),
                    Width = 200
                };

                var label = new Label
                {
                    Content = $"Потік {i + 1}",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    FontWeight = FontWeights.Bold,
                    FontSize = 16
                };

                timeLabels[i] = new Label
                {
                    Content = $"Поточний час: {initialWorkTimes[i]}с",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    FontSize = 11,
                    Foreground = Brushes.Blue
                };

                queueLabels[i] = new Label
                {
                    Content = "Черга: порожня",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    FontSize = 11,
                    Foreground = Brushes.Purple
                };

                statusLabels[i] = new Label
                {
                    Content = "Готовий",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    FontSize = 12,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Gray
                };

                var border = new Border
                {
                    BorderBrush = Brushes.Black,
                    BorderThickness = new Thickness(2),
                    Width = 120,
                    Height = 320,
                    Background = Brushes.LightGray
                };

                var canvas = new Canvas
                {
                    Width = 116,
                    Height = 316,
                    Background = Brushes.White
                };

                border.Child = canvas;
                cylinderContainer.Children.Add(label);
                cylinderContainer.Children.Add(timeLabels[i]);
                cylinderContainer.Children.Add(queueLabels[i]);
                cylinderContainer.Children.Add(statusLabels[i]);
                cylinderContainer.Children.Add(border);

                if (i == 0) canvas1 = canvas;
                else if (i == 1) canvas2 = canvas;
                else canvas3 = canvas;

                cylindersPanel.Children.Add(cylinderContainer);
            }

            var arrowsPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(10, 5, 10, 10)
            };

            var arrow1 = new Label
            {
                Content = "Передача часу: Потік 1 → Потік 2 → Потік 3 → Потік 1",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.DarkBlue
            };
            arrowsPanel.Children.Add(arrow1);

            var legendPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(10, 10, 10, 10)
            };

            var workingLegend = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(10, 0, 10, 0) };
            var workingRect = new Rectangle { Width = 20, Height = 15, Fill = Brushes.Blue };
            var workingLabel = new Label { Content = "Робота", VerticalAlignment = VerticalAlignment.Center };
            workingLegend.Children.Add(workingRect);
            workingLegend.Children.Add(workingLabel);

            var waitingLegend = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(10, 0, 10, 0) };
            var waitingRect = new Rectangle { Width = 20, Height = 15, Fill = Brushes.Red };
            var waitingLabel = new Label { Content = "Очікування часу", VerticalAlignment = VerticalAlignment.Center };
            waitingLegend.Children.Add(waitingRect);
            waitingLegend.Children.Add(waitingLabel);

            legendPanel.Children.Add(workingLegend);
            legendPanel.Children.Add(waitingLegend);

            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Grid.SetRow(buttonPanel, 0);
            Grid.SetRow(cylindersPanel, 1);
            Grid.SetRow(arrowsPanel, 2);
            Grid.SetRow(legendPanel, 3);

            mainGrid.Children.Add(buttonPanel);
            mainGrid.Children.Add(cylindersPanel);
            mainGrid.Children.Add(arrowsPanel);
            mainGrid.Children.Add(legendPanel);

            this.Content = mainGrid;
        }

        private void InitializeVisualization()
        {
            for (int i = 0; i < 3; i++)
            {
                timeQueues[i] = new Queue<double>();
                queueLocks[i] = new object();
                timeReceivedEvents[i] = new AutoResetEvent(false);
                currentSegments[i] = 0;
                threadStates[i] = ThreadState.Waiting;
                currentWorkTimes[i] = initialWorkTimes[i];
            }
        }

        private void StartSimulation_Click(object sender, RoutedEventArgs e)
        {
            if (cancellationTokenSource != null)
                cancellationTokenSource.Cancel();

            cancellationTokenSource = new CancellationTokenSource();

            for (int i = 0; i < 3; i++)
            {
                lock (queueLocks[i])
                {
                    timeQueues[i].Clear();
                }
                timeReceivedEvents[i] = new AutoResetEvent(false);
                threadStates[i] = ThreadState.Waiting;
                currentWorkTimes[i] = initialWorkTimes[i];
            }

            simulationRun++;
            LogMessage($"\n=== ЗАПУСК СИМУЛЯЦІЇ #{simulationRun} ===");
            LogMessage($"Початкові інтервали: t1,1={initialWorkTimes[0]}с, t2,1={initialWorkTimes[1]}с, t3,1={initialWorkTimes[2]}с");

            UpdateAllLabels();
            StartThreadSimulation(cancellationTokenSource.Token);
        }

        private void StopSimulation_Click(object sender, RoutedEventArgs e)
        {
            cancellationTokenSource?.Cancel();

            for (int i = 0; i < 3; i++)
            {
                UpdateStatus(i, "Зупинено");
            }

            LogMessage("=== СИМУЛЯЦІЯ ЗУПИНЕНА ===");
        }

        private void ClearVisualization_Click(object sender, RoutedEventArgs e)
        {
            cancellationTokenSource?.Cancel();

            canvas1.Children.Clear();
            canvas2.Children.Clear();
            canvas3.Children.Clear();

            cylinder1.Clear();
            cylinder2.Clear();
            cylinder3.Clear();

            for (int i = 0; i < 3; i++)
            {
                currentSegments[i] = 0;
                UpdateStatus(i, "Готовий");
            }
        }

        private void RandomIntervals_Click(object sender, RoutedEventArgs e)
        {
            var random = new Random();
            initialWorkTimes[0] = Math.Round(random.NextDouble() * 3 + 0.5, 1);
            initialWorkTimes[1] = Math.Round(random.NextDouble() * 3 + 0.5, 1);
            initialWorkTimes[2] = Math.Round(random.NextDouble() * 3 + 0.5, 1);

            for (int i = 0; i < 3; i++)
            {
                currentWorkTimes[i] = initialWorkTimes[i];
            }

            UpdateAllLabels();

            MessageBox.Show($"Нові початкові інтервали:\nt1,1 = {initialWorkTimes[0]}с\nt2,1 = {initialWorkTimes[1]}с\nt3,1 = {initialWorkTimes[2]}с",
                          "Рандомні інтервали");
        }

        private void ShowLogs_Click(object sender, RoutedEventArgs e)
        {
            var logWindow = new Window
            {
                Title = "Логи симуляції",
                Width = 600,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            var textBox = new TextBox
            {
                Text = string.Join(Environment.NewLine, simulationLogs),
                IsReadOnly = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Padding = new Thickness(10)
            };

            logWindow.Content = textBox;
            logWindow.Show();
        }

        private async void StartThreadSimulation(CancellationToken cancellationToken)
        {
            try
            {
                var tasks = new Task[3];
                tasks[0] = SimulateThread(0, cancellationToken);
                tasks[1] = SimulateThread(1, cancellationToken);
                tasks[2] = SimulateThread(2, cancellationToken);

                await Task.WhenAll(tasks);
            }
            catch (OperationCanceledException)
            {
                LogMessage("Симуляція скасована");
            }
        }

        private async Task SimulateThread(int threadIndex, CancellationToken cancellationToken)
        {
            var random = new Random();
            int nextThreadIndex = (threadIndex + 1) % 3;
            int iteration = 1;

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    double workTime = currentWorkTimes[threadIndex];
                    bool hasNewTime = false;

                    lock (queueLocks[threadIndex])
                    {
                        if (timeQueues[threadIndex].Count > 0)
                        {
                            workTime = timeQueues[threadIndex].Dequeue();
                            currentWorkTimes[threadIndex] = workTime;
                            hasNewTime = true;
                        }
                    }

                    if (hasNewTime)
                    {
                        LogMessage($"Потік {threadIndex + 1} отримав новий час роботи: {workTime}с");
                        UpdateAllLabels();
                    }

                    threadStates[threadIndex] = ThreadState.Working;
                    string timeLabel = iteration == 1 ? $"t{threadIndex + 1},1" : $"t{threadIndex + 1},{iteration}";
                    UpdateStatus(threadIndex, $"Працює {timeLabel} ({workTime}с)");

                    LogMessage($"Потік {threadIndex + 1} почав роботу {timeLabel} = {workTime}с");

                    await AddSegmentToThread(threadIndex, true, workTime, cancellationToken);

                    if (cancellationToken.IsCancellationRequested) break;

                    double nextTime = Math.Round(random.NextDouble() * 3 + 0.5, 1);
                    string nextTimeLabel = $"t{nextThreadIndex + 1},{iteration + 1}";

                    lock (queueLocks[nextThreadIndex])
                    {
                        timeQueues[nextThreadIndex].Enqueue(nextTime);
                    }

                    LogMessage($"Потік {threadIndex + 1} передав потоку {nextThreadIndex + 1}: {nextTimeLabel} = {nextTime}с");
                    UpdateAllLabels();

                    timeReceivedEvents[nextThreadIndex].Set();

                    threadStates[threadIndex] = ThreadState.WaitingForTime;
                    UpdateStatus(threadIndex, "Очікує новий час");

                    var waitStartTime = DateTime.Now;
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        bool hasTimeInQueue = false;
                        lock (queueLocks[threadIndex])
                        {
                            hasTimeInQueue = timeQueues[threadIndex].Count > 0;
                        }

                        if (hasTimeInQueue)
                        {
                            break;
                        }

                        await AddSegmentToThread(threadIndex, false, 0.2, cancellationToken);

                        if ((DateTime.Now - waitStartTime).TotalSeconds > 10)
                        {
                            LogMessage($"Потік {threadIndex + 1} очікує дуже довго, робимо паузу...");
                            await Task.Delay(1000, cancellationToken);
                            waitStartTime = DateTime.Now;
                        }
                    }

                    iteration++;

                    if (cancellationToken.IsCancellationRequested) break;
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        private async Task AddSegmentToThread(int threadIndex, bool isWorking, double duration, CancellationToken cancellationToken)
        {
            await Dispatcher.InvokeAsync(() =>
            {
                Canvas canvas = threadIndex == 0 ? canvas1 : (threadIndex == 1 ? canvas2 : canvas3);
                List<Rectangle> cylinderList = threadIndex == 0 ? cylinder1 : (threadIndex == 1 ? cylinder2 : cylinder3);

                if (currentSegments[threadIndex] * segmentHeight >= canvas.Height - segmentHeight)
                {
                    canvas.Children.Clear();
                    cylinderList.Clear();
                    currentSegments[threadIndex] = 0;
                }

                var rect = new Rectangle
                {
                    Width = canvas.Width,
                    Height = segmentHeight,
                    Fill = isWorking ? Brushes.Blue : Brushes.Red,
                    Stroke = Brushes.Black,
                    StrokeThickness = 0.5
                };

                Canvas.SetLeft(rect, 0);
                Canvas.SetTop(rect, canvas.Height - (currentSegments[threadIndex] + 1) * segmentHeight);

                canvas.Children.Add(rect);
                cylinderList.Add(rect);

                currentSegments[threadIndex]++;
            });

            if (duration > 0)
            {
                int delayMs = (int)(duration * 1000);
                await Task.Delay(delayMs, cancellationToken);
            }
        }

        private void UpdateStatus(int threadIndex, string status)
        {
            Dispatcher.InvokeAsync(() =>
            {
                if (statusLabels[threadIndex] != null)
                {
                    statusLabels[threadIndex].Content = status;

                    if (status.Contains("Працює"))
                        statusLabels[threadIndex].Foreground = Brushes.Green;
                    else if (status.Contains("Очікує"))
                        statusLabels[threadIndex].Foreground = Brushes.Red;
                    else if (status.Contains("Передав") || status.Contains("Отримав"))
                        statusLabels[threadIndex].Foreground = Brushes.Orange;
                    else
                        statusLabels[threadIndex].Foreground = Brushes.Gray;
                }
            });
        }

        private void UpdateAllLabels()
        {
            Dispatcher.InvokeAsync(() =>
            {
                for (int i = 0; i < 3; i++)
                {
                    if (timeLabels[i] != null)
                    {
                        timeLabels[i].Content = $"Поточний час: {currentWorkTimes[i]}с";
                    }

                    if (queueLabels[i] != null)
                    {
                        lock (queueLocks[i])
                        {
                            if (timeQueues[i].Count == 0)
                            {
                                queueLabels[i].Content = "Черга: порожня";
                            }
                            else
                            {
                                var queueArray = timeQueues[i].ToArray();
                                queueLabels[i].Content = $"Черга: [{string.Join(", ", queueArray)}]";
                            }
                        }
                    }
                }
            });
        }

        private void LogMessage(string message)
        {
            string timeStamp = DateTime.Now.ToString("HH:mm:ss.fff");
            string logEntry = $"[{timeStamp}] {message}";
            simulationLogs.Add(logEntry);

            if (simulationLogs.Count > 1000)
            {
                simulationLogs.RemoveRange(0, 500);
            }
        }
    }
}
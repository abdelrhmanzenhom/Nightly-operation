using bankNightlyOperations.Enums;
using bankNightlyOperations.Models;
using bankNightlyOperations.services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace bankNightlyOperations.ViewModels
{
    internal class MainViewModel : INotifyPropertyChanged
    {
        ExeRunner runner = new ExeRunner();
        private int currentStepIndex = 0;
        public ObservableCollection<StepItem> Steps { get; set; }

        string globalLogPath = $"D:\\AllGitHubRepos\\bankNightlyOperations\\bankNightlyOperations\\global\\log\\log_{DateTime.Now.Date.ToString("mm_yyyy")}.txt";

     

        string globalLog = "";

        private StepState _state = StepState.Idle;

        public StepState State
        {
            get => _state;
            set
            {
                _state = value;
                OnPropertyChanged();
                UpdateUiFromState();
            }
        }

        private string _stepTitle;

        public string stepTitle
        {
            get { return _stepTitle; }
            set { _stepTitle = value; OnPropertyChanged(); }
        }


        private bool _spinnerVisability;

        public bool spinnerVisability
        {
            get { return _spinnerVisability; }
            set { _spinnerVisability=value; OnPropertyChanged(); }
        }
        private string _stepDesc;

        public string stepDesc
        {
            get { return _stepDesc; }
            set { _stepDesc = value; OnPropertyChanged(); }
        }


        private bool _isPending = true;
        public bool isPending
        {
            get => _isPending;
            set { _isPending = value; OnPropertyChanged(); }
        }

        private string _errorLog = "";
        

        public string errorLog
        {
            get { return _errorLog; }
            set { _errorLog = value; OnPropertyChanged(); }
        }

        private string _nextBtnName="Next";

        public string nextBtnName
        {
            get { return _nextBtnName; }
            set { _nextBtnName = value; OnPropertyChanged(); }
        }

        private string _beginButName="Start";

        public string beginButName
        {
            get { return _beginButName; }
            set { _beginButName = value; OnPropertyChanged(); }
        }




        private bool _canGoNext = false;
        public bool CanGoNext
        {
            get => _canGoNext;
            set { _canGoNext = value; OnPropertyChanged(); }
        }

        private string _logText;
        public string LogText
        {
            get => _logText;
            set { _logText = value; OnPropertyChanged(); }
        }
        private string _logColor;

        public string logColor
        {
            get { return _logColor; }
            set { _logColor = value; OnPropertyChanged(); }
        }

        private List<string> stepFolders;
        public MainViewModel()
        {
            string stepsRoot = @"D:\Steps";
            stepFolders = Directory.GetDirectories(stepsRoot).OrderBy(f => f).ToList();
            stepTitle = $"Current Script: {Path.GetFileName(stepFolders[currentStepIndex])}";
            stepDesc = $"Description for {Path.GetFileName(stepFolders[currentStepIndex])}";

            Steps = new ObservableCollection<StepItem>();

            for (int i = 1; i <= 9; i++)
            {
                Steps.Add(new StepItem { Name = $"Step {i}" });
            }
            Steps[0].Color = Brushes.Orange; // first step active


        }


        public async Task StartAsync(FileReader reader)
        {
            
            State = StepState.Running;

            string stepFolder = stepFolders[currentStepIndex];
            string exePath = Path.Combine(stepFolder, "step1.bat");
            string logFile = Path.Combine(stepFolder, "step_1_log.txt");

            if (!File.Exists(exePath))
            {
                errorLog = "File not found";
                Steps[currentStepIndex].Color = Brushes.Red;
                State = StepState.Failed;
                return;
            }

            int exitCode = await runner.RunWithLogs(exePath, AddLog);
            string check = reader.errorReader(logFile);

            if (check == "working")
            {
                Steps[currentStepIndex].Color = Brushes.LightGreen;
                State = StepState.Success;
            }
            else
            {
                errorLog = check;
                Steps[currentStepIndex].Color = Brushes.Red;
                State = StepState.Failed;
            }
           
            string startLog = $"\n\n{currentStepIndex}: {DateTime.Today.DayOfWeek} {DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")}\nScript: {stepTitle}\nDescription: {stepDesc}\nLog: {errorLog}\n";
            File.AppendAllText(globalLogPath, startLog);

        }

        //public void NextButt()
        //{
        //    if (nextBtnName == "Skip")
        //    {
        //        MessageBoxResult response = MessageBox.Show("are you sure you want to skip", "skipping", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        //        if (response == MessageBoxResult.No)
        //        {
        //            return;
        //        }

        //    }
        //    errorLog = "";
        //    nextBtnName = "Next";
        //    beginButName = "Start";
        //    if (currentStepIndex >= stepFolders.Count - 2)
        //    {
        //        CanGoNext = false;
        //        nextBtnName = "finish";
        //    }

        //    if (currentStepIndex >= stepFolders.Count - 1)
        //    {

        //        CanGoNext = true;
        //        MessageBox.Show("done", "finished", MessageBoxButton.OK, MessageBoxImage.Information);
        //        //this.Close();
        //    }

        //    currentStepIndex++;

        //    Steps[currentStepIndex].Color = Brushes.Orange;
        //    isPending = true;
        //    CanGoNext = false;
        //    spinnerVisability = false;

        //    stepTitle = $"Current Script: {System.IO.Path.GetFileName(stepFolders[currentStepIndex])}";
        //    stepDesc = $"Description for {System.IO.Path.GetFileName(stepFolders[currentStepIndex])}";
        //}
        public void Next()
        {
            string nextLog = $"Action: {nextBtnName}\n\n-------------------------------------\n\n";
            File.AppendAllText(globalLogPath, nextLog);

            if (State == StepState.Failed)
            {
                MessageBoxResult response = MessageBox.Show("are you sure you want to skip", "skipping", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (response == MessageBoxResult.No)
                {
                    return;
                }

                
                State = StepState.Idle;


            }
            if (currentStepIndex >= stepFolders.Count - 1)
            {
                State = StepState.CompletedAll;
                return;
            }

            currentStepIndex++;
            Steps[currentStepIndex].Color = Brushes.Orange;

            stepTitle = $"Current Script: {Path.GetFileName(stepFolders[currentStepIndex])}";
            stepDesc = $"Description for {Path.GetFileName(stepFolders[currentStepIndex])}";
            

            State = StepState.Idle;

           
        }

        private void AddLog(string msg)
        {
           
                stepDesc += "\n" + msg;
           
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string p = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));

        private void UpdateUiFromState()
        {
            switch (State)
            {
                case StepState.Idle:
                    spinnerVisability = false;
                    isPending = true;
                    CanGoNext = false;
                    beginButName = "Start";
                    nextBtnName = "Next";
                    errorLog = "";
                

                    break;


                case StepState.Running:
                    spinnerVisability = true;
                    isPending = false;
                    CanGoNext = false;
                    beginButName = "Running...";
                    break;

                case StepState.Success:
                    spinnerVisability = false;
                    CanGoNext = true;
                    errorLog = "Success";
                    logColor = "Green";
                    nextBtnName = "Next";
                    beginButName = "Start";
                    break;

                case StepState.Failed:
                    spinnerVisability = false;
                    isPending = true;
                    CanGoNext = true;
                    beginButName = "Retry";
                    nextBtnName = "Skip";
                    logColor = "Red";
                    break;

                case StepState.CompletedAll:
                    spinnerVisability = false;
                    isPending = false;
                    CanGoNext = false;
                    beginButName = "Done";
                    break;
            }
        }


    }
}





//public async Task startButtAsync(FileReader fileName)
//{
//    Debug.WriteLine("bbbbbbbbbbbb");

//    spinnerVisability = true;
//    beginButName = "Start";
//    nextBtnName = "Next";
//    if (currentStepIndex >= stepFolders.Count - 1)
//    {
//        nextBtnName = "finish";

//    }
//        errorLog = "";
//    isPending = false;
//    LogText = "";

//    string stepFolder = $@"D:\steps\step{currentStepIndex + 1}";
//    string exePath = System.IO.Path.Combine(stepFolder, "step1.bat"); // or .exe
//    string logFile = System.IO.Path.Combine(stepFolder, "step_1_log.txt");

//    //  FILE NOT FOUND
//    if (!System.IO.File.Exists(exePath))
//    {
//        LogText = "ERROR: File not found!\n";
//        Steps[currentStepIndex].Color = Brushes.Red;
//        isPending = true;
//        return;
//    }

//    try
//    {
//        int exitCode = await runner.RunWithLogs(exePath, AddLog);

//        string check = fileName.errorReader(logFile);


//        if (check == "working")
//        {
//            LogText += "SUCCESS\n";
//            Steps[currentStepIndex].Color = Brushes.LightGreen; //  DONE

//            errorLog = "success";
//            logColor = "green";
//            spinnerVisability = false;

//        }
//        else
//        {
//            LogText += $"FAILED with code {exitCode}\n";
//            Steps[currentStepIndex].Color = Brushes.Red; //  FAILED
//            isPending = true;
//            errorLog = check;
//            logColor = "red";


//            nextBtnName = "Skip";

//            beginButName = "Retry";
//            spinnerVisability = false;
//        }
//        CanGoNext = true;

//    }
//    catch (Exception ex)
//    {
//        LogText += "CRASH: " + ex.Message + "\n";
//        Steps[currentStepIndex].Color = Brushes.Red; //  ERROR
//        isPending = true;
//    }
//}
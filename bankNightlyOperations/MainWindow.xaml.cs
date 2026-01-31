using bankNightlyOperations.services;
using bankNightlyOperations.ViewModels;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;

using System.Windows.Media;


namespace bankNightlyOperations
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        MainViewModel vm = new MainViewModel();
       
        
        
        FileReader fileName;
        

        public MainWindow()
        {
            InitializeComponent();
            DataContext = vm;
             fileName = new FileReader();

           
           
        }

        private async void Start_Click(object sender, RoutedEventArgs e)
        {
            //vm.startButtAsync(  fileName);
            vm.StartAsync(fileName);
        


            //Debug.WriteLine("bbbbbbbbbbbb");
            //var vm = (MainViewModel)DataContext;
            //vm.spinnerVisability = true;
            //vm.beginButName = "Start";
            //vm.nextBtnName = "Next";
            //if (currentStepIndex >= stepFolders.Count - 1)
            //{
            //    vm.nextBtnName = "finish";

            //}
            //vm.errorLog = "";
            //vm.isPending = false;
            //vm.LogText = "";

            //string stepFolder = $@"D:\steps\step{currentStepIndex + 1}";
            //string exePath = System.IO.Path.Combine(stepFolder, "step1.bat"); // or .exe
            //string logFile = System.IO.Path.Combine(stepFolder, "step_1_log.txt");

            ////  FILE NOT FOUND
            //if (!System.IO.File.Exists(exePath))
            //{
            //    vm.LogText = "ERROR: File not found!\n";
            //    vm.Steps[currentStepIndex].Color = Brushes.Red;
            //    vm.isPending = true;
            //    return;
            //}

            //try
            //{
            //    int exitCode = await runner.RunWithLogs(exePath, AddLog);

            //    string check=fileName.errorReader(logFile);


            //    if (check== "working")
            //    {
            //        vm.LogText += "SUCCESS\n";
            //        vm.Steps[currentStepIndex].Color = Brushes.LightGreen; //  DONE

            //        vm.errorLog = "success";
            //        vm.logColor = "green";
            //        vm.spinnerVisability = false;

            //    }
            //    else
            //    {
            //        vm.LogText += $"FAILED with code {exitCode}\n";
            //        vm.Steps[currentStepIndex].Color = Brushes.Red; //  FAILED
            //        vm.isPending = true;
            //        vm.errorLog=check;
            //        vm.logColor = "red";


            //        vm.nextBtnName = "Skip";

            //        vm.beginButName = "Retry";
            //        vm.spinnerVisability = false;
            //    }
            //    vm.CanGoNext = true;

            //}
            //catch (Exception ex)
            //{
            //    vm.LogText += "CRASH: " + ex.Message + "\n";
            //    vm.Steps[currentStepIndex].Color = Brushes.Red; //  ERROR
            //    vm.isPending = true;
            //}

        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            vm.Next();
            
            
            //if (vm.nextBtnName == "Skip")
            //{
            //   MessageBoxResult response =  MessageBox.Show("are you sure you want to skip","skipping", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            //    if(response== MessageBoxResult.No)
            //    {
            //        return;
            //    }
               
            //}
            //vm.errorLog = "";
            //vm.nextBtnName = "Next";
            //vm.beginButName = "Start";
            //if (currentStepIndex >= stepFolders.Count - 2)
            //{vm.CanGoNext=false;
            //    vm.nextBtnName = "finish";
            //}

            //    if (currentStepIndex >= stepFolders.Count - 1)
            //{
               
            //    vm.CanGoNext= true;
            //    MessageBox.Show("done", "finished", MessageBoxButton.OK, MessageBoxImage.Information);
            //    this.Close();
            //}

            //currentStepIndex++;

            //vm.Steps[currentStepIndex].Color = Brushes.Orange;
            //vm.isPending = true;
            //vm.CanGoNext = false;
            //vm.spinnerVisability = false;

            //script_title.Text = $"Current Script: {System.IO.Path.GetFileName(stepFolders[currentStepIndex])}";
            //script_desc.Text = "Ready to run next step.";
        }



        private void AddLog(string msg)
        {
            Dispatcher.Invoke(() =>
            {
                script_desc.Text += "\n" + msg;
            });
        }



    }
}







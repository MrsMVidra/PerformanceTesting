using System.Diagnostics;

namespace PerformanceTesting
{
    public partial class frmPerformanceTest : Form
    {
        public frmPerformanceTest()
        {
            InitializeComponent();
        }
        private void btnRunTest_Click(object sender, EventArgs e)
        {
            // Validate the user's input
            if (!int.TryParse(txtArraySize.Text, out int arraySize))
            {
                MessageBox.Show("Please enter a valid whole number.");
                txtArraySize.Focus();
                return;
            }

            if (arraySize <= 0 || arraySize >= 100000)
            {
                MessageBox.Show("The number must be greater than 0 and less than 100,000.");
                txtArraySize.Focus();
                return;
            }

            // Create the array
            int[] numbers = new int[arraySize];

            // Create a Random object
            Random randomGenerator = new Random();

            // Stopwatch for timing the fill process
            Stopwatch fillStopwatch = new Stopwatch();

            fillStopwatch.Start();

            // Fill the array with random numbers
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = randomGenerator.Next(1, 100000);
            }

            fillStopwatch.Stop();

            // Stopwatch for timing the sort process
            Stopwatch sortStopwatch = new Stopwatch();

            sortStopwatch.Start();

            // Sort the array
            Array.Sort(numbers);

            sortStopwatch.Stop();

            // Display results
            lblFillTime.Text = "Fill Time: " + fillStopwatch.ElapsedMilliseconds + " ms";
            lblSortTime.Text = "Sort Time: " + sortStopwatch.ElapsedMilliseconds + " ms";
            lblStatus.Text = "Status: Array created, filled, and sorted successfully.";
        }
    }
}

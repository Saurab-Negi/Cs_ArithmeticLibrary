using ClassLibrary;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        //int count = 0;
        Calculator calculator = new Calculator();

        public MainPage()
        {
            InitializeComponent();
        }
        private void OnCounterClicked(object sender, EventArgs e)
        {
            Console.WriteLine("Button clicked!");

            double result1 = calculator.Add(5, 3);
            double result2 = calculator.Subtract(10, 4);
            double result3 = calculator.Multiply(2, 6);
            double result4 = calculator.Divide(20, 5);

            // You can now use these results in your UI
            Console.WriteLine($"Add: {result1}");
            Console.WriteLine($"Sub: {result2}");
            Console.WriteLine($"Mul: {result3}");
            Console.WriteLine($"Div: {result4}");
        }
    }
}

using BmiTool.Models;

namespace BmiTool.Pages
{
    public partial class ResultPage : ContentPage
    {
        private BmiData _bmiData;

        public ResultPage(BmiData bmiData)
        {
            InitializeComponent();
            _bmiData = bmiData;
            DisplayResults();
        }

        private void DisplayResults()
        {
            bmiValueLabel.Text = $"BMI: {_bmiData.Bmi:F1}";
            genderInfoLabel.Text = $"Gender: {_bmiData.Gender}";
            weightInfoLabel.Text = $"Weight: {_bmiData.Weight} lbs";
            heightInfoLabel.Text = $"Height: {_bmiData.Height} in.";
            categoryLabel.Text = $"Category: {_bmiData.BmiCategory}";
        }

        private async void OnViewRecommendationsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RecommendationsPage(_bmiData));
        }

        private async void OnRecalculateClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
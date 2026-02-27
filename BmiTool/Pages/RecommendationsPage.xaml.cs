using BmiTool.Models;

namespace BmiTool.Pages
{
    public partial class RecommendationsPage : ContentPage
    {
        private BmiData _bmiData;

        public RecommendationsPage(BmiData bmiData)
        {
            InitializeComponent();
            _bmiData = bmiData;
            DisplayRecommendations();
        }

        private void DisplayRecommendations()
        {
            bmiSummaryLabel.Text = $"BMI: {_bmiData.Bmi:F1}";
            categorySummaryLabel.Text = $"Category: {_bmiData.BmiCategory}";
            recommendationLabel.Text = _bmiData.Recommendation;
        }

        private async void OnViewResultClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnStartOverClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }
    }
}
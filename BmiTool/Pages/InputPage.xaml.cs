using BmiTool.Models;

namespace BmiTool.Pages
{
    public partial class InputPage : ContentPage
    {
        private BmiData _bmiData;

        public InputPage()
        {
            InitializeComponent();
            _bmiData = new BmiData();

            // Initialize slider event handlers
            WSlider.ValueChanged += OnWeightSliderChanged;
            HSlider.ValueChanged += OnHeightSliderChanged;
        }

        private void OnMaleClicked(object? sender, EventArgs e)
        {
            _bmiData.Gender = "Male";
            genderLabel.Text = "Gender: Male";
        }

        private void OnFemaleClicked(object? sender, EventArgs e)
        {
            _bmiData.Gender = "Female";
            genderLabel.Text = "Gender: Female";
        }

        private void OnWeightSliderChanged(object? sender, ValueChangedEventArgs e)
        {
            _bmiData.Weight = (int)e.NewValue;
            weightValueLabel.Text = $"{_bmiData.Weight} lbs";
        }

        private void OnHeightSliderChanged(object? sender, ValueChangedEventArgs e)
        {
            _bmiData.Height = (int)e.NewValue;
            heightValueLabel.Text = $"{_bmiData.Height} in.";
        }

        private async void OnCalculateClicked(object? sender, EventArgs e)
        {
            if (_bmiData.Gender == "none")
            {
                await DisplayAlert("Error", "Please select your gender.", "OK");
                return;
            }

            if (_bmiData.Weight == 0)
            {
                await DisplayAlert("Error", "Please adjust your weight.", "OK");
                return;
            }

            if (_bmiData.Height == 0)
            {
                await DisplayAlert("Error", "Please adjust your height.", "OK");
                return;
            }

            _bmiData.Bmi = (_bmiData.Weight * 703.0) / (_bmiData.Height * _bmiData.Height);

            DetermineBmiCategory();

            await Navigation.PushAsync(new ResultPage(_bmiData));
        }

        private void DetermineBmiCategory()
        {
            if (_bmiData.Gender == "Female")
            {
                if (_bmiData.Bmi < 18)
                {
                    _bmiData.BmiCategory = "Underweight";
                    _bmiData.Recommendation = "Consult a doctor for tailored diet tips. Consider eating more nutritious foods.";
                }
                else if (_bmiData.Bmi < 24)
                {
                    _bmiData.BmiCategory = "Normal weight";
                    _bmiData.Recommendation = "Keep up your current diet and exercise to maintain your BMI.";
                }
                else if (_bmiData.Bmi < 29)
                {
                    _bmiData.BmiCategory = "Overweight";
                    _bmiData.Recommendation = "Consult a doctor for tailored diet tips. Consider engaging in more exercise and practicing portion control.";
                }
                else
                {
                    _bmiData.BmiCategory = "Obese";
                    _bmiData.Recommendation = "Consult a doctor for tailored diet tips. Consider engaging in more exercise and practicing portion control.";
                }
            }
            else // if male
            {
                if (_bmiData.Bmi < 18.5)
                {
                    _bmiData.BmiCategory = "Underweight";
                    _bmiData.Recommendation = "Consult a doctor for tailored diet tips. Consider eating more nutritious foods.";
                }
                else if (_bmiData.Bmi < 25)
                {
                    _bmiData.BmiCategory = "Normal weight";
                    _bmiData.Recommendation = "Keep up your current diet and exercise to maintain your BMI.";
                }
                else if (_bmiData.Bmi < 30)
                {
                    _bmiData.BmiCategory = "Overweight";
                    _bmiData.Recommendation = "Consult a doctor for tailored diet tips. Consider engaging in more exercise and practicing portion control.";
                }
                else
                {
                    _bmiData.BmiCategory = "Obese";
                    _bmiData.Recommendation = "Consult a doctor for tailored diet tips. Consider engaging in more exercise and practicing portion control.";
                }
            }
        }
    }
}
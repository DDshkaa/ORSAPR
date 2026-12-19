using Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Wrapper;

namespace RoadConePlugin
{
    /// <summary>
    /// Главная форма пользовательского интерфейса плагина «Дорожный конус».
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Экземпляр класса параметров дорожного конуса.
        /// </summary>
        private readonly ConeParameters _parameters;

        /// <summary>
        /// Экземпляр класса-строителя трехмерной модели конуса.
        /// </summary>
        private readonly ConeBuilder _builder;

        /// <summary>
        /// Словарь соответствия типов параметров и текстовых полей ввода на форме.
        /// </summary>
        private readonly Dictionary<ParameterType, TextBox> _parameterTextBoxes;

        /// <summary>
        /// Флаг начальной инициализации формы для предотвращения преждевременной валидации.
        /// </summary>
        private bool _isInitializing = true;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="MainForm"/>.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            _parameters = new ConeParameters();
            _builder = new ConeBuilder();

            _parameterTextBoxes = new Dictionary<ParameterType, TextBox>
            {
                { ParameterType.BaseWidth, baseWidthTextBox },
                { ParameterType.ConeDiameter, coneDiameterTextBox },
                { ParameterType.BaseThickness, baseThicknessTextBox },
                { ParameterType.ConeHeight, coneHeightTextBox },
                { ParameterType.SlopeAngle, slopeAngleTextBox },
                { ParameterType.WallThickness, wallThicknessTextBox },
            };

            FillDefaultValues();
            _isInitializing = false;
            ValidateAndUpdateUI();
        }

        /// <summary>
        /// Заполняет поля ввода стандартными значениями параметров по умолчанию.
        /// </summary>
        private void FillDefaultValues()
        {
            baseWidthTextBox.Text = _parameters.BaseWidth.ToString(CultureInfo.CurrentCulture);
            coneDiameterTextBox.Text = _parameters.ConeDiameter.ToString(CultureInfo.CurrentCulture);
            baseThicknessTextBox.Text = _parameters.BaseThickness.ToString(CultureInfo.CurrentCulture);
            coneHeightTextBox.Text = _parameters.ConeHeight.ToString(CultureInfo.CurrentCulture);
            slopeAngleTextBox.Text = _parameters.SlopeAngle.ToString(CultureInfo.CurrentCulture);
            wallThicknessTextBox.Text = _parameters.WallThickness.ToString(CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Обработчик события изменения текста в любом из полей ввода параметров.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void ParameterTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            ValidateAndUpdateUI();
        }

        /// <summary>
        /// Считывает значения из полей ввода, запускает валидацию и обновляет визуальное состояние формы.
        /// </summary>
        private void ValidateAndUpdateUI()
        {
            foreach (TextBox textBox in _parameterTextBoxes.Values)
            {
                textBox.BackColor = Color.White;
            }

            List<string> uiMessages = new List<string>();
            bool hasParseError = false;

            _parameters.BaseWidth = ParseParameter(
                ParameterType.BaseWidth,
                "Ширина квадратного основания A",
                uiMessages,
                ref hasParseError);

            _parameters.ConeDiameter = ParseParameter(
                ParameterType.ConeDiameter,
                "Диаметр нижнего основания конуса D",
                uiMessages,
                ref hasParseError);

            _parameters.BaseThickness = ParseParameter(
                ParameterType.BaseThickness,
                "Толщина основания T",
                uiMessages,
                ref hasParseError);

            _parameters.ConeHeight = ParseParameter(
                ParameterType.ConeHeight,
                "Высота конуса H",
                uiMessages,
                ref hasParseError);

            _parameters.SlopeAngle = ParseParameter(
                ParameterType.SlopeAngle,
                "Угол уклона конуса Alpha",
                uiMessages,
                ref hasParseError);

            _parameters.WallThickness = ParseParameter(
                ParameterType.WallThickness,
                "Толщина стенки S",
                uiMessages,
                ref hasParseError);

            bool isValid = _parameters.Validate() && !hasParseError;

            foreach (KeyValuePair<ParameterType, string> error in _parameters.Errors)
            {
                if (_parameterTextBoxes.ContainsKey(error.Key))
                {
                    _parameterTextBoxes[error.Key].BackColor = Color.LightPink;
                }

                if (!uiMessages.Contains(error.Value))
                {
                    uiMessages.Add(error.Value);
                }
            }

            warningsLabel.Text = string.Join(Environment.NewLine, uiMessages.Distinct());
            buildButton.Enabled = isValid;
        }

        /// <summary>
        /// Преобразует текст из поля ввода в вещественное число с учетом точки и запятой.
        /// </summary>
        /// <param name="type">Тип считываемого параметра.</param>
        /// <param name="parameterName">Отображаемое название параметра для текста ошибки.</param>
        /// <param name="uiMessages">Список сообщений об ошибках интерфейса.</param>
        /// <param name="hasParseError">Флаг наличия ошибки формата ввода.</param>
        /// <returns>Распознанное числовое значение или double.NaN при ошибке ввода.</returns>
        private double ParseParameter(
            ParameterType type,
            string parameterName,
            List<string> uiMessages,
            ref bool hasParseError)
        {
            TextBox textBox = _parameterTextBoxes[type];
            string rawText = textBox.Text.Trim().Replace(',', '.');

            if (string.IsNullOrEmpty(rawText))
            {
                textBox.BackColor = Color.LightPink;
                uiMessages.Add($"{parameterName}: поле не должно быть пустым");
                hasParseError = true;
                return double.NaN;
            }

            if (!double.TryParse(
                rawText,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double result))
            {
                textBox.BackColor = Color.LightPink;
                uiMessages.Add($"{parameterName}: введено некорректное числовое значение");
                hasParseError = true;
                return double.NaN;
            }

            return result;
        }

        /// <summary>
        /// Обработчик нажатия кнопки «Построить». Запускает генерацию 3D-модели в КОМПАС-3D.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void BuildButton_Click(object sender, EventArgs e)
        {
            ValidateAndUpdateUI();
            if (!buildButton.Enabled)
            {
                return;
            }

            try
            {
                buildButton.Enabled = false;
                Cursor = Cursors.WaitCursor;
                _builder.Build(_parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при построении модели в КОМПАС-3D:\n{ex.Message}",
                    "Ошибка САПР",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                ValidateAndUpdateUI();
            }
        }
    }
}

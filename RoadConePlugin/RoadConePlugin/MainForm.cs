namespace RoadConePlugin
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Globalization;
    using System.Linq;
    using System.Windows.Forms;
    using Model;
    using Wrapper;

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
                { ParameterType.MountingHoleDiameter, mountingHoleDiameterTextBox },
            };

            InitializeBaseShapeComboBox();
            FillDefaultValues();
            _isInitializing = false;
            ValidateAndUpdateUI();
        }

        /// <summary>
        /// Заполняет выпадающий список доступных форм основания дорожного конуса.
        /// </summary>
        private void InitializeBaseShapeComboBox()
        {
            baseShapeComboBox.Items.Clear();
            baseShapeComboBox.Items.Add("Квадратное");
            baseShapeComboBox.Items.Add("Восьмигранное");
            baseShapeComboBox.Items.Add("Круглое");
            baseShapeComboBox.SelectedIndex = 0;
        }

        /// <summary>
        /// Заполняет поля ввода стандартными значениями параметров по умолчанию.
        /// </summary>
        private void FillDefaultValues()
        {
            //TODO: RSDN +
            CultureInfo culture = CultureInfo.CurrentCulture;
            baseWidthTextBox.Text = _parameters.BaseWidth.ToString(culture);
            coneDiameterTextBox.Text = _parameters.ConeDiameter.ToString(culture);
            baseThicknessTextBox.Text = _parameters.BaseThickness.ToString(culture);
            coneHeightTextBox.Text = _parameters.ConeHeight.ToString(culture);
            slopeAngleTextBox.Text = _parameters.SlopeAngle.ToString(culture);
            wallThicknessTextBox.Text = _parameters.WallThickness.ToString(culture);
            baseShapeComboBox.SelectedIndex = (int)_parameters.BaseShape;
            mountingHolesCheckBox.Checked = _parameters.HasMountingHoles;
            mountingHoleDiameterTextBox.Text =
                _parameters.MountingHoleDiameter.ToString(culture);
            mountingHoleDiameterTextBox.Enabled = _parameters.HasMountingHoles;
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
        /// Обработчик выбора формы основания из выпадающего списка.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void BaseShapeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            _parameters.BaseShape = (BaseShapeType)baseShapeComboBox.SelectedIndex;
            ValidateAndUpdateUI();
        }

        /// <summary>
        /// Обработчик переключения флажка наличия крепежных отверстий.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void MountingHolesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            _parameters.HasMountingHoles = mountingHolesCheckBox.Checked;
            mountingHoleDiameterTextBox.Enabled = _parameters.HasMountingHoles;
            ValidateAndUpdateUI();
        }

        /// <summary>
        /// Считывает значения из полей, запускает валидацию и обновляет состояние формы.
        /// </summary>
        private void ValidateAndUpdateUI()
        {
            foreach (TextBox textBox in _parameterTextBoxes.Values)
            {
                textBox.BackColor = Color.White;
            }

            //TODO: RSDN +
            Dictionary<ParameterType, string> uiErrors =
                new Dictionary<ParameterType, string>();

            _parameters.BaseWidth = ParseParameter(
                ParameterType.BaseWidth,
                "Размер основания A",
                uiErrors);

            _parameters.ConeDiameter = ParseParameter(
                ParameterType.ConeDiameter,
                "Диаметр нижнего основания конуса D",
                uiErrors);

            _parameters.BaseThickness = ParseParameter(
                ParameterType.BaseThickness,
                "Толщина основания T",
                uiErrors);

            _parameters.ConeHeight = ParseParameter(
                ParameterType.ConeHeight,
                "Высота конуса H",
                uiErrors);

            _parameters.SlopeAngle = ParseParameter(
                ParameterType.SlopeAngle,
                "Угол уклона конуса Alpha",
                uiErrors);

            _parameters.WallThickness = ParseParameter(
                ParameterType.WallThickness,
                "Толщина стенки S",
                uiErrors);

            if (_parameters.HasMountingHoles)
            {
                _parameters.MountingHoleDiameter = ParseParameter(
                    ParameterType.MountingHoleDiameter,
                    "Диаметр крепежных отверстий d",
                    uiErrors);
            }

            bool hasParseError = uiErrors.Count > 0;
            bool isValid = _parameters.Validate() && !hasParseError;

            foreach (KeyValuePair<ParameterType, string> error in _parameters.Errors)
            {
                if (_parameterTextBoxes.ContainsKey(error.Key))
                {
                    _parameterTextBoxes[error.Key].BackColor = Color.LightPink;
                }

                if (!uiErrors.ContainsKey(error.Key))
                {
                    uiErrors.Add(error.Key, error.Value);
                }
            }

            warningsLabel.Text = string.Join(Environment.NewLine, uiErrors.Values.Distinct());
            buildButton.Enabled = isValid;
        }

        //TODO: RSDN +
        /// <summary>
        /// Преобразует текст из поля ввода в вещественное число с учетом точки и запятой.
        /// </summary>
        /// <param name="type">Тип считываемого параметра.</param>
        /// <param name="parameterName">Отображаемое название параметра для текста ошибки.</param>
        /// <param name="uiErrors">Словарь сообщений об ошибках интерфейса.</param>
        /// <returns>Распознанное числовое значение или double.NaN при ошибке ввода.</returns>
        private double ParseParameter(
            ParameterType type,
            string parameterName,
            Dictionary<ParameterType, string> uiErrors)
        {
            TextBox textBox = _parameterTextBoxes[type];
            string rawText = textBox.Text.Trim().Replace(',', '.');

            if (string.IsNullOrEmpty(rawText))
            {
                textBox.BackColor = Color.LightPink;
                uiErrors[type] = string.Format(
                    "{0}: поле не должно быть пустым",
                    parameterName);
                return double.NaN;
            }

            double result;
            if (!double.TryParse(
                rawText,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out result))
            {
                textBox.BackColor = Color.LightPink;
                uiErrors[type] = string.Format(
                    "{0}: введено некорректное числовое значение",
                    parameterName);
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
                    string.Format(
                        "Ошибка при построении модели в КОМПАС-3D:\n{0}",
                        ex.Message),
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

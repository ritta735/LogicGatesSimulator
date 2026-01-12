using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LogicGatesSimulator
{
    public partial class Form1 : Form
    {
        private List<LogicGate> gates = new List<LogicGate>();
        private List<InputNode> inputNodes = new List<InputNode>();
        private List<OutputNode> outputNodes = new List<OutputNode>();
        private List<Wire> wires = new List<Wire>();

        private DataGridView truthTable;
        private LogicGate selectedGate = null;
        private InputNode selectedInput = null;
        private OutputNode selectedOutput = null;
        private bool isDragging = false;
        private Point dragOffset;
        private bool isConnecting = false;
        private object connectionStart = null;
        private string connectionStartType = "";

        public Form1()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Логические Вентили - Симулятор";
            this.Size = new Size(1100, 750);
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.DoubleBuffered = true;

            CreateHeader();
            CreateToolPanel();
            CreateTruthTable();

            this.Paint += Form1_Paint;
            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;
            this.KeyDown += Form1_KeyDown;
        }

        private void CreateHeader()
        {
            Panel header = new Panel();
            header.BackColor = Color.FromArgb(30, 30, 40);
            header.Size = new Size(this.ClientSize.Width, 40);

            Label title = new Label();
            title.Text = "ЛОГИЧЕСКИЕ ВЕНТИЛИ - AND, OR, NOT";
            title.Font = new Font("Arial", 14, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.AutoSize = true;
            title.Location = new Point(15, 8);

            header.Controls.Add(title);
            this.Controls.Add(header);
        }

        private void CreateToolPanel()
        {
            Panel toolPanel = new Panel();
            toolPanel.BackColor = Color.FromArgb(50, 50, 60);
            toolPanel.Size = new Size(140, this.ClientSize.Height - 100);
            toolPanel.Location = new Point(0, 40);
            this.Controls.Add(toolPanel);

            // ИНСТРУМЕНТЫ
            Label toolsLabel = new Label();
            toolsLabel.Text = "ИНСТРУМЕНТЫ";
            toolsLabel.Font = new Font("Arial", 10, FontStyle.Bold);
            toolsLabel.ForeColor = Color.LightGray;
            toolsLabel.AutoSize = true;
            toolsLabel.Location = new Point(15, 15);
            toolPanel.Controls.Add(toolsLabel);

            string[] gateTypes = { "AND", "OR", "NOT" };
            int gateY = 45;

            for (int i = 0; i < gateTypes.Length; i++)
            {
                Button gateBtn = new Button();
                gateBtn.Text = gateTypes[i];
                gateBtn.Size = new Size(110, 30);
                gateBtn.Location = new Point(15, gateY + i * 35);
                gateBtn.BackColor = Color.FromArgb(70, 100, 180);
                gateBtn.ForeColor = Color.White;
                gateBtn.Font = new Font("Arial", 9, FontStyle.Bold);
                gateBtn.FlatStyle = FlatStyle.Flat;
                gateBtn.Tag = gateTypes[i];
                gateBtn.Click += GateButton_Click;
                toolPanel.Controls.Add(gateBtn);
            }

            // СИГНАЛЫ
            Label signalsLabel = new Label();
            signalsLabel.Text = "СИГНАЛЫ";
            signalsLabel.Font = new Font("Arial", 10, FontStyle.Bold);
            signalsLabel.ForeColor = Color.LightGray;
            signalsLabel.AutoSize = true;
            signalsLabel.Location = new Point(15, 160);
            toolPanel.Controls.Add(signalsLabel);

            Button addInputBtn = new Button();
            addInputBtn.Text = "ДОБАВИТЬ ВХОД";
            addInputBtn.Size = new Size(110, 30);
            addInputBtn.Location = new Point(15, 185);
            addInputBtn.ForeColor = Color.White;
            addInputBtn.BackColor = Color.FromArgb(70, 130, 180);
            addInputBtn.Click += (s, e) => AddInput();
            toolPanel.Controls.Add(addInputBtn);

            Button addOutputBtn = new Button();
            addOutputBtn.Text = "ДОБАВИТЬ ВЫХОД";
            addOutputBtn.Size = new Size(110, 30);
            addOutputBtn.Location = new Point(15, 220);
            addOutputBtn.ForeColor = Color.White;
            addOutputBtn.BackColor = Color.FromArgb(70, 130, 180);
            addOutputBtn.Click += (s, e) => AddOutput();
            toolPanel.Controls.Add(addOutputBtn);

            // УПРАВЛЕНИЕ
            Label controlLabel = new Label();
            controlLabel.Text = "УПРАВЛЕНИЕ";
            controlLabel.Font = new Font("Arial", 10, FontStyle.Bold);
            controlLabel.ForeColor = Color.LightGray;
            controlLabel.AutoSize = true;
            controlLabel.Location = new Point(15, 270);
            toolPanel.Controls.Add(controlLabel);

            Button connectBtn = new Button();
            connectBtn.Text = "СОЕДИНИТЬ";
            connectBtn.Size = new Size(110, 30);
            connectBtn.Location = new Point(15, 295);
            connectBtn.ForeColor = Color.White;
            connectBtn.BackColor = Color.FromArgb(80, 160, 80);
            connectBtn.Click += (s, e) => {
                isConnecting = true;
                connectionStart = null;
            };
            toolPanel.Controls.Add(connectBtn);

            Button calculateBtn = new Button();
            calculateBtn.Text = "РАССЧИТАТЬ";
            calculateBtn.Size = new Size(110, 30);
            calculateBtn.Location = new Point(15, 330);
            calculateBtn.ForeColor = Color.White;
            calculateBtn.BackColor = Color.FromArgb(70, 100, 180);
            calculateBtn.Click += (s, e) => CalculateAndShowTruthTable();
            toolPanel.Controls.Add(calculateBtn);

            Button clearBtn = new Button();
            clearBtn.Text = "ОЧИСТИТЬ ВСЁ";
            clearBtn.Size = new Size(110, 30);
            clearBtn.Location = new Point(15, 365);
            clearBtn.ForeColor = Color.White;
            clearBtn.BackColor = Color.FromArgb(180, 60, 60);
            clearBtn.Click += (s, e) => ClearAll();
            toolPanel.Controls.Add(clearBtn);
        }

        private void CreateTruthTable()
        {
            Panel tablePanel = new Panel();
            tablePanel.BackColor = Color.White;
            tablePanel.Size = new Size(this.ClientSize.Width - 150, 180);
            tablePanel.Location = new Point(140, this.ClientSize.Height - 200);
            tablePanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(tablePanel);

            Label tableLabel = new Label();
            tableLabel.Text = "ТАБЛИЦА ИСТИННОСТИ";
            tableLabel.Font = new Font("Arial", 11, FontStyle.Bold);
            tableLabel.ForeColor = Color.Black;
            tableLabel.AutoSize = true;
            tableLabel.Location = new Point(10, 10);
            tablePanel.Controls.Add(tableLabel);

            truthTable = new DataGridView();
            truthTable.Location = new Point(10, 35);
            truthTable.Size = new Size(tablePanel.Width - 20, 135);
            truthTable.BackgroundColor = Color.White;
            truthTable.BorderStyle = BorderStyle.FixedSingle;
            truthTable.GridColor = Color.LightGray;
            truthTable.ReadOnly = true;
            truthTable.RowHeadersVisible = false;
            truthTable.AllowUserToAddRows = false;
            truthTable.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            truthTable.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            truthTable.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            truthTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            truthTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

            tablePanel.Controls.Add(truthTable);
        }

        private void AddInput()
        {
            if (inputNodes.Count < 4)
            {
                int x = 150 + (inputNodes.Count % 2) * 100;
                int y = 100 + (inputNodes.Count / 2) * 100;
                inputNodes.Add(new InputNode(x, y, inputNodes.Count + 1));
                this.Invalidate();
            }
        }

        private void AddOutput()
        {
            if (outputNodes.Count < 2)
            {
                int x = 800 + (outputNodes.Count % 2) * 100;
                int y = 100 + (outputNodes.Count / 2) * 100;
                outputNodes.Add(new OutputNode(x, y, outputNodes.Count + 1));
                this.Invalidate();
            }
        }

        private void ClearAll()
        {
            gates.Clear();
            inputNodes.Clear();
            outputNodes.Clear();
            wires.Clear();
            truthTable.Columns.Clear();
            truthTable.Rows.Clear();
            isConnecting = false;
            connectionStart = null;
            this.Invalidate();
        }

        private void CalculateAndShowTruthTable()
        {
            if (inputNodes.Count == 0)
            {
                return;
            }

            truthTable.Columns.Clear();
            truthTable.Rows.Clear();

            // Столбцы для входов
            for (int i = 0; i < inputNodes.Count; i++)
            {
                truthTable.Columns.Add($"Input{i + 1}", $"Вход {i + 1}");
                truthTable.Columns[i].Width = 70;
            }

            // Столбцы для выходов
            int outputCount = outputNodes.Count > 0 ? outputNodes.Count : 1;
            for (int i = 0; i < outputCount; i++)
            {
                truthTable.Columns.Add($"Output{i + 1}", $"OUT {i + 1}");
                truthTable.Columns[inputNodes.Count + i].Width = 70;
            }

            // Генерируем все комбинации входов
            int combinations = 1 << inputNodes.Count;

            for (int i = 0; i < combinations; i++)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(truthTable);

                // Устанавливаем значения входов для этой комбинации
                int[] inputValues = new int[inputNodes.Count];
                for (int j = 0; j < inputNodes.Count; j++)
                {
                    int bit = (i >> (inputNodes.Count - 1 - j)) & 1;
                    inputValues[j] = bit;
                    row.Cells[j].Value = bit;
                }

                // ВЫЧИСЛЯЕМ ВЫХОД
                int[] outputValues = CalculateCircuit(inputValues);

                // Записываем значения выходов
                for (int j = 0; j < outputCount; j++)
                {
                    int outputValue = j < outputValues.Length ? outputValues[j] : 0;
                    row.Cells[inputNodes.Count + j].Value = outputValue;
                }

                truthTable.Rows.Add(row);
            }
        }

        private int[] CalculateCircuit(int[] inputValues)
        {
            if (gates.Count == 0)
            {
                return new int[] { inputValues.Length > 0 ? inputValues[0] : 0 };
            }

            // Сбрасываем все выходы
            foreach (var gate in gates)
            {
                gate.Output = 0;
            }

            // Устанавливаем значения входных узлов
            for (int i = 0; i < inputNodes.Count && i < inputValues.Length; i++)
            {
                inputNodes[i].Value = inputValues[i];
            }

            // Обновляем значения проводов от входных узлов
            foreach (var wire in wires)
            {
                if (wire.FromInput != null)
                {
                    wire.Value = wire.FromInput.Value;
                }
            }

            // Вычисляем схему (простая последовательная логика)
            // Вентили вычисляются в порядке их добавления
            int[] gateOutputs = new int[gates.Count];

            for (int i = 0; i < gates.Count; i++)
            {
                LogicGate gate = gates[i];
                int input1 = 0, input2 = 0;

                // Ищем соединения к этому вентилю
                foreach (var wire in wires)
                {
                    if (wire.ToGate == gate)
                    {
                        if (wire.ToInputIndex == 0) input1 = wire.Value;
                        else if (wire.ToInputIndex == 1) input2 = wire.Value;
                    }
                }

                // Если нет соединений и это первый вентиль, берем от входных узлов
                if (input1 == 0 && i == 0 && inputValues.Length > 0) input1 = inputValues[0];
                if (input2 == 0 && i == 0 && inputValues.Length > 1) input2 = inputValues[1];

                gate.Calculate(input1, input2);
                gateOutputs[i] = gate.Output;

                // Обновляем провода от этого вентиля
                foreach (var wire in wires)
                {
                    if (wire.FromGate == gate)
                    {
                        wire.Value = gate.Output;
                    }
                }
            }

            // Определяем выходные значения
            int[] result = new int[outputNodes.Count > 0 ? outputNodes.Count : 1];

            if (outputNodes.Count > 0)
            {
                for (int i = 0; i < outputNodes.Count; i++)
                {
                    result[i] = 0;
                    foreach (var wire in wires)
                    {
                        if (wire.ToOutputNode == outputNodes[i])
                        {
                            result[i] = wire.Value;
                            outputNodes[i].Value = wire.Value;
                            break;
                        }
                    }
                }
            }
            else
            {
                result[0] = gates.Count > 0 ? gates[gates.Count - 1].Output : 0;
            }

            return result;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Рабочая область
            Rectangle workArea = new Rectangle(140, 40, this.ClientSize.Width - 280, 400);
            g.FillRectangle(Brushes.White, workArea);
            g.DrawRectangle(new Pen(Color.LightGray, 2), workArea);

            g.DrawString("РАБОЧАЯ ОБЛАСТЬ", new Font("Arial", 10, FontStyle.Bold),
                        Brushes.Gray, workArea.X + 10, workArea.Y - 20);

            // Рисуем соединения
            foreach (var wire in wires)
            {
                wire.Draw(g);
            }

            // Рисуем вентили
            foreach (var gate in gates)
            {
                gate.Draw(g, gate == selectedGate);
            }

            // Рисуем входные узлы
            foreach (var input in inputNodes)
            {
                input.Draw(g, input == selectedInput);
            }

            // Рисуем выходные узлы
            foreach (var output in outputNodes)
            {
                output.Draw(g, output == selectedOutput);
            }

            // Если в режиме соединения и есть начальная точка, рисуем линию
            if (isConnecting && connectionStart != null)
            {
                Point startPoint = GetConnectionStartPoint();
                Point endPoint = this.PointToClient(Cursor.Position);

                g.DrawLine(new Pen(Color.Blue, 2), startPoint, endPoint);
            }
        }

        private Point GetConnectionStartPoint()
        {
            if (connectionStartType == "gate" && connectionStart is LogicGate gate)
            {
                return new Point(gate.X + 40, gate.Y + 30); // Центр вентиля
            }
            else if (connectionStartType == "input" && connectionStart is InputNode input)
            {
                return new Point(input.X, input.Y); // Центр входного узла
            }
            else if (connectionStartType == "output" && connectionStart is OutputNode output)
            {
                return new Point(output.X, output.Y); // Центр выходного узла
            }

            return Point.Empty;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (isConnecting)
            {
                HandleConnectionClick(e.Location);
                return;
            }

            // Обычный режим

            // Клик по входному узлу
            foreach (var input in inputNodes)
            {
                if (input.Contains(e.Location))
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        selectedInput = input;
                        selectedGate = null;
                        selectedOutput = null;
                        isDragging = true;
                        dragOffset = new Point(e.X - input.X, e.Y - input.Y);
                    }
                    else if (e.Button == MouseButtons.Right)
                    {
                        input.Toggle();
                        this.Invalidate();
                    }
                    return;
                }
            }

            // Клик по выходному узлу
            foreach (var output in outputNodes)
            {
                if (output.Contains(e.Location))
                {
                    selectedOutput = output;
                    selectedGate = null;
                    selectedInput = null;
                    isDragging = true;
                    dragOffset = new Point(e.X - output.X, e.Y - output.Y);
                    return;
                }
            }

            // Клик по вентилю
            foreach (var gate in gates)
            {
                if (gate.Contains(e.Location))
                {
                    selectedGate = gate;
                    selectedInput = null;
                    selectedOutput = null;
                    isDragging = true;
                    dragOffset = new Point(e.X - gate.X, e.Y - gate.Y);
                    return;
                }
            }

            // Клик вне элементов
            selectedGate = null;
            selectedInput = null;
            selectedOutput = null;
        }

        private void HandleConnectionClick(Point location)
        {
            // Проверяем клик по вентилю
            foreach (var gate in gates)
            {
                if (gate.Contains(location))
                {
                    if (connectionStart == null)
                    {
                        // Начало соединения от вентиля
                        connectionStart = gate;
                        connectionStartType = "gate";
                        this.Invalidate();
                    }
                    else
                    {
                        // Завершение соединения на вентиль
                        // Автоматически определяем вход (первый свободный)
                        if (connectionStartType == "gate")
                        {
                            LogicGate fromGate = (LogicGate)connectionStart;
                            if (fromGate != gate) // Нельзя соединить вентиль сам с собой
                            {
                                int inputIndex = GetFreeInputIndex(gate);
                                if (inputIndex >= 0)
                                {
                                    wires.Add(new Wire(fromGate, gate, inputIndex));
                                }
                            }
                        }
                        else if (connectionStartType == "input")
                        {
                            InputNode fromInput = (InputNode)connectionStart;
                            int inputIndex = GetFreeInputIndex(gate);
                            if (inputIndex >= 0)
                            {
                                wires.Add(new Wire(fromInput, gate, inputIndex));
                            }
                        }

                        isConnecting = false;
                        connectionStart = null;
                        this.Invalidate();
                    }
                    return;
                }
            }

            // Проверяем клик по входному узлу
            foreach (var input in inputNodes)
            {
                if (input.Contains(location))
                {
                    if (connectionStart == null)
                    {
                        // Начало соединения от входного узла
                        connectionStart = input;
                        connectionStartType = "input";
                        this.Invalidate();
                    }
                    else
                    {
                        // Нельзя соединять вход с входом
                        // Но можно соединить с вентилем или выходом
                        if (connectionStartType == "gate")
                        {
                            // Вентиль -> Вход (это неправильно, но позволим для простоты)
                            // Фактически вход будет получать значение от вентиля
                            wires.Add(new Wire((LogicGate)connectionStart, input));
                        }

                        isConnecting = false;
                        connectionStart = null;
                        this.Invalidate();
                    }
                    return;
                }
            }

            // Проверяем клик по выходному узлу
            foreach (var output in outputNodes)
            {
                if (output.Contains(location))
                {
                    if (connectionStart == null)
                    {
                        // Начало соединения от выходного узла (нелогично, но позволим)
                        connectionStart = output;
                        connectionStartType = "output";
                        this.Invalidate();
                    }
                    else
                    {
                        // Завершение соединения на выходной узел
                        if (connectionStartType == "gate")
                        {
                            wires.Add(new Wire((LogicGate)connectionStart, output));
                        }
                        else if (connectionStartType == "input")
                        {
                            wires.Add(new Wire((InputNode)connectionStart, output));
                        }

                        isConnecting = false;
                        connectionStart = null;
                        this.Invalidate();
                    }
                    return;
                }
            }

            // Клик вне элементов - отмена соединения
            if (connectionStart != null)
            {
                isConnecting = false;
                connectionStart = null;
                this.Invalidate();
            }
        }

        private int GetFreeInputIndex(LogicGate gate)
        {
            // Проверяем, какие входы уже заняты
            bool input0Used = false;
            bool input1Used = false;

            foreach (var wire in wires)
            {
                if (wire.ToGate == gate)
                {
                    if (wire.ToInputIndex == 0) input0Used = true;
                    else if (wire.ToInputIndex == 1) input1Used = true;
                }
            }

            // Для NOT всегда используем вход 0
            if (gate.Type == "NOT")
            {
                return input0Used ? -1 : 0;
            }

            // Для AND и OR возвращаем первый свободный вход
            if (!input0Used) return 0;
            if (!input1Used) return 1;

            return -1; // Все входы заняты
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                if (selectedGate != null)
                {
                    selectedGate.X = e.X - dragOffset.X;
                    selectedGate.Y = e.Y - dragOffset.Y;
                }
                else if (selectedInput != null)
                {
                    selectedInput.X = e.X - dragOffset.X;
                    selectedInput.Y = e.Y - dragOffset.Y;
                }
                else if (selectedOutput != null)
                {
                    selectedOutput.X = e.X - dragOffset.X;
                    selectedOutput.Y = e.Y - dragOffset.Y;
                }
                this.Invalidate();
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (selectedGate != null)
                {
                    gates.Remove(selectedGate);
                    wires.RemoveAll(w => w.FromGate == selectedGate || w.ToGate == selectedGate);
                    selectedGate = null;
                }
                else if (selectedInput != null)
                {
                    inputNodes.Remove(selectedInput);
                    wires.RemoveAll(w => w.FromInput == selectedInput || w.ToInput == selectedInput);
                    selectedInput = null;
                }
                else if (selectedOutput != null)
                {
                    outputNodes.Remove(selectedOutput);
                    wires.RemoveAll(w => w.ToOutputNode == selectedOutput);
                    selectedOutput = null;
                }
                this.Invalidate();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                isConnecting = false;
                connectionStart = null;
                this.Invalidate();
            }
        }

        private void GateButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                string gateType = btn.Tag as string;
                int x = 300 + (gates.Count % 3) * 150;
                int y = 150 + ((gates.Count / 3) % 3) * 100;
                gates.Add(new LogicGate(gateType, x, y));
                this.Invalidate();
            }
        }
    }

    public class Wire
    {
        public LogicGate FromGate { get; set; }
        public InputNode FromInput { get; set; }
        public InputNode ToInput { get; set; }
        public LogicGate ToGate { get; set; }
        public int ToInputIndex { get; set; }
        public OutputNode ToOutputNode { get; set; }
        public int Value { get; set; }

        // Конструктор для соединения: вентиль -> вентиль
        public Wire(LogicGate fromGate, LogicGate toGate, int toInputIndex)
        {
            FromGate = fromGate;
            FromInput = null;
            ToInput = null;
            ToGate = toGate;
            ToInputIndex = toInputIndex;
            ToOutputNode = null;
            Value = 0;
        }

        // Конструктор для соединения: вход -> вентиль
        public Wire(InputNode fromInput, LogicGate toGate, int toInputIndex)
        {
            FromGate = null;
            FromInput = fromInput;
            ToInput = null;
            ToGate = toGate;
            ToInputIndex = toInputIndex;
            ToOutputNode = null;
            Value = fromInput.Value;
        }

        // Конструктор для соединения: вентиль -> выход
        public Wire(LogicGate fromGate, OutputNode toOutput)
        {
            FromGate = fromGate;
            FromInput = null;
            ToInput = null;
            ToGate = null;
            ToInputIndex = -1;
            ToOutputNode = toOutput;
            Value = 0;
        }

        // Конструктор для соединения: вход -> выход
        public Wire(InputNode fromInput, OutputNode toOutput)
        {
            FromGate = null;
            FromInput = fromInput;
            ToInput = null;
            ToGate = null;
            ToInputIndex = -1;
            ToOutputNode = toOutput;
            Value = fromInput.Value;
        }

        // Конструктор для соединения: вентиль -> вход (специальный случай)
        public Wire(LogicGate fromGate, InputNode toInput)
        {
            FromGate = fromGate;
            FromInput = null;
            ToInput = toInput;
            ToGate = null;
            ToInputIndex = -1;
            ToOutputNode = null;
            Value = 0;
        }

        public void Draw(Graphics g)
        {
            Point start, end;

            if (FromGate != null)
            {
                start = new Point(FromGate.X + 40, FromGate.Y + 30); // Центр вентиля
            }
            else if (FromInput != null)
            {
                start = new Point(FromInput.X, FromInput.Y); // Центр входного узла
            }
            else
            {
                return;
            }

            if (ToGate != null)
            {
                if (ToGate.Type == "NOT")
                {
                    end = new Point(ToGate.X, ToGate.Y + 30); // Левый край NOT
                }
                else
                {
                    if (ToInputIndex == 0)
                        end = new Point(ToGate.X, ToGate.Y + 20); // Верхний вход
                    else
                        end = new Point(ToGate.X, ToGate.Y + 40); // Нижний вход
                }
            }
            else if (ToOutputNode != null)
            {
                end = new Point(ToOutputNode.X, ToOutputNode.Y); // Центр выходного узла
            }
            else if (ToInput != null)
            {
                end = new Point(ToInput.X, ToInput.Y); // Центр входного узла
            }
            else
            {
                return;
            }

            Pen wirePen = new Pen(Value == 1 ? Color.Green : Color.Red, 2);
            g.DrawLine(wirePen, start, end);
            wirePen.Dispose();
        }
    }

    public class LogicGate
    {
        public string Type { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Output { get; set; }

        public LogicGate(string type, int x, int y)
        {
            Type = type;
            X = x;
            Y = y;
            Output = 0;
        }

        public void Calculate(int input1, int input2)
        {
            switch (Type)
            {
                case "AND":
                    Output = (input1 == 1 && input2 == 1) ? 1 : 0;
                    break;
                case "OR":
                    Output = (input1 == 1 || input2 == 1) ? 1 : 0;
                    break;
                case "NOT":
                    Output = (input1 == 0) ? 1 : 0;
                    break;
            }
        }

        public void Draw(Graphics g, bool selected)
        {
            Rectangle rect = new Rectangle(X, Y, 80, 60);
            Color fillColor = selected ? Color.FromArgb(255, 255, 200) : Color.FromArgb(235, 245, 255);
            Color borderColor = selected ? Color.Gold : Color.FromArgb(60, 100, 160);

            using (SolidBrush brush = new SolidBrush(fillColor))
            {
                g.FillRectangle(brush, rect);
            }

            using (Pen pen = new Pen(borderColor, 2))
            {
                g.DrawRectangle(pen, rect);
            }

            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;

            g.DrawString(Type, new Font("Arial", 11, FontStyle.Bold),
                        Brushes.Black, rect, sf);

            // Выход с текущим значением
            g.FillEllipse(Brushes.Black, X + 75, Y + 30, 10, 10);
            g.FillEllipse(Output == 1 ? Brushes.LimeGreen : Brushes.Red,
                         X + 77, Y + 32, 6, 6);
        }

        public bool Contains(Point point)
        {
            return point.X >= X && point.X <= X + 80 &&
                   point.Y >= Y && point.Y <= Y + 60;
        }
    }

    public class InputNode
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Index { get; set; }
        public int Value { get; set; }

        public InputNode(int x, int y, int index)
        {
            X = x;
            Y = y;
            Index = index;
            Value = 0;
        }

        public void Draw(Graphics g, bool selected)
        {
            Color circleColor = selected ? Color.Gold : (Value == 1 ? Color.LimeGreen : Color.Red);
            int size = selected ? 35 : 30;
            int offset = selected ? 17 : 15;

            using (SolidBrush brush = new SolidBrush(circleColor))
            {
                g.FillEllipse(brush, X - offset, Y - offset, size, size);
            }

            g.DrawEllipse(Pens.Black, X - offset, Y - offset, size, size);

            g.DrawString($"IN {Index}", new Font("Arial", 10, FontStyle.Bold),
                        Brushes.Black, X - 20, Y - 45);

            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;

            g.DrawString(Value.ToString(), new Font("Arial", 12, FontStyle.Bold),
                        Brushes.White, new Rectangle(X - offset, Y - offset, size, size), sf);
        }

        public void Toggle()
        {
            Value = Value == 0 ? 1 : 0;
        }

        public bool Contains(Point point)
        {
            int distance = (int)Math.Sqrt(Math.Pow(point.X - X, 2) + Math.Pow(point.Y - Y, 2));
            return distance <= 20;
        }
    }

    public class OutputNode
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Index { get; set; }
        public int Value { get; set; }

        public OutputNode(int x, int y, int index)
        {
            X = x;
            Y = y;
            Index = index;
            Value = 0;
        }

        public void Draw(Graphics g, bool selected)
        {
            Color circleColor = selected ? Color.Gold : (Value == 1 ? Color.LimeGreen : Color.Red);
            int size = selected ? 35 : 30;
            int offset = selected ? 17 : 15;

            using (SolidBrush brush = new SolidBrush(circleColor))
            {
                g.FillEllipse(brush, X - offset, Y - offset, size, size);
            }

            g.DrawEllipse(Pens.Black, X - offset, Y - offset, size, size);

            g.DrawString($"OUT {Index}", new Font("Arial", 10, FontStyle.Bold),
                        Brushes.Black, X - 20, Y + 25);

            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;

            g.DrawString(Value.ToString(), new Font("Arial", 12, FontStyle.Bold),
                        Brushes.White, new Rectangle(X - offset, Y - offset, size, size), sf);
        }

        public bool Contains(Point point)
        {
            int distance = (int)Math.Sqrt(Math.Pow(point.X - X, 2) + Math.Pow(point.Y - Y, 2));
            return distance <= 20;
        }
    }
}
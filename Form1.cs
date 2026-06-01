namespace laba_5
{
    public partial class Form1 : Form
    {
        // Глобальні змінні (стан програми)
        Bitmap buffer;        // "Невидиме полотно" для подвійної буферизації
        Graphics gBuffer;     // Інструмент для малювання на невидимому полотні
        int step = 0;         // Лічильник кадрів (час) для анімації
        int currentTask = 0;  // Номер обраного завдання (0-3)
        Random rnd = new Random(); // Генератор випадкових чисел для кліпання ока
        int framesUntilNextBlink = 60; // Таймер зворотного відліку до наступного кліпання
        int currentBlinkProgress = -1; // Фаза кліпання (-1 означає, що око відкрите)
        Color selectedColor = Color.Black; // Колір, обраний користувачем через палітру

        public Form1()
        {
            InitializeComponent();

            // Налаштування інтерфейсу та PictureBox
            tableLayoutPanel1.Controls.Add(pictureBox1, 1, 0);
            tableLayoutPanel1.SetRowSpan(pictureBox1, 5);
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Visible = true;
            pictureBox1.BackColor = Color.White;

            comboBox1.SelectedIndex = 0; // За замовчуванням вибрано перше завдання
            timer1.Enabled = false;      // Таймер спочатку вимкнений

            InitBuffer(); // Створюємо буфер при запуску
        }

        // Метод для створення подвійного буфера
        private void InitBuffer()
        {
            if (pictureBox1.Width > 0 && pictureBox1.Height > 0)
            {
                // Створюємо картинку розміром з екран
                buffer = new Bitmap(pictureBox1.Width, pictureBox1.Height);
                gBuffer = Graphics.FromImage(buffer);
                // Вмикаємо згладжування ліній (антиаліасинг)
                gBuffer.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // Кнопка вибору кольору
        private void button1_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedColor = colorDialog1.Color; // Зберігаємо обраний колір
            }
        }

        // Якщо користувач розтягує вікно, перестворюємо буфер під новий розмір
        private void Form1_Resize(object sender, EventArgs e)
        {
            InitBuffer();
        }

        // Головний цикл програми (спрацьовує кожен кадр анімації)
        private void timer1_Tick(object sender, EventArgs e)
        {
            // Перевірка, чи не зламався буфер
            if (buffer == null || buffer.Width != pictureBox1.Width || buffer.Height != pictureBox1.Height)
            {
                InitBuffer();
            }

            if (buffer == null) return;

            gBuffer.Clear(Color.White); // Очищаємо попередній кадр білим кольором

            // Вибираємо, що малювати залежно від випадаючого списку
            switch (currentTask)
            {
                case 0:
                    DrawStaticShapes(); // Малюємо 4 статичні фігури
                    break;
                case 1:
                    // Рахуємо розмір пташки відносно розміру екрану
                    float birdSize = Math.Min(buffer.Width, buffer.Height) * 0.25f;
                    DrawBird(gBuffer, buffer.Width / 2f - birdSize / 2f, buffer.Height / 2f, birdSize);
                    break;
                case 2:
                    DrawAnimatedSquare(gBuffer, step); // Малюємо квадрат, що крутиться
                    break;
                case 3:
                    DrawAnimatedEye(gBuffer, step); // Малюємо літаюче око
                    break;
            }

            // Показуємо готовий кадр на екрані
            pictureBox1.Image = buffer;
            pictureBox1.Invalidate();
            step++; // Збільшуємо лічильник кадрів
            this.Text = "Кадр: " + step; // Виводимо номер кадру в заголовок вікна
        }

        // Завдання 0: Статичні фігури
        private void DrawStaticShapes()
        {
            float w = pictureBox1.Width;
            float h = pictureBox1.Height;

            // Вираховуємо відступи (5%) та проміжки (10%)
            float marginX = w * 0.05f;
            float marginY = h * 0.05f;
            float gapX = w * 0.1f;
            float gapY = h * 0.1f;

            // Вираховуємо розмір однієї "комірки" для фігури
            float shapeW = (w - 2 * marginX - gapX) / 2;
            float shapeH = (h - 2 * marginY - gapY) / 2;

            // Координати центрів рядків та країв колонок
            float centerY1 = marginY + shapeH / 2;
            float centerY2 = h - marginY - shapeH / 2;
            float xCol1 = marginX;
            float xCol2 = marginX + shapeW + gapX;

            // Динамічна товщина пензля залежно від розміру вікна
            float penWidth = Math.Max(1, Math.Min(w, h) / 200f);

            using (Pen pen = new Pen(selectedColor, penWidth))
            using (SolidBrush brush = new SolidBrush(selectedColor))
            {
                // 1. Трапеція (верхній лівий кут)
                PointF[] trapezoid = {
                    new PointF(xCol1 + shapeW * 0.2f, centerY1 - shapeH * 0.3f),
                    new PointF(xCol1 + shapeW * 0.8f, centerY1 - shapeH * 0.3f),
                    new PointF(xCol1 + shapeW * 1.0f, centerY1 + shapeH * 0.3f),
                    new PointF(xCol1 + shapeW * 0.0f, centerY1 + shapeH * 0.3f)
                };
                gBuffer.DrawPolygon(pen, trapezoid);

                // 2. Зірка (верхній правий кут)
                float R = Math.Min(shapeW, shapeH) * 0.45f;
                PointF[] starPoints = GetStarPoints(xCol2 + shapeW / 2, centerY1, R, R * 0.4f);
                gBuffer.DrawPolygon(pen, starPoints);

                // 3. Еліпс (нижній лівий кут)
                float ellW = shapeW * 0.9f;
                float ellH = shapeH * 0.6f;
                gBuffer.FillEllipse(brush, xCol1 + (shapeW - ellW) / 2, centerY2 - ellH / 2, ellW, ellH);
                gBuffer.DrawEllipse(pen, xCol1 + (shapeW - ellW) / 2, centerY2 - ellH / 2, ellW, ellH);

                // 4. Сектор (шматок піци, нижній правий кут)
                float pieSize = Math.Min(shapeW, shapeH) * 0.8f;
                gBuffer.DrawPie(pen, xCol2 + (shapeW - pieSize) / 2, centerY2 - pieSize / 2, pieSize, pieSize, 0, 120);
            }
        }

        // Допоміжний метод: розрахунок 10 точок для малювання зірки
        private PointF[] GetStarPoints(float x0, float y0, float R, float r)
        {
            PointF[] points = new PointF[10];
            double angle = -Math.PI / 2; // Починаємо малювати з верхньої точки (12 годин)
            for (int i = 0; i < 10; i++)
            {
                // Чергуємо зовнішній та внутрішній радіус
                float currentR = (i % 2 == 0) ? R : r;
                points[i] = new PointF(
                    x0 + (float)(currentR * Math.Cos(angle)),
                    y0 + (float)(currentR * Math.Sin(angle))
                );
                angle += Math.PI / 5; // Зсуваємо кут для наступної точки
            }
            return points;
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        // Кнопка "Старт / Стоп" (запуск і зупинка анімації)
        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Enabled = !timer1.Enabled;

            if (timer1.Enabled)
            {
                button2.Text = "Стоп";
            }
            else
            {
                button2.Text = "Старт";
            }
        }

        // Завдання 1: Малювання пташки
        private void DrawBird(Graphics g, float x, float y, float size)
        {
            float s = size / 100f; // Коефіцієнт масштабування (s)

            float penWidth = Math.Max(1, Math.Min(buffer.Width, buffer.Height) / 150f);

            using (Pen pen = new Pen(Color.Black, penWidth))
            {
                // Робимо так, щоб кути фігур були заокругленими, а не гострими
                pen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;

                // Верхнє крило
                PointF[] upperWing = {
                    new PointF(x + 40*s, y - 10*s),
                    new PointF(x + 10*s, y - 60*s),
                    new PointF(x + 35*s, y - 25*s)
                };
                g.FillPolygon(Brushes.DarkBlue, upperWing);
                g.DrawPolygon(pen, upperWing);

                // Нижнє крило
                PointF[] lowerWing = {
                    new PointF(x + 40*s, y + 10*s),
                    new PointF(x + 10*s, y + 60*s),
                    new PointF(x + 35*s, y + 25*s)
                };
                g.FillPolygon(Brushes.DarkBlue, lowerWing);
                g.DrawPolygon(pen, lowerWing);

                // Хвіст
                PointF[] tail = {
                    new PointF(x, y),
                    new PointF(x - 40*s, y - 25*s),
                    new PointF(x - 15*s, y),
                    new PointF(x - 40*s, y + 25*s),
                    new PointF(x, y)
                };
                g.FillPolygon(Brushes.DarkBlue, tail);
                g.DrawPolygon(pen, tail);

                // Верхня частина тулуба
                PointF[] upperBody = {
                    new PointF(x + 80*s, y),
                    new PointF(x + 70*s, y - 8*s),
                    new PointF(x + 40*s, y - 15*s),
                    new PointF(x, y - 5*s),
                    new PointF(x, y),
                    new PointF(x + 40*s, y + 15*s),
                    new PointF(x + 70*s, y + 8*s)
                };
                g.FillPolygon(Brushes.DarkBlue, upperBody);
                g.DrawPolygon(pen, upperBody);

                // Нижнє (біле) черевце
                PointF[] lowerBody = {
                    new PointF(x + 70*s, y + 8*s),
                    new PointF(x + 40*s, y + 15*s),
                    new PointF(x, y)
                };
                g.FillPolygon(Brushes.White, lowerBody);
                g.DrawPolygon(pen, lowerBody);

                // Око (маленький кружечок)
                g.FillEllipse(Brushes.Black, x + 72 * s, y - 2 * s, 6 * s, 6 * s);

                // Дзьоб (малюється останнім, щоб бути "зверху")
                PointF[] beak = {
                    new PointF(x + 80*s, y - 2*s),
                    new PointF(x + 90*s, y),
                    new PointF(x + 80*s, y + 2*s)
                };
                g.FillPolygon(Brushes.Orange, beak);
                g.DrawPolygon(pen, beak);
            }
        }

        // Завдання 2: Пульсуючий квадрат
        private void DrawAnimatedSquare(Graphics g, int currentStep)
        {
            float cx = buffer.Width / 2f; // Центр X
            float cy = buffer.Height / 2f; // Центр Y

            // Логіка пульсації (від 0.0 до 0.99 і знову скидання)
            int loopFrames = 100;
            float progress = (currentStep % loopFrames) / (float)loopFrames;

            float maxRadius = Math.Min(buffer.Width, buffer.Height) / 1.5f;

            // Поточний розмір квадрата
            float currentRadius = 1f + (progress * maxRadius);

            // Кут обертання (збільшується з часом)
            double angleOffset = currentStep * 0.05;

            PointF[] squarePoints = new PointF[4];
            for (int i = 0; i < 4; i++)
            {
                // Розраховуємо кут для кожного з 4 кутів
                double angle = angleOffset + (i * Math.PI / 2) + (Math.PI / 4);

                // Знаходимо координати X та Y кута через синус і косинус
                squarePoints[i] = new PointF(
                    cx + (float)(currentRadius * Math.Cos(angle)),
                    cy + (float)(currentRadius * Math.Sin(angle))
                );
            }

            // Малюємо знайдений квадрат
            using (Pen p = new Pen(Color.Black, 2))
            using (SolidBrush b = new SolidBrush(selectedColor))
            {
                g.FillPolygon(b, squarePoints);
                g.DrawPolygon(p, squarePoints);
            }
        }

        // Завдання 3: Анімоване літаюче око
        private void DrawAnimatedEye(Graphics g, int currentStep)
        {
            float cxBase = buffer.Width / 2f;
            float cyBase = buffer.Height / 2f;
            float pathAmpX = buffer.Width * 0.35f;
            float pathAmpY = buffer.Height * 0.25f;

            // Траєкторія вісімки (Ліссажу): по вертикалі швидкість удвічі більша (2*t)
            double t = currentStep * 0.05;
            float cx = cxBase + pathAmpX * (float)Math.Sin(t);
            float cy = cyBase + pathAmpY * (float)Math.Sin(2 * t);

            float scleraW = Math.Min(buffer.Width, buffer.Height) * 0.3f;
            float scleraH = scleraW * 0.5f;

            // Логіка таймера для моргання
            if (currentBlinkProgress == -1)
            {
                framesUntilNextBlink--; // Зменшуємо час до моргання
                if (framesUntilNextBlink <= 0)
                {
                    currentBlinkProgress = 0; // Починаємо моргати
                }
            }

            // Розрахунок того, наскільки зараз закрите око
            float blinkFactor = 0f;
            if (currentBlinkProgress >= 0)
            {
                currentBlinkProgress++;
                if (currentBlinkProgress <= 20)
                {
                    // Моргання триває 20 кадрів (туди й назад)
                    blinkFactor = 1f - (Math.Abs(currentBlinkProgress - 10) / 10f);
                }
                else
                {
                    // Закінчили моргати, задаємо випадковий час до наступного разу
                    currentBlinkProgress = -1;
                    framesUntilNextBlink = rnd.Next(30, 150);
                }
            }

            // На скільки пікселів опускається повіка
            float eyelidDrop = (scleraH / 2f) * blinkFactor;

            // Створюємо шлях (фігуру ока) для маски відсікання
            System.Drawing.Drawing2D.GraphicsPath eyePath = new System.Drawing.Drawing2D.GraphicsPath();
            eyePath.AddEllipse(cx - scleraW / 2f, cy - scleraH / 2f, scleraW, scleraH);

            // ВСТАНОВЛЮЄМО МАСКУ: тепер малюється ТІЛЬКИ всередині еліпса ока
            g.SetClip(eyePath);

            // Білок ока
            g.FillRectangle(Brushes.LightGray, cx - scleraW / 2f, cy - scleraH / 2f, scleraW, scleraH);

            // Розраховуємо видиму (відкриту) частину ока з урахуванням опущеної повіки
            float openY = cy - scleraH / 2f + eyelidDrop;
            float openH = Math.Max(0, scleraH - 2f * eyelidDrop);

            if (openH > 0)
            {
                g.FillRectangle(Brushes.White, cx - scleraW / 2f, openY, scleraW, openH);

                // Оновлюємо маску, щоб зіниця малювалась тільки у відкритій частині ока
                g.SetClip(new RectangleF(cx - scleraW / 2f, openY, scleraW, openH), System.Drawing.Drawing2D.CombineMode.Intersect);

                // Райдужка (коричнева) та зіниця (чорна)
                float irisR = scleraH * 0.45f;
                float pupilR = irisR * 0.5f;

                g.FillEllipse(Brushes.Brown, cx - irisR, cy - irisR, irisR * 2f, irisR * 2f);
                using (Pen p = new Pen(Color.Black, 2f))
                {
                    g.DrawEllipse(p, cx - irisR, cy - irisR, irisR * 2f, irisR * 2f);
                }
                g.FillEllipse(Brushes.Black, cx - pupilR, cy - pupilR, pupilR * 2f, pupilR * 2f);

                // Блік (світла цятка на оці)
                float glare = pupilR * 0.6f;
                g.FillEllipse(Brushes.White, cx + pupilR * 0.3f, cy - pupilR * 0.6f, glare, glare);
            }

            // Повертаємо маску до всього еліпса ока (для ліній повік)
            g.SetClip(eyePath, System.Drawing.Drawing2D.CombineMode.Replace);

            using (Pen p = new Pen(Color.Black, Math.Max(2f, scleraW * 0.01f)))
            {
                // Малюємо лінії зімкнення повік (якщо око напівзакрите)
                if (openH > 0 && openH < scleraH)
                {
                    g.DrawLine(p, cx - scleraW / 2f, openY, cx + scleraW / 2f, openY);
                    g.DrawLine(p, cx - scleraW / 2f, openY + openH, cx + scleraW / 2f, openY + openH);
                }
                else if (openH <= 0)
                {
                    // Повністю закрите око - одна лінія
                    g.DrawLine(p, cx - scleraW / 2f, cy, cx + scleraW / 2f, cy);
                }
            }

            // ВИМИКАЄМО МАСКУ: далі малюємо без обмежень
            g.ResetClip();

            using (Pen p = new Pen(Color.Black, Math.Max(2f, scleraW * 0.01f)))
            {
                // Контур ока
                g.DrawEllipse(p, cx - scleraW / 2f, cy - scleraH / 2f, scleraW, scleraH);

                // Вії
                int lashCount = 7;
                float lashLength = scleraW * 0.15f;
                for (int i = 1; i <= lashCount; i++)
                {
                    // Розподіляємо вії по дузі
                    double angle = Math.PI - (i * Math.PI / (lashCount + 1));

                    // Розраховуємо базу вії (враховуючи, що вона опускається разом з повікою)
                    float currentLashBaseY = (cy - scleraH / 2f) + eyelidDrop;
                    float lashBaseX = cx + (scleraW / 2f) * (float)Math.Cos(angle);
                    float adjustedBaseY = currentLashBaseY - (scleraH / 2f - eyelidDrop) * (float)Math.Sin(angle);

                    // Кінець вії
                    float lashEndX = lashBaseX + lashLength * (float)Math.Cos(angle);
                    float lashEndY = adjustedBaseY - lashLength * (float)Math.Sin(angle);

                    g.DrawLine(p, lashBaseX, adjustedBaseY, lashEndX, lashEndY);
                }
            }
        }

        // Обробник випадаючого списку (зміна завдання)
        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            currentTask = comboBox1.SelectedIndex; // Оновлюємо номер завдання
            step = 0; // Скидаємо лічильник кадрів

            // Примусово малюємо перший кадр нового завдання
            timer1_Tick(null, null);
        }
    }
}
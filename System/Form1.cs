using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

using System.Runtime.InteropServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Runtime.Serialization;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using static TXTEDIT1.Form1;
using System.Xml.Linq;
using System.Reflection;
using LUTextEditor;


namespace TXTEDIT1
{
    public partial class Form1 : Form
    {

        public class Course
        {
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public string PathIcon { get; set; } = "icon.png";  // фиксированное имя!
            public List<Lesson> Lessons { get; set; } = new List<Lesson>();
        }

        public class Lesson
        {
            public string Title { get; set; }
            public List<string> Content { get; set; } = null;
            public object Video { get; set; } = null;
            public Lesson(string title, List<string> content)
            {
                Title = title;
                Content = new List<string>(content);
            }
        }

        public class JsonCourseSerializer
        {
            public string Serialize(Course course)
            {
                var jsonSettings = new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver(),
                    Formatting = Formatting.Indented
                };

                return JsonConvert.SerializeObject(course, jsonSettings);
            }
        }


        const string Header = "Learning Unity Text Editor";
        readonly Color colorStep = Color.FromArgb(255, 0, 0, 255);
        readonly Color colorImg = Color.FromArgb(255, 0, 128, 0);
        readonly Color colorCode = Color.FromArgb(255, 35, 120, 161);
        readonly Color colorCode2 = Color.FromArgb(255, 66, 129, 254);
        readonly Color colorLes = Color.FromArgb(255, 0, 0, 255); //Color.FromArgb(255, 176, 2, 219);
        readonly Color colorComm = Color.FromArgb(255, 234, 63, 247);
        readonly Color colorSet = Color.FromArgb(255, 164, 21, 21);
        readonly Color colorText = Color.FromArgb(255, 0, 0, 0);
        readonly Color colorError = Color.Red;

        string TXTFileName = "";
        string JSONFileName = "";
        string ImageDir = "";

        bool SelectionChangedAvailable = false;

        public Form1()
        {
            InitializeComponent();
            file1.DropDown.ShowItemToolTips = false;
            edit1.DropDown.ShowItemToolTips = false;
            format1.DropDown.ShowItemToolTips = false;
            textBox1.HideSelection = false;
            timer1_Tick(this, null);

        }

        private void exit1_Click(object sender, EventArgs e)
        {
            Close();
        }


        public void GoToLineAndSetRed(int lineNumber)
        {
            if (lineNumber < 0 || lineNumber >= textBox1.Lines.Length)
                return;

            int firstCharIndex = 0;
            for (int i = 0; i < lineNumber; i++)
                firstCharIndex += textBox1.Lines[i].Length + 1;


            // Получаем индекс первого символа в строке
            // int firstCharIndex = textBox1.GetFirstCharIndexFromLine(lineNumber);

            // Получаем длину строки
            string line = textBox1.Lines[lineNumber];
            int lineLength = line?.Length ?? 0;

            // Выделяем всю строку
            textBox1.Select(firstCharIndex, lineLength);
            textBox1.SelectionColor = colorError;
            textBox1.SelectionLength = 0;

            // Прокручиваем к выделению
            textBox1.ScrollToCaret();
        }




        string ErrorMessage = "";
        int ErrorInd = 0;




        void Error(string message)
        {
            ErrorMessage = message;
            splitContainer1.Visible = true;
            GoToLineAndSetRed(ErrorInd);
            error1.Visible = true;
            error10.Visible = true;
            hint1.Text = ErrorMessage;
            splitContainer1.SplitterDistance++;  // для предотвращения появления артефактов в компоненте textBox1
            splitContainer1.SplitterDistance--;
            throw new Exception();
        }

        void AddPar(List<string> content, StringBuilder par)
        {
            if (par.Length > 0)
            {
                content.Add(par.ToString());
                par.Clear();
            }
        }

        int SetColor(int start, int len, Color color, string s)
        // Изменяет цвет и, при необходимости, обновляет содержимое строки и возвращает новую длину строки.
        {
            textBox1.SelectionStart = start;
            textBox1.SelectionLength = len;
            if (s != "" && s != textBox1.SelectedText)
            {
                // MessageBox.Show('[' + textBox1.SelectedText + "] --> [" + s + ']');
                textBox1.SelectedText = s;
                textBox1.SelectionStart = start;
                len = s.Length;
                textBox1.SelectionLength = len;
            }
            textBox1.SelectionColor = color;
            return len;
        }

        // Изменение управляющих команд:
        // Главное: каждая команда завершается символом "=", кроме варианта команды Code, ЗАВЕРШАЮЩЕЙ фрагмент программного кода.
        // Поскольку команда PathIcon должна иметь фиксированное значение icon.png, данная команда удалена.
        // Добавлена команда Step=, определяющая подраздел урока: очередной "шаг" в реализации проекта.
        // Команды Img=, Step=, Code= автоматически снабжаются двойной нумерацией вида dd-dd, где первое число - номер урока (от 1),
        //    а второе число - порядковый номер данного элемента в пределах урока (от 1). Важным исключением является команда Img,
        //    для которой после символа "=" может указываться ИМЯ графического файла. Однако при сохранении исходного файла
        //    автоматически выполняется переименование этого файла в соответствии с форматом dd-dd.
        // Важно, что нумерация рисунков в именах файлов начинается от 1 (как в тексте), а индексы в итоговом json-файле должны начинаться от 0!
        // Команда Lesson= автоматически снабжается номером урока в формате dd.
        // Еще одна особенность: теперь команды Img=, Step= и Code= могут быть снабжены дополнительными заголовками, которые указываются
        //    в конце данной строки (они располагаются после раздела с нумерацией). Если дополнительные заголовки отсутствуют,
        //    то после иллюстрации выводится текст "Рис. 1.1", перед кодом "Листинг 1.1", на позиции шага "Шаг 1.1". Если дополнительные
        //    заголовки определены, то они добавляются после указанного текста.
        // Для заголовка Шаг используется стиль H2, для заголовков Рис и Листинг используется стиль Title.
        // Если в начальной части исходного файла присутствует команда Lang=en, то подписи к рисункам, кодам и шагам изменяются: "Fig.", "Listing", "Step".
        // При отсутствии этой команды или при ее значении Lang=ru используются приведенные выше русские названия.

        void ProcessJSONFile()
        {
            try
            {
                Course course = JsonConvert.DeserializeObject<Course>(File.ReadAllText(JSONFileName));
                StreamWriter sw = new StreamWriter(TXTFileName);
                sw.WriteLine($"From JSON: \"{JSONFileName}\"");
                sw.WriteLine($"============================================================");
                sw.WriteLine($"CourseTitle={course.Title}");
                sw.WriteLine($"Description={course.Description}");
                //sw.WriteLine($"CourseIcon={course.PathIcon}");
                sw.WriteLine($"Lang={(Regex.IsMatch(course.Description, "[А-Яа-я]") ? "ru" : "en")}");
                bool isCode = false;
                Regex regexScript = new Regex("<style=\"Script\">(.*)</style>");
                Regex regexStep = new Regex(@"<style=""H2"">(Шаг|Step) \d{1,2}\.\d{1,2}(.*)</style>");
                Regex regexTitleCode = new Regex(@"<style=""Title"">(Листинг|Listing) \d{1,2}\.\d{1,2}(.*)</style>");
                Regex regexTitleImg = new Regex(@"<style=""Title"">(Рис\.|Fig\.) \d{1,2}\.\d{1,2}(.*)</style>");
                int lnum = 0, step = 0, img = 0, code = 0;
                string lstr = "", titleCode = "";
                foreach (var les in course.Lessons)
                {
                    lstr = $"{++lnum:d2}";
                    step = 0;
                    img = 0;
                    code = 0;
                    sw.WriteLine($"%============================================================");
                    sw.WriteLine($"Lesson=L{lstr} {les.Title}");
                    sw.WriteLine($"%============================================================");
                    for (int i = 0; i < les.Content.Count; i++)
                    {
                        string s = les.Content[i].Trim();
                        if (s.Length == 0)
                            continue;
                        if (s.StartsWith("<style=\"H2\">"))
                            sw.WriteLine($"Step={lstr}-{++step:d2} {regexStep.Match(s).Groups[2].Value.Trim(' ', '.')}");
                        else if (s.StartsWith("<style=\"Title\">"))
                        {
                            var m = regexTitleCode.Match(s);
                            if (m.Success)
                                titleCode = m.Groups[2].Value.Trim(' ', '.');
                            else
                            {
                                m = regexTitleImg.Match(s);
                                if (m.Success)
                                    continue; // эту строку (подпись к рисунку) мы обработали при анализе предыдущей строки (самого рисунка)!
                            }
                        }
                        else if (s.StartsWith("<style=\"Script\">"))
                        {
                            if (!isCode)
                            {
                                isCode = true;
                                sw.WriteLine($"Code={lstr}-{++code:d2} {titleCode}");
                                titleCode = "";
                            }
                            sw.WriteLine(regexScript.Match(s).Groups[1].Value);
                        }
                        else
                        {
                            if (isCode)
                            {
                                isCode = false;
                                sw.WriteLine("Code");
                                sw.WriteLine();
                            }
                            if (s.StartsWith("<style=\"Sprite\">"))
                            {
                                s = $"Img={lstr}-{++img:d2} ";
                                if (i < les.Content.Count - 1)
                                {
                                    var m = regexTitleImg.Match(les.Content[i + 1]); // приходится заглядывать вперед,
                                                                                     // так как подпись к рисунку располагается ПОСЛЕ рисунка!
                                    if (m.Success)                                 // проверка выполняется "на всякий случай"    
                                        s += m.Groups[2].Value.Trim(' ', '.');
                                }
                            }
                            sw.WriteLine(s);
                            sw.WriteLine();
                        }
                    }
                    if (isCode)
                    {
                        isCode = false;
                        sw.WriteLine("Code");
                        sw.WriteLine();
                    }
                }

                sw.Close();
                //hint1.Text = $"{TXTFileName} is created";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERROR: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        Regex regexNumber = new Regex(@"^\d\d-\d\d");
        Regex regexImageNumber = new Regex(@"^Img= *(\d\d-\d\d)"); // ищем с начала строки, чтобы учесть возможные пробелы
                                                                   // и правильно определить начальную позицию
        Regex regexLessonNumber = new Regex(@"^L\d\d");



        string ExtractData(string s, int les, int num, out string res)
        {
            string s0 = s.Substring(s.IndexOf("=") + 1).Trim('.', ' ');
            if (regexNumber.IsMatch(s0))
                s0 = s0.Substring(5).Trim('.', ' ');
            res = $"{s.Substring(0, s.IndexOf("="))}={les:d2}-{num:d2}";
            if (s0 != "")
            {
                res += " " + s0;
                s0 = ". " + s0;
            }
            return s0;

        }

        class ImagePair
        {
            public int StartPos;
            public string CurName;
            public string ReqName;
            public ImagePair(int startPos, string curName, string reqName)
            {
                StartPos = startPos; // индекс начала строки, содержащей Img= и имя файла
                                     // (ВОЗМОЖНО, отделенное от Img= несколькими пробелами!)
                CurName = curName;
                ReqName = reqName;
            }
        }

        string ImageFile(string name)
        {
            return Path.Combine(ImageDir, name + ".png");
        }

        string ExtractImageName(string s)
        {
            return regexNumber.Match(s.Substring(s.IndexOf("=") + 1).Trim('.', ' ')).Value;
        }

        List<ImagePair> Images = new List<ImagePair>();
        SortedSet<string> ImageSet = new SortedSet<string>(); // используется для выявления повторных указаний одного и того же графического файла

        string ExtractImageData(string s, int start, int les, int num)
        {
            string s0 = s.Substring(s.IndexOf("=") + 1).Trim('.', ' ');
            var m = regexImageNumber.Match(s).Groups[1];
            Images.Add(new ImagePair(start + m.Index, m.Value, $"{les:d2}-{num:d2}"));
            if (m.Success)
                s0 = s0.Substring(5).Trim('.', ' ');
            if (s0 != "")
                s0 = ". " + s0;
            return s0;
        }


        string ExtractLessonData(string s, int les, out string res)
        {

            string s0 = s.Substring(s.IndexOf("=") + 1).Trim('.', ' ');
            if (regexLessonNumber.IsMatch(s0))
                s0 = s0.Substring(3).Trim('.', ' ');
            res = $"{s.Substring(0, s.IndexOf("="))}=L{les:d2} {s0}";
            return s0;

        }


        void ProcessTXTFile()
        {
            textBox1.SelectionChanged -= textBox1_SelectionChanged;
            SelectionChangedAvailable = false;
            try
            {
                Course course = new Course();
                ErrorMessage = "";
                ErrorInd = -1;
                bool inCode = false;
                int spriteNum = 0;
                int codeNum = 0;
                int stepNum = 0;
                int lessonNum = 0;
                string title = "";
                StringBuilder par = new StringBuilder(1000);
                List<string> content = new List<string>();
                int selectionStart = textBox1.SelectionStart;
                int selectionLength = textBox1.SelectionLength;
                int sStart = 0;
                int sLen = 0;
                int Lang = 0; //Lang == 0 - russian, == 1 - english
                string[] ImgName = { "Рис. ", "Fig. " };
                string[] StepName = { "Шаг ", "Step " };
                string[] CodeName = { "Листинг ", "Listing " };
                splitContainer1.Visible = false;

                textBox1.Select(0, textBox1.Text.Length);
                textBox1.SelectionColor = colorText;
                textBox1.SelectionLength = 0;

                Images.Clear();
                ImageSet.Clear();

                foreach (var s0 in textBox1.Lines)
                {
                    ErrorInd++;
                    sLen = textBox1.Lines[ErrorInd].Length;
                    string s = s0;
                    if (s.StartsWith("Lesson="))
                    {
                        if (lessonNum > 0)
                        {
                            AddPar(content, par);
                            if (content.Count == 0)
                                Error($"ERROR: Empty content for the Lesson {lessonNum}");
                            if (inCode)
                                Error($"ERROR: The previous \"Code=\" is not closed");
                            course.Lessons.Add(new Lesson(title, content));
                            //Console.WriteLine($"Lesson {lessonNum} - OK (figures: {spriteIndex})");
                            spriteNum = 0;
                            codeNum = 0;
                            stepNum = 0;
                            inCode = false;
                            content.Clear();
                        }
                        else
                        {
                            if (course.Title == "")
                                Error($"ERROR: Property \"CourseTitle=\" is absent or empty");
                            if (course.Description == "")
                                Error($"ERROR: Property \"Description=\" is absent or empty");
                            //if (course.PathIcon == "")
                            //    Error($"ERROR: Property \"CourseIcon:\" is absent or empty");
                        }
                        lessonNum++;
                        title = ExtractLessonData(s, lessonNum, out string newS);
                        if (title.Length == 0)
                            Error($"ERROR: Empty title for the Lesson {lessonNum}");
                        sLen = SetColor(sStart, sLen, colorLes, newS);

                    }
                    else if (s.TrimEnd() == "Code")
                    {
                        if (lessonNum == 0)
                            Error($"ERROR: \"Code\" before the first lesson");
                        SetColor(sStart, sLen, colorCode2, s);
                        if (!inCode)
                            Error($"ERROR: The previous \"Code=\" is not closed");
                        SetColor(sStart, sLen, colorCode2, s);
                        content.Add("");
                        inCode = false;
                    }
                    else if (s.StartsWith("Code="))
                    {
                        if (lessonNum == 0)
                            Error($"ERROR: \"Code=\" before the first lesson");
                        SetColor(sStart, sLen, colorCode2, s);
                        if (!inCode)
                            AddPar(content, par);
                        else
                            Error($"ERROR: The previous \"Code=\" is not closed");
                        content.Add("");
                        codeNum++;
                        content.Add($"<style=\"Title\">{CodeName[Lang]}{lessonNum}.{codeNum}{ExtractData(s, lessonNum, codeNum, out string newS)}</style>");
                        sLen = SetColor(sStart, s0.Length, colorCode2, newS);
                        inCode = true;
                    }
                    else if (s.StartsWith("Img="))
                    {
                        if (lessonNum == 0)
                            Error($"ERROR: \"Img=\" before the first lesson");
                        if (inCode)
                            Error($"ERROR: The previous \"Code=\" is not closed");
                        string fileName = ExtractImageName(s);
                        if (fileName == "")
                            Error($"ERROR: The name of image file is not defined");
                        if (ImageSet.Contains(fileName))
                            Error($"ERROR: The name of image file \"{fileName}\"is already used");
                        string filePath = ImageFile(fileName);
                        if (!File.Exists(filePath))
                            Error($"ERROR: The image file \"{filePath}\" not found");
                        ImageSet.Add(fileName);
                        //MessageBox.Show(fileName, )
                        AddPar(content, par);
                        content.Add($"<style=\"Sprite\"><sprite index={spriteNum++}></style>");
                        content.Add($"<style=\"Title\">{ImgName[Lang]}{lessonNum}.{spriteNum}{ExtractImageData(s, sStart, lessonNum, spriteNum)}</style>");
                        content.Add("");
                        SetColor(sStart, sLen, colorImg, s);
                    }
                    else if (s.StartsWith("Step="))
                    {
                        if (lessonNum == 0)
                            Error($"ERROR: \"Step=\" before the first lesson");
                        if (inCode)
                            Error($"ERROR: The previous \"Code=\" is not closed");
                        AddPar(content, par);
                        stepNum++;
                        content.Add($"<style=\"H2\">{StepName[Lang]}{lessonNum}.{stepNum}{ExtractData(s, lessonNum, stepNum, out string newS)}</style>");
                        sLen = SetColor(sStart, sLen, colorStep, newS);
                    }
                    else if (s.StartsWith("CourseTitle=") && lessonNum == 0)
                    {
                        course.Title = s.Substring(12).Trim();
                        SetColor(sStart, sLen, colorSet, s);
                    }

                    else if (s.StartsWith("Description=") && lessonNum == 0)
                    {
                        course.Description = s.Substring(12).Trim();
                        SetColor(sStart, sLen, colorSet, s);
                    }
                    //else if (s.StartsWith("CourseIcon=") && lessonNum == 0)
                    //{
                    //    course.PathIcon = s.Substring(11).Trim();
                    //    var path = GetIconImage(s);
                    //    if (!File.Exists(path))
                    //        Error($"ERROR: The icon file \"{path}\" not found");
                    //    SetColor(sStart, sLen, colorSet, s);
                    //}
                    else if (s.StartsWith("Lang=") && lessonNum == 0)
                    {
                        var lang = s.Substring(5).Trim();
                        if (lang == "en")
                            Lang = 1;
                        else if (lang == "ru")
                            Lang = 0;
                        else
                            Error($"ERROR: Wrong value for \"Lang=\" (must be \"ru\" or \"en\")");
                        SetColor(sStart, sLen, colorSet, s);
                    }
                    else if (inCode)
                    {
                        content.Add($"<style=\"Script\">{s.TrimEnd()}</style>");
                        SetColor(sStart, sLen, colorCode, s);
                    }
                    else if (s.Trim().Length == 0 || s.StartsWith("%"))
                    {
                        AddPar(content, par);
                        if (s.StartsWith("%"))
                            SetColor(sStart, sLen, colorComm, s);
                    }
                    else if (lessonNum > 0)
                    {
                        if ((s.StartsWith(" ") || s.StartsWith("\t")))
                        {
                            AddPar(content, par);
                            par.Append(s.Trim());
                        }
                        else
                        {
                            if (par.Length > 0)
                                par.Append(' ');
                            par.Append(s.Trim());
                        }
                        SetColor(sStart, sLen, colorText, s);
                    }
                    else
                    {
                        SetColor(sStart, sLen, colorComm, s);
                    }
                    hint1.Text = $"Processing: {100 * ErrorInd / textBox1.Lines.Length:f0} %";
                    sStart += sLen + 1;
                    Application.DoEvents();
                }
                if (ErrorInd >= textBox1.Lines.Length)
                    ErrorInd = textBox1.Lines.Length - 1;

                if (lessonNum == 0)
                    Error($"ERROR: No lessons in the course");
                else
                {
                    if (content.Count == 0)
                        Error($"ERROR: Empty content for the Lesson {lessonNum}");
                    if (inCode)
                        Error($"ERROR: The previous \"Code=\" is not closed");
                    AddPar(content, par);
                    course.Lessons.Add(new Lesson(title, content));
                    //Console.WriteLine($"Lesson {lessonNum} - OK (figures: {spriteIndex})");
                }
                error1.Visible = false;
                error10.Visible = false;
                // Ошибок не обнаружено, начинается этап корректировки имен файлов.
                bool NeedCorrection = false;
                foreach (var a in Images)
                    if (a.CurName != a.ReqName)
                    {
                        NeedCorrection = true;
                        break;
                    }
                //string ss = "";
                if (NeedCorrection) // требуется корректировка
                {
                    if (pictureBox1.Image != null)
                    {
                        pictureBox1.Image.Dispose();  // ВАЖНО!
                        pictureBox1.Image = null;
                    }

                    //MessageBox.Show("Correction");
                    // 1) переименовываем все "мсходные" файлы в "требуемые", дополненные "_": dd-dd(1) --> _dd-dd(2)
                    foreach (var a in Images)
                    {
                        //MessageBox.Show(a.CurName + " --> " + a.ReqName);
                        File.Move(ImageFile(a.CurName), ImageFile("_" + a.ReqName));
                        //MessageBox.Show(ImageFile(a.CurName) + " --> " + ImageFile("_" + a.ReqName) + "-OK");
                        a.CurName = "_" + a.ReqName;
                        //ss += a.CurName + " --> " + a.ReqName + "\n";
                    }
                    //MessageBox.Show("Stage 2:");
                    // 2) переименовываем "оставшиеся исходные" файлы в "резервные": dd-dd --> _dd-dd_nn
                    var ff = Directory.GetFiles(ImageDir, "*.png").Where(e => regexNumber.IsMatch(Path.GetFileNameWithoutExtension(e))).ToArray();
                    foreach (var f in ff)
                    {
                        var a = Path.GetFileNameWithoutExtension(f);
                        for (int i = 1; i < 1000; i++)
                            if (!File.Exists(ImageFile($"_{a}_{i:d2}")))
                            {
                                File.Move(ImageFile(a), ImageFile($"_{a}_{i:d2}"));
                                //MessageBox.Show(ImageFile(a) + " --> " + ImageFile($"_{a}_{i:d2}") + "-OK");
                                //ss += a + " --> " + $"_{a}_{i:d2}" + "\n";
                                break;
                            }
                    }
                    //MessageBox.Show(ss);
                    // 3) финальное переименование "нужных файлов", параллельная корректировка самого txt-файла
                    //MessageBox.Show("Stage 3:");
                    foreach (var a in Images)
                    {
                        File.Move(ImageFile(a.CurName), ImageFile(a.ReqName));
                        //MessageBox.Show(ImageFile(a.CurName) + " --> " + ImageFile(a.ReqName) + "-OK");
                        textBox1.Select(a.StartPos, 5);
                        textBox1.SelectedText = a.ReqName;
                        //ss += a.CurName + " --> " + a.ReqName + "\n";
                        //ss += textBox1.Text.Substring(a.StartPos, 5) + "\n";
                    }
                    //MessageBox.Show("Fin");
                }
                // Завершение этапа корректировки рисунков

                var serializer = new JsonCourseSerializer();

                string json = serializer.Serialize(course);

                File.WriteAllText(JSONFileName, json);

                hint1.Text = $"{JSONFileName} is created";
                splitContainer1.Visible = true;
                textBox1.SelectionStart = selectionStart;
                textBox1.SelectionLength = selectionLength;
                textBox1.ScrollToCaret();
                splitContainer1.SplitterDistance++;  // для предотвращения появления артефактов в компоненте textBox1
                splitContainer1.SplitterDistance--;

            }
            catch (Exception ex)
            {
                //MessageBox.Show("ERROR!!! " + ex.Message);
            }
            textBox1.SelectionChanged += textBox1_SelectionChanged;
            SelectionChangedAvailable = true;
            textBox1.Modified = false;
            textBox1_TextChanged(null, null);
        }


        private void SaveToFile()
        {
            if (TXTFileName != "")
            {
                ProcessTXTFile();
                File.WriteAllText(TXTFileName, textBox1.Text);
            }
        }



        private bool TextSaved()
        {
            if (textBox1.Modified)
                save1_Click(this, null);
            return true;
        }

        private ToolStripButton GetButton(ToolStripMenuItem mi)
        {
            return toolStrip1.Items[mi.Name + "0"] as ToolStripButton;
        }



        private void save1_Click(object sender, EventArgs e)
        {
            SaveToFile();

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = !TextSaved();
            SaveData();
        }



        private void fontInc1_Click(object sender, EventArgs e)
        {
            var n = textBox1.Font.Size;
            if (n > 30)
                return;
            n += 2;
            Font f = textBox1.Font;
            textBox1.Font = new Font(f.FontFamily, n);
            f.Dispose();
        }





        private void fontDec1_Click(object sender, EventArgs e)
        {
            var n = textBox1.Font.Size;
            if (n < 8)
                return;
            n -= 2;
            Font f = textBox1.Font;
            textBox1.Font = new Font(f.FontFamily, n);
            f.Dispose();
        }

        private void font1_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = textBox1.SelectionFont;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
                if (!textBox1.SelectionFont.Equals(fontDialog1.Font))
                {

                    Font f = textBox1.SelectionFont;
                    textBox1.Font = fontDialog1.Font;
                    f.Dispose();
                }

        }

        private void undo1_Click(object sender, EventArgs e)
        {
            textBox1.Undo();
        }

        private void cut1_Click(object sender, EventArgs e)
        {
            textBox1.Cut();
        }

        private void copy1_Click(object sender, EventArgs e)
        {
            textBox1.Copy();
        }

        private void paste1_Click(object sender, EventArgs e)
        {
            textBox1.Paste();
        }

        private void selectAll1_Click(object sender, EventArgs e)
        {
            textBox1.SelectAll();
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
        }

        private void edit1_Click(object sender, EventArgs e)
        {
            undo1.Enabled = textBox1.CanUndo;
            cut1.Enabled = copy1.Enabled = textBox1.SelectionLength > 0;
            paste1.Enabled = Clipboard.GetDataObject().GetDataPresent(typeof(string));
            selectAll1.Enabled = textBox1.Text != "";
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            cut2.Enabled = copy2.Enabled =
                textBox1.SelectionLength > 0;
            paste2.Enabled = Clipboard.GetDataObject().GetDataPresent(typeof(string));
        }


        private void fontInc10_Click(object sender, EventArgs e)
        {
            fontInc1_Click(this, null);

        }

        private void fontDec10_Click(object sender, EventArgs e)
        {
            fontDec1_Click(this, null);

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            cap1.Text = Control.IsKeyLocked(Keys.CapsLock) ? "CAP" : "";
            num1.Text = Control.IsKeyLocked(Keys.NumLock) ? "NUM" : "";
            modified1.Text = textBox1.Modified ? "Modified" : "";
            cut2.Enabled = copy2.Enabled = cut1.Enabled = copy1.Enabled = cut10.Enabled = copy10.Enabled = textBox1.SelectionLength > 0;
            paste2.Enabled = paste1.Enabled = paste10.Enabled = Clipboard.GetDataObject().GetDataPresent(typeof(string));
            save2.Enabled = save1.Enabled = save10.Enabled = textBox1.Modified;

        }



        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        void DrawImage(string s)
        {
            if (pictureBox1.Image != null)
                pictureBox1.Image.Dispose();
            if (ImageDir == "" || s == "" || !File.Exists(s))
                pictureBox1.Image = null;
            else
                pictureBox1.Image = Bitmap.FromFile(s);
        }


        string CurrentLine(out int StartInd)
        {
            string s = textBox1.Text;
            int x = textBox1.SelectionStart;
            int x1, x2;
            if (x == s.Length || s[x] == '\n')
                x2 = x;
            else
            {
                x2 = x2 = s.IndexOf('\n', x + 1);
                if (x2 == -1)
                    x2 = s.Length;
            }
            if (x == 0 || s[x - 1] == '\n')
                x1 = x;
            else
            {
                x1 = s.LastIndexOf('\n', x - 1);
                if (x1 == -1)
                    x1 = 0;
                else
                    x1++;
            }
            StartInd = x1;
            if (x1 == x2)
                return "";
            return s.Substring(x1, x2 - x1);

        }

        Regex r1 = new Regex("^Lesson=", RegexOptions.Multiline);
        Regex r2 = new Regex("^Img=", RegexOptions.Multiline);

        string GetImage(int n)
        {
            if (ImageDir == "")
                return "";
            var l = textBox1.Text.LastIndexOf("\nLesson=", n);
            if (l == -1)
                return "";
            int k = r1.Matches(textBox1.Text.Substring(0, n)).Count;
            int m = r2.Matches(textBox1.Text.Substring(l, n - l)).Count;
            return Path.Combine(ImageDir, $"{k:d2}-{m + 1:d2}.png");
        }

        string GetImages(int n)
        {
            if (ImageDir == "")
                return "";
            int k = r1.Matches(textBox1.Text.Substring(0, n)).Count + 1;
            return Path.Combine(ImageDir, $"L{k:d2}.png");
        }

        //string GetIconImage(string s)
        //{
        //    return Path.Combine(Path.GetDirectoryName(JSONFileName), s.Substring(11).Trim());
        //}


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            int x = textBox1.SelectionStart,
                y = textBox1.GetLineFromCharIndex(x),
                x0 = textBox1.GetFirstCharIndexFromLine(y);
            if (SelectionChangedAvailable
                    && textBox1.Text.Length >= x0 + 4 // чтобы не возникало исключения при добавлении нового текста в конец textBox1
                    && textBox1.Text.Substring(x0, 4) == "Img=")
                textBox1_SelectionChanged(null, null);
        }

        void UpdateHint1(string s)
        {
            if (hint1.Text == s || hint1.Text.StartsWith("ERROR") && textBox1.SelectionColor == Color.Red)
                return;
            hint1.Text = s;
        }

        private void textBox1_SelectionChanged(object sender, EventArgs e)
        {
            //MessageBox.Show("Changed!");
            int x = textBox1.SelectionStart,
                y = textBox1.GetLineFromCharIndex(x),
                x0 = textBox1.GetFirstCharIndexFromLine(y);
            position1.Text = string.Format("{0} : {1}", y + 1, x - x0 + 1);
            //Font f = textBox1.SelectionFont;
            string s = CurrentLine(out int n);
            if (s.StartsWith("Img="))
            {
                //s = GetImage(n);
                s = ExtractImageName(s);
                if (s != "")
                    s = ImageFile(s);
                if (hint1.Text != s)
                {
                    //hint1.Text = s;
                    UpdateHint1(s);
                    if (ImageDir != "")
                        DrawImage(s);
                }
            }
            else if (s.StartsWith("Lesson="))
            {
                s = GetImages(n);
                if (hint1.Text != s)
                {
                    //hint1.Text = s;
                    UpdateHint1(s);
                    if (ImageDir != "")
                        DrawImage(s);
                }
            }
            //else if (s.StartsWith("CourseIcon="))
            //{
            //    s = GetIconImage(s);
            //    if (hint1.Text != s)
            //    {
            //        //hint1.Text = s;
            //        UpdateHint1(s);
            //        DrawImage(s);
            //    }
            //}
            //else
            //{
            //    if (hint1.Text != "")
            //    {
            //        hint1.Text = "";
            //        if (ImageDir != "")
            //            DrawImage("");
            //    }
            //}
            //hint1.Text = s;

            // для обновления выделения при поиске/замене
            if (!isPerformingSearch && findReplaceDialog != null && findReplaceDialog.Visible)
            {
                UpdateSelection(textBox1.SelectionStart, textBox1.SelectionLength);
            }

        }

        private void InitError(string message)
        {
            MessageBox.Show(message, Header + " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var pars = Environment.GetCommandLineArgs();
            if (pars.Length != 3)
                InitError("This program requires two command line parameters: SourceFileName(.txt|.json) DestinationPath");
            else
            {
                var FileName = pars[1];
                var DestPath = pars[2];
                var FileExt = Path.GetExtension(FileName).ToUpper();
                if (!File.Exists(FileName))
                    InitError($"Source file \"{FileName}\" not found");
                else if (FileExt != ".TXT" && FileExt != ".JSON")
                    InitError($"Source file \"{FileExt}\" must have the .txt or .json extension");
                else if (!Directory.Exists(DestPath))
                    InitError($"Destination path \"{DestPath}\" not found");
                else
                {
                    if (FileExt == ".TXT")
                    {
                        TXTFileName = FileName;
                        JSONFileName = Path.Combine(DestPath, Path.GetFileNameWithoutExtension(FileName) + ".json");
                        ImageDir = Path.Combine(Path.GetDirectoryName(FileName), "Images");
                    }
                    else
                    {
                        JSONFileName = FileName;
                        TXTFileName = Path.Combine(DestPath, Path.GetFileNameWithoutExtension(FileName) + ".txt");
                        ImageDir = Path.Combine(DestPath, "Images");
                    }
                    // каталог с рисунками ищется на уровне размещения ИСХОДНОГО txt-файла
                    if (!Directory.Exists(ImageDir))
                        InitError($"Image directory \"{ImageDir}\" not found");
                    else
                    {
                        if (FileExt == ".JSON")
                            ProcessJSONFile();
                        textBox1.Text = File.ReadAllText(TXTFileName);
                        LoadData();
                        ProcessTXTFile();
                        Text = Header + " - " + TXTFileName;
                        textBox1.Modified = false;
                        //textBox1_SelectionChanged(this, null);
                    }
                }
            }
        }

        bool EndPressed = false;

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            int x = textBox1.SelectionStart,
               y = textBox1.GetLineFromCharIndex(x),
               x0 = textBox1.GetFirstCharIndexFromLine(y),
               x1 = textBox1.GetFirstCharIndexFromLine(y + 1);

            switch (e.KeyCode)
            {
                case Keys.Home:
                    if (!e.Control && x == x0)
                        e.Handled = true;
                    else if (e.Control && y == 0)
                        e.Handled = true;
                    break;
                case Keys.End:
                    if (!e.Control && (EndPressed || x == textBox1.TextLength
                        || textBox1.Text[x + 1] == '\n' || textBox1.Text[x + 1] == '\r'
                        || textBox1.Text[x] == '\n' || textBox1.Text[x] == '\r'))
                    {
                        //if (x + 1 == x1 || x == textBox1.TextLength)
                        e.Handled = true;
                    }
                    else if (e.Control && x1 == -1)
                        e.Handled = true;
                    break;
                case Keys.Up:
                    if (y == 0)
                        e.Handled = true;
                    break;
                case Keys.Left:
                    if (x == 0)
                        e.Handled = true;
                    break;
                case Keys.Down:
                    if (x1 == -1)
                        e.Handled = true;
                    break;
                case Keys.Right:
                    if (x == textBox1.TextLength)
                        e.Handled = true;
                    break;
                case Keys.PageUp:
                    if (!e.Control && x == 0)
                        e.Handled = true;
                    break;
                case Keys.PageDown:
                    if (!e.Control && x == textBox1.TextLength)
                        e.Handled = true;
                    break;

            }
            EndPressed = e.KeyCode == Keys.End;
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            InsertTags("<b>", "</b>");
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            InsertTags("<i>", "</i>");
        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
        }

        private void SaveData()
        {
            string filename = Path.ChangeExtension(Environment.GetCommandLineArgs()[0], ".dat");
            string data = "";
            FontConverter converter = new FontConverter();
            data += converter.ConvertToString(textBox1.Font) + "\n";
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;
            data += (int)WindowState + "\n";
            if (WindowState == FormWindowState.Maximized)
                data += RestoreBounds.X + "\n" + RestoreBounds.Y + "\n" + RestoreBounds.Width + "\n" + RestoreBounds.Height + "\n";
            else
                data += Location.X + "\n" + Location.Y + "\n" + Size.Width + "\n" + Size.Height + "\n";
            File.WriteAllText(filename, data + splitContainer1.SplitterDistance + "\n" + textBox1.SelectionStart + "\n");
        }

        private void LoadData()
        {
            string filename = Path.ChangeExtension(Environment.GetCommandLineArgs()[0], ".dat");
            if (File.Exists(filename))
            {
                var lines = File.ReadAllLines(filename);
                if (lines.Length != 8)
                    return;
                FontConverter converter = new FontConverter();
                textBox1.Font = (Font)converter.ConvertFromString(lines[0]);
                int n;
                if (!int.TryParse(lines[1], out n) || n < 0 || n > 2 || n == 1)
                    return;
                int[] d = new int[6];
                for (int i = 0; i < d.Length; i++)
                    if (!int.TryParse(lines[2 + i], out d[i]) || d[i] < 0)
                        return;
                Location = new Point(d[0], d[1]);
                Size = new Size(d[2], d[3]);
                splitContainer1.SplitterDistance = d[4];
                WindowState = (FormWindowState)n;
                if (d[5] < textBox1.Text.Length)
                {
                    textBox1.SelectionStart = d[5];
                    textBox1.ScrollToCaret();
                }
            }
        }


        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            var n = textBox1.Lines.Length;
            string[] a = new string[n];
            Array.Copy(textBox1.Lines, a, a.Length);
            a[0] = "!!!!!";
            textBox1.Lines = a;
            //Modified
            MessageBox.Show(textBox1.Lines[0]);
        }

        private void Lprev_Click(object sender, EventArgs e)
        {
            var l = textBox1.Text.LastIndexOf("\nLesson=", textBox1.SelectionStart);
            if (l != -1)
            {
                textBox1.SelectionStart = l + 1;
                textBox1.ScrollToCaret();
            }
        }

        private void Lnext_Click(object sender, EventArgs e)
        {
            var l = textBox1.Text.IndexOf("\nLesson=", textBox1.SelectionStart);
            if (l != -1)
            {
                textBox1.SelectionStart = l + 1;
                textBox1.ScrollToCaret();
            }

        }

        private void menuStrip1_ItemClicked_1(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void error1_Click(object sender, EventArgs e)
        {
            int sstart = 0;
            for (int i = 0; i < textBox1.Lines.Length; i++)
            {
                textBox1.Select(sstart, 0);
                //               MessageBox.Show(textBox1.Text.Substring(sstart, 10) + textBox1.SelectionColor);
                if (textBox1.SelectionColor == colorError)
                {
                    hint1.Text = ErrorMessage;
                    return;
                }
                sstart += textBox1.Lines[i].Length + 1;
            }
        }

        private void fontDialog1_Apply(object sender, EventArgs e)
        {

        }

        private void InsertTags(string openTag, string closeTag)
        {
            int selectionStart = textBox1.SelectionStart;

            if (textBox1.SelectionLength > 0)
            {
                string selectedText = textBox1.SelectedText;

                // проверка не выделен ли текст такими тегами
                if (selectedText.StartsWith(openTag) && selectedText.EndsWith(closeTag))
                {
                    // убираем теги
                    string textWithoutTags = selectedText.Substring(openTag.Length, selectedText.Length - openTag.Length - closeTag.Length);
                    textBox1.SelectedText = textWithoutTags;
                    textBox1.Select(selectionStart, textWithoutTags.Length);
                }
                else
                {
                    string text = selectedText;
                    if (text.StartsWith(openTag))
                        text = text.Substring(openTag.Length);
                    if (text.EndsWith(closeTag))
                        text = text.Substring(0, text.Length - closeTag.Length);

                    textBox1.SelectedText = openTag + text + closeTag;
                    textBox1.Select(selectionStart, openTag.Length + text.Length + closeTag.Length);
                }
            }
            else
            {
                int cursorPos = textBox1.SelectionStart;
                string text = textBox1.Text;

                int wordStart = cursorPos;
                int wordEnd = cursorPos;

                // ищем начало слова
                while (wordStart > 0 && !char.IsWhiteSpace(text[wordStart - 1]) && text[wordStart - 1] != '\n')
                {
                    wordStart--;
                }

                // ищем конец слова
                while (wordEnd < text.Length && !char.IsWhiteSpace(text[wordEnd]) && text[wordEnd] != '\n')
                {
                    wordEnd++;
                }

                // если нашли слово
                if (wordEnd > wordStart)
                {
                    string word = text.Substring(wordStart, wordEnd - wordStart);
                    // проверка не выделено ли слово такими тегами
                    if (word.StartsWith(openTag) && word.EndsWith(closeTag))
                    {
                        // убираем теги
                        string wordWithoutTags = word.Substring(openTag.Length, word.Length - openTag.Length - closeTag.Length);
                        textBox1.Select(wordStart, word.Length);
                        textBox1.SelectedText = wordWithoutTags;
                        textBox1.Select(wordStart + wordWithoutTags.Length, 0);
                    }
                    else
                    {
                        string newText = openTag + word + closeTag;

                        textBox1.Select(wordStart, wordEnd - wordStart);
                        textBox1.SelectedText = newText;

                        textBox1.Select(wordStart + newText.Length, 0);
                    }
                }
                else // не нашли слово
                {
                    textBox1.SelectedText = openTag + closeTag;
                    textBox1.Select(selectionStart + openTag.Length, 0);
                }
            }

        }

        private FindReplaceDialog findReplaceDialog;
        private int savedSelectionStart = 0;
        private int savedSelectionLength = 0;
        private bool useSavedSelection = false;
        private int searchCurrentPosition = -1;
        private bool isPerformingSearch = false;

        private string lastSearchText = "";
        private string lastReplaceText = "";
        private bool lastMatchCase, lastWholeWord, lastUseRegex, lastPromptOnReplace;
        private bool lastSelectedScope, lastSearchForward, lastFromCursor;

        private void find1_Click(object sender, EventArgs e) => ShowFindReplaceDialog(false);
        private void replace1_Click(object sender, EventArgs e) => ShowFindReplaceDialog(true);

        private void CacheFindSettingsFromDialog()
        {
            if (findReplaceDialog == null) return;

            lastSearchText = findReplaceDialog.SearchText;
            lastReplaceText = findReplaceDialog.ReplaceText;
            lastMatchCase = findReplaceDialog.MatchCase;
            lastWholeWord = findReplaceDialog.WholeWord;
            lastUseRegex = findReplaceDialog.UseRegex;
            lastPromptOnReplace = findReplaceDialog.PromptOnReplace;
            lastSelectedScope = findReplaceDialog.SelectedTextScope;
            lastSearchForward = findReplaceDialog.SearchForward;
            lastFromCursor = findReplaceDialog.SearchFromCursor;
        }

        private void ShowFindReplaceDialog(bool replaceMode)
        {
            if (findReplaceDialog == null || findReplaceDialog.IsDisposed)
            {
                findReplaceDialog = new FindReplaceDialog();
                findReplaceDialog.Owner = this;
                findReplaceDialog.TopMost = true;

                findReplaceDialog.FindNextClicked += OnFindNextClicked;
                findReplaceDialog.ReplaceClicked += OnReplaceClicked;
                findReplaceDialog.ReplaceAllClicked += OnReplaceAllClicked;
                findReplaceDialog.FormClosed += OnFindDialogClosed;
                findReplaceDialog.SearchOriginChanged += (s, e) => searchCurrentPosition = -1;
            }

            findReplaceDialog.SetReplaceMode(replaceMode);

            findReplaceDialog.ApplySettings(
                lastSearchText,
                lastReplaceText,
                lastMatchCase,
                lastWholeWord,
                lastUseRegex,
                lastPromptOnReplace,
                lastSelectedScope,
                lastSearchForward,
                lastFromCursor
            );

            savedSelectionStart = textBox1.SelectionStart;
            savedSelectionLength = textBox1.SelectionLength;
            useSavedSelection = savedSelectionLength > 0;
            searchCurrentPosition = -1;

            findReplaceDialog.UpdateScopeAvailability(useSavedSelection);
            findReplaceDialog.Show();
            findReplaceDialog.FocusSearchAndSelectAll();
        }

        private void OnFindNextClicked(object sender, EventArgs e)
        {
            CacheFindSettingsFromDialog();

            PerformSearch(findReplaceDialog.SearchText,
                findReplaceDialog.MatchCase,
                findReplaceDialog.WholeWord,
                findReplaceDialog.UseRegex,
                findReplaceDialog.SelectedTextScope,
                findReplaceDialog.SearchForward,
                findReplaceDialog.SearchFromCursor
            );

            if (findReplaceDialog != null && findReplaceDialog.Visible)
                findReplaceDialog.Hide();

            textBox1.Focus();
        }

        private void OnReplaceClicked(object sender, EventArgs e)
        {
            CacheFindSettingsFromDialog();

            PerformReplace(false);

            if (findReplaceDialog != null && findReplaceDialog.Visible)
                findReplaceDialog.Hide();

            textBox1.Focus();
        }

        private void OnReplaceAllClicked(object sender, EventArgs e)
        {
            CacheFindSettingsFromDialog();

            PerformReplace(true);
            if (findReplaceDialog != null && findReplaceDialog.Visible)
                findReplaceDialog.Hide();

            textBox1.Focus();
        }

        private void FindNextWithoutDialog()
        {
            if (string.IsNullOrEmpty(lastSearchText))
                return;

            PerformSearch(lastSearchText, lastMatchCase, lastWholeWord, lastUseRegex,
                          lastSelectedScope, lastSearchForward, lastFromCursor);
        }

        private void ReplaceNextWithoutDialog()
        {
            if (string.IsNullOrEmpty(lastSearchText))
                return;

            if (findReplaceDialog != null && !findReplaceDialog.IsDisposed)
                CacheFindSettingsFromDialog();

            if (string.IsNullOrEmpty(lastReplaceText))
                return;

            EnsureDialogExists();
            findReplaceDialog.SetReplaceMode(true);
            findReplaceDialog.SetSearchText(lastSearchText);
            PerformReplace(false);
        }

        private void EnsureDialogExists()
        {
            if (findReplaceDialog == null || findReplaceDialog.IsDisposed)
            {
                findReplaceDialog = new FindReplaceDialog();
                findReplaceDialog.Owner = this;
                findReplaceDialog.TopMost = true;

                findReplaceDialog.FindNextClicked += OnFindNextClicked;
                findReplaceDialog.ReplaceClicked += OnReplaceClicked;
                findReplaceDialog.ReplaceAllClicked += OnReplaceAllClicked;
                findReplaceDialog.FormClosed += OnFindDialogClosed;
                findReplaceDialog.SearchOriginChanged += (s, e) => searchCurrentPosition = -1;
            }
        }

        private void OnFindDialogClosed(object sender, EventArgs e)
        {
            if (findReplaceDialog != null)
            {
                findReplaceDialog.FindNextClicked -= OnFindNextClicked;
                findReplaceDialog.ReplaceClicked -= OnReplaceClicked;
                findReplaceDialog.ReplaceAllClicked -= OnReplaceAllClicked;
                findReplaceDialog.FormClosed -= OnFindDialogClosed;
            }
        }

        private void PerformSearch(string searchText, bool matchCase, bool wholeWord, bool useRegex,
       bool selectedTextScope, bool searchForward, bool originFromCursor)
        {
            if (string.IsNullOrEmpty(searchText))
                return;

            isPerformingSearch = true;

            try
            {
                textBox1.Focus();

                bool useSelection = selectedTextScope && useSavedSelection;

                int areaStart = 0;
                int areaLength = textBox1.TextLength;
                string searchArea = textBox1.Text;

                if (useSelection)
                {
                    areaStart = savedSelectionStart;
                    areaLength = savedSelectionLength;
                    searchArea = textBox1.Text.Substring(areaStart, areaLength);
                }

                int startPos;

                if (searchCurrentPosition == -1)
                {
                    if (useSelection)
                    {
                        if (originFromCursor)
                        {
                            startPos = textBox1.SelectionStart - areaStart;
                        }
                        else
                        {
                            startPos = searchForward ? 0 : areaLength - 1;
                        }
                    }
                    else
                    {
                        if (originFromCursor)
                        {
                            startPos = textBox1.SelectionStart + (searchForward ? textBox1.SelectionLength : 0);
                        }
                        else
                        {
                            startPos = searchForward ? 0 : textBox1.TextLength - 1;
                        }
                    }
                }
                else
                {
                    startPos = searchForward ? searchCurrentPosition + 1 : searchCurrentPosition - 1;
                }

                startPos = Math.Max(0, Math.Min(startPos, searchArea.Length - 1));

                string processedSearchText = searchText.Replace("\\n", "\n");

                int foundPosition = FindTextPosition(searchArea, processedSearchText, startPos,
                                                     matchCase, wholeWord, useRegex, !searchForward);

                if (foundPosition >= 0)
                {
                    int foundAbsolutePos = areaStart + foundPosition;

                    textBox1.Select(foundAbsolutePos, processedSearchText.Length);
                    textBox1.ScrollToCaret();
                    textBox1.Focus();

                    searchCurrentPosition = foundPosition;
                }
                else
                {
                    MessageBox.Show(findReplaceDialog, $"Text \"{searchText}\" not found", "Search",
                            MessageBoxButtons.OK, MessageBoxIcon.None);

                    searchCurrentPosition = -1;
                }
            }
            finally
            {
                isPerformingSearch = false;
            }
        }

        private void PerformReplace(bool replaceAll)
        {
            if (string.IsNullOrEmpty(findReplaceDialog.SearchText))
                return;

            isPerformingSearch = true;

            try
            {
                textBox1.Focus();

                string replaceText = findReplaceDialog.ReplaceText.Replace("\\n", "\n");
                string searchText = findReplaceDialog.SearchText.Replace("\\n", "\n");

                bool currentSelectionMatches = textBox1.SelectionLength > 0 &&
                    string.Equals(textBox1.SelectedText, searchText,
                        findReplaceDialog.MatchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);

                if (currentSelectionMatches)
                {
                    if (replaceAll)
                    {
                        PerformReplaceAll();
                        return;
                    }

                    if (findReplaceDialog.PromptOnReplace)
                    {
                        var result = MessageBox.Show(findReplaceDialog, $"Replace this occurrence of \"{findReplaceDialog.SearchText}\"?",
                            "Confirm Replace", MessageBoxButtons.YesNoCancel, MessageBoxIcon.None);

                        if (result == DialogResult.Yes)
                        {
                            textBox1.SelectedText = replaceText;
                            AdjustSelectionScopeAfterReplace();
                            PerformSearch(findReplaceDialog.SearchText,
                                findReplaceDialog.MatchCase,
                                findReplaceDialog.WholeWord,
                                findReplaceDialog.UseRegex,
                                findReplaceDialog.SelectedTextScope,
                                findReplaceDialog.SearchForward,
                                findReplaceDialog.SearchFromCursor);
                        }
                        else if (result == DialogResult.No)
                        {
                            AdjustSelectionScopeAfterReplace();
                            PerformSearch(findReplaceDialog.SearchText,
                                findReplaceDialog.MatchCase,
                                findReplaceDialog.WholeWord,
                                findReplaceDialog.UseRegex,
                                findReplaceDialog.SelectedTextScope,
                                findReplaceDialog.SearchForward,
                                findReplaceDialog.SearchFromCursor);
                        }
                    }
                    else
                    {
                        textBox1.SelectedText = replaceText;
                        AdjustSelectionScopeAfterReplace();
                        PerformSearch(findReplaceDialog.SearchText,
                            findReplaceDialog.MatchCase,
                            findReplaceDialog.WholeWord,
                            findReplaceDialog.UseRegex,
                            findReplaceDialog.SelectedTextScope,
                            findReplaceDialog.SearchForward,
                            findReplaceDialog.SearchFromCursor);
                    }
                }
                else
                {
                    searchCurrentPosition = -1;
                    PerformSearch(findReplaceDialog.SearchText,
                        findReplaceDialog.MatchCase,
                        findReplaceDialog.WholeWord,
                        findReplaceDialog.UseRegex,
                        findReplaceDialog.SelectedTextScope,
                        findReplaceDialog.SearchForward,
                        findReplaceDialog.SearchFromCursor);
                }
            }
            finally
            {
                isPerformingSearch = false;
            }
        }

        private void AdjustSelectionScopeAfterReplace()
        {
            if (findReplaceDialog.SelectedTextScope && useSavedSelection)
            {
                int newLength = textBox1.SelectionLength;
                int diff = textBox1.TextLength - (savedSelectionStart + savedSelectionLength);

                savedSelectionLength = Math.Max(0, textBox1.TextLength - savedSelectionStart - diff);

                if (savedSelectionStart + savedSelectionLength > textBox1.TextLength)
                    savedSelectionLength = textBox1.TextLength - savedSelectionStart;
            }
        }

        private void PerformReplaceAll()
        {
            int replaceCount = 0;
            int startPosition = 0;

            bool useSelection = findReplaceDialog.SelectedTextScope && useSavedSelection;

            int areaStart = 0;
            int areaLength = textBox1.TextLength;
            string searchArea = textBox1.Text;

            if (useSelection)
            {
                areaStart = savedSelectionStart;
                areaLength = savedSelectionLength;
                searchArea = textBox1.Text.Substring(areaStart, areaLength);
            }

            string replaceText = findReplaceDialog.ReplaceText.Replace("\\n", "\n");
            string searchText = findReplaceDialog.SearchText.Replace("\\n", "\n");

            while (true)
            {
                int foundPosition = FindTextPosition(searchArea, searchText,
                    startPosition,
                    findReplaceDialog.MatchCase,
                    findReplaceDialog.WholeWord,
                    findReplaceDialog.UseRegex,
                    false);

                if (foundPosition == -1)
                    break;

                textBox1.Select(areaStart + foundPosition, searchText.Length);
                textBox1.ScrollToCaret();

                if (findReplaceDialog.PromptOnReplace)
                {
                    var result = MessageBox.Show(findReplaceDialog,
                        $"Replace this occurrence of \"{findReplaceDialog.SearchText}\"?",
                        "Confirm Replace",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.None);

                    if (result == DialogResult.Cancel)
                        break;

                    if (result == DialogResult.Yes)
                    {
                        textBox1.SelectedText = replaceText;
                        replaceCount++;

                        int lengthChange = replaceText.Length - searchText.Length;
                        areaLength += lengthChange;
                        searchArea = textBox1.Text.Substring(areaStart, Math.Min(areaLength, textBox1.TextLength));
                        startPosition = foundPosition + replaceText.Length;
                    }
                    else
                    {
                        startPosition = foundPosition + searchText.Length;
                    }
                }
                else
                {
                    textBox1.SelectedText = replaceText;
                    replaceCount++;

                    int lengthChange = replaceText.Length - searchText.Length;
                    areaLength += lengthChange;
                    searchArea = textBox1.Text.Substring(areaStart, Math.Min(areaLength, textBox1.TextLength));
                    startPosition = foundPosition + replaceText.Length;
                }

                if (startPosition >= searchArea.Length)
                    break;
            }

            textBox1.Select(savedSelectionStart, savedSelectionLength);
            textBox1.ScrollToCaret();

            if (replaceCount > 0)
            {
                MessageBox.Show(findReplaceDialog,
                    $"Replaced {replaceCount} occurrence{(replaceCount == 1 ? "" : "s")}.",
                    "Replace All",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.None);
            }
            else
            {
                MessageBox.Show(findReplaceDialog,
                    "No occurrences found to replace.",
                    "Replace All",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.None);
            }
        }

        private int FindTextPosition(string searchArea, string searchText, int startPosition, bool matchCase, bool wholeWord, bool useRegex, bool searchUp)
        {
            if (string.IsNullOrEmpty(searchArea) || string.IsNullOrEmpty(searchText))
            {
                return -1;
            }

            // поиск по регулярному выражению
            if (useRegex)
            {
                RegexOptions options = matchCase ? RegexOptions.Multiline : RegexOptions.IgnoreCase | RegexOptions.Multiline;
                string pattern = wholeWord && !searchText.Contains(@"\b") ?
                    $@"\b{searchText}\b" : searchText;

                try
                {
                    Regex regex = new Regex(pattern, options);
                    MatchCollection matches = regex.Matches(searchArea);

                    if (matches.Count == 0)
                        return -1;

                    Match foundMatch = null;

                    if (searchUp)
                    {
                        foreach (Match m in matches)
                        {
                            if (m.Index < startPosition)
                            {
                                foundMatch = m;
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    else
                    {
                        foreach (Match m in matches)
                        {
                            if (m.Index >= startPosition)
                            {
                                foundMatch = m;
                                break;
                            }
                        }
                    }
                    return foundMatch?.Index ?? -1;
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show(findReplaceDialog, $"Invalid regular expression:\n{ex.Message}", "Search",
                                    MessageBoxButtons.OK, MessageBoxIcon.None);
                    return -1;
                }

            }

            StringComparison comparison = matchCase ?
                    StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

            if (searchUp)
            {
                for (int pos = Math.Min(startPosition, searchArea.Length - 1); pos >= 0; pos--)
                {
                    int foundPos = searchArea.LastIndexOf(searchText, pos, comparison);
                    if (foundPos == -1) break;

                    if (!wholeWord || IsWholeWord(searchArea, foundPos, searchText.Length))
                    {
                        return foundPos;
                    }

                    pos = foundPos;
                }
            }
            else
            {
                for (int pos = startPosition; pos <= searchArea.Length - searchText.Length; pos++)
                {
                    int foundPos = searchArea.IndexOf(searchText, pos, comparison);
                    if (foundPos == -1) break;

                    if (!wholeWord || IsWholeWord(searchArea, foundPos, searchText.Length))
                    {
                        return foundPos;
                    }

                    pos = foundPos + searchText.Length - 1;
                }
            }

            return -1;
        }

        public static bool IsWholeWord(string text, int matchIndex, int matchLength)
        {
            bool validStart = matchIndex == 0 || !char.IsLetterOrDigit(text[matchIndex - 1]);

            bool validEnd = matchIndex + matchLength >= text.Length || !char.IsLetterOrDigit(text[matchIndex + matchLength]);

            return validStart && validEnd;
        }

        public void UpdateSelection(int start, int length)
        {
            if (isPerformingSearch)
            {
                return;
            }

            savedSelectionStart = start;
            savedSelectionLength = length;
            useSavedSelection = length > 0;
            searchCurrentPosition = -1;

            if (findReplaceDialog != null && !findReplaceDialog.IsDisposed)
            {
                findReplaceDialog.UpdateScopeAvailability(useSavedSelection);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F3)
            {
                FindNextWithoutDialog();
                return true;
            }

            if (keyData == Keys.F4)
            {
                ReplaceNextWithoutDialog();
                return true;
            }

            if (keyData == Keys.Escape && findReplaceDialog != null && findReplaceDialog.Visible)
            {
                findReplaceDialog.Hide();
                textBox1.Focus();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
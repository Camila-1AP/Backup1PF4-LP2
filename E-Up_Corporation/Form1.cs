using E_Up_Corporation.Acrilico;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static E_Up_Corporation.Acrilico.blur;

namespace E_Up_Corporation
{
    public partial class Form1 : Form
    {
        private Form blurForm; // <-- Aquí se declara a nivel de clase
        [DllImport("user32.dll")]

        internal static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

        private uint _blurOpacity;

        public double BlurOpacity
        {
            get { return _blurOpacity; }
            set { _blurOpacity = (uint)value; EnableBlur(blurForm); }
        }

        private uint _blurBackgroundColor = 0x990000; // Default to white
        private void EnableBlur(Form form)
        {
            var accent = new AccentPolicy();
            accent.AccentState = AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND;

            // Ajusta el color de fondo con opacidad
            accent.GradientColor = (_blurOpacity << 24) | (_blurBackgroundColor & 0xFFFFFF);

            var accentStructSize = Marshal.SizeOf(accent);
            var accentPtr = Marshal.AllocHGlobal(accentStructSize);
            Marshal.StructureToPtr(accent, accentPtr, false);

            var data = new WindowCompositionAttributeData();
            data.Attribute = WindowCompositionAttrinute.WCA_ACCENT_POLICY;
            data.SizeOfData = accentStructSize;
            data.Data = accentPtr;

            SetWindowCompositionAttribute(form.Handle, ref data);
            Marshal.FreeHGlobal(accentPtr);

            /*var accent = new AccentPolicy();
            accent.AccentState = AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND;
            //24
            accent.GradientColor = (_blurOpacity << 50) | (_blurBackgroundColor & 0xFFFFFF); // White color with specified opacity
            var accentStructSize = Marshal.SizeOf(accent);
            var accentPtr = Marshal.AllocHGlobal(accentStructSize);
            Marshal.StructureToPtr(accent, accentPtr, false);
            var data = new WindowCompositionAttributeData();
            data.Attribute = WindowCompositionAttrinute.WCA_ACCENT_POLICY;
            data.SizeOfData = accentStructSize;
            data.Data = accentPtr;
            SetWindowCompositionAttribute(Handle, ref data);
            Marshal.FreeHGlobal(accentPtr);*/
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            BackColor = System.Drawing.ColorTranslator.FromHtml("#010000");
            //EnableBlur();

            // ---------- Aquí va el código del formulario hijo ----------
            var blurForm = new Form();
            blurForm.FormBorderStyle = FormBorderStyle.None;
            blurForm.BackColor = Color.Lime; // Color arbitrario que NO se usará en el blur
            blurForm.TransparencyKey = Color.Lime; // Todo lo que sea 'Lime' será transparente

            //blurForm.BackColor = Color.FromArgb(transparent);
            blurForm.StartPosition = FormStartPosition.Manual;
            blurForm.Location = panel1.PointToScreen(Point.Empty);
            blurForm.TopMost = true;        // Para que siempre quede encima del panel
            blurForm.Size = panel1.Size;
            blurForm.Show();

            EnableBlur(blurForm); // Aplica tu función de blur a este formulario hijo



        }

        protected override void OnHandleCreated(EventArgs e)
        {
            //App.EnableAcrylic(this, Color.Transparent);
            base.OnHandleCreated(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Color.Transparent);
        }

        private void panel1_Resize(object sender, EventArgs e)
        {

            if (blurForm == null)
                return; // Todavía no está creado, salimos

            // Actualizar posición y tamaño del formulario hijo
            blurForm.Location = panel1.PointToScreen(Point.Empty);
            blurForm.Size = panel1.Size;
            
        }
    }
}

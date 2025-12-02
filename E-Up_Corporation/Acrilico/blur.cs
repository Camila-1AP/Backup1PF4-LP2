using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


namespace E_Up_Corporation.Acrilico
{
    internal class blur
    {
        // La clase puede permanecer vacía o contener métodos/propiedades según sea necesario
    
        // Reemplaza las constantes mal declaradas por un enum para corregir CS1519 e IDE1007
        internal enum AccentState
        {
            ACCENT_DISABLED = 0,
            ACCENT_ENABLE_GRADIENT = 1,
            ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,
            ACCENT_ENABLE_BLURBEHIND = 3,
            ACCENT_ENABLE_ACRYLICBLURBEHIND = 4,
            ACCENT_ENABLE_HOSTBACKDROP = 5,
        }

        [StructLayout(LayoutKind.Sequential)]

        internal struct AccentPolicy
        {
            public AccentState AccentState;
            public uint AccentFlangs;
            public uint GradientColor;
            public uint AnimationId;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct WindowCompositionAttributeData
        {
            public WindowCompositionAttrinute Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }

        internal enum WindowCompositionAttrinute
        {
            WCA_ACCENT_POLICY = 19
        }

    }


}

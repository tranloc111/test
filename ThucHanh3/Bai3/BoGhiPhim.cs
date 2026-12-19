using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace ThucHanh3.Bai3;

// Ghi nhận phím gõ toàn cục trên Windows bằng WH_KEYBOARD_LL (dùng trong phòng lab).
internal sealed class BoGhiPhim : IDisposable
{
    private const int WH_KEYBOARD_LL = 13;
    private const int WM_KEYDOWN = 0x0100;
    private const int WM_SYSKEYDOWN = 0x0104;

    private delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

    private readonly HookProc proc;
    private readonly System.Windows.Forms.Timer boDem = new() { Interval = 120 };
    private readonly StringBuilder choGui = new();
    private readonly object khoa = new();
    private IntPtr hook = IntPtr.Zero;
    private Action<string>? khiCoPhim;

    public bool DangChay
    {
        get
        {
            return hook != IntPtr.Zero;
        }
    }

    public BoGhiPhim()
    {
        proc = XuLyHook;
        boDem.Tick += BoDem_Tick;
    }

    private void BoDem_Tick(object? sender, EventArgs e)
    {
        DayPhim();
    }

    public void Bat(Action<string> nhanPhim)
    {
        khiCoPhim = nhanPhim;
        if (hook != IntPtr.Zero) return;
        using var tienTrinh = Process.GetCurrentProcess();
        using var module = tienTrinh.MainModule;
        IntPtr hMod = module != null ? GetModuleHandle(module.ModuleName) : IntPtr.Zero;
        hook = SetWindowsHookEx(WH_KEYBOARD_LL, proc, hMod, 0);
        if (hook == IntPtr.Zero)
            throw new InvalidOperationException("Không thể bật hook bàn phím.");
        boDem.Start();
    }

    public void Tat()
    {
        boDem.Stop();
        if (hook != IntPtr.Zero)
        {
            UnhookWindowsHookEx(hook);
            hook = IntPtr.Zero;
        }
        DayPhim();
        khiCoPhim = null;
    }

    private void DayPhim()
    {
        string text;
        lock (khoa)
        {
            if (choGui.Length == 0) return;
            text = choGui.ToString();
            choGui.Clear();
        }
        khiCoPhim?.Invoke(text);
    }

    private IntPtr XuLyHook(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN))
        {
            int vk = Marshal.ReadInt32(lParam);
            int scan = Marshal.ReadInt32(lParam, 4);
            string kyTu = DichPhim(vk, scan);
            if (kyTu.Length > 0)
            {
                lock (khoa) choGui.Append(kyTu);
            }
        }
        return CallNextHookEx(hook, nCode, wParam, lParam);
    }

    private static string DichPhim(int vk, int scan)
    {
        switch ((Keys)vk)
        {
            case Keys.Back: return "[Backspace]";
            case Keys.Return: return "[Enter]";
            case Keys.Tab: return "[Tab]";
            case Keys.Escape: return "[Esc]";
            case Keys.Delete: return "[Del]";
            case Keys.Left: return "[Left]";
            case Keys.Right: return "[Right]";
            case Keys.Up: return "[Up]";
            case Keys.Down: return "[Down]";
            case Keys.LWin:
            case Keys.RWin: return "[Win]";
            case Keys.LShiftKey:
            case Keys.RShiftKey:
            case Keys.ShiftKey:
            case Keys.LControlKey:
            case Keys.RControlKey:
            case Keys.ControlKey:
            case Keys.LMenu:
            case Keys.RMenu:
            case Keys.Menu:
            case Keys.Capital:
                return "";
        }

        byte[] trangThai = new byte[256];
        if ((GetAsyncKeyState((int)Keys.ShiftKey) & 0x8000) != 0) trangThai[(int)Keys.ShiftKey] = 0x80;
        if ((GetKeyState((int)Keys.Capital) & 0x0001) != 0) trangThai[(int)Keys.Capital] = 0x01;
        if ((GetAsyncKeyState((int)Keys.ControlKey) & 0x8000) != 0) trangThai[(int)Keys.ControlKey] = 0x80;
        if ((GetAsyncKeyState((int)Keys.Menu) & 0x8000) != 0) trangThai[(int)Keys.Menu] = 0x80;

        IntPtr cuaSo = GetForegroundWindow();
        uint luong = GetWindowThreadProcessId(cuaSo, IntPtr.Zero);
        IntPtr boGo = GetKeyboardLayout(luong);

        var sb = new StringBuilder(8);
        int ketQua = ToUnicodeEx((uint)vk, (uint)scan, trangThai, sb, sb.Capacity, 0, boGo);
        if (ketQua > 0)
        {
            string s = sb.ToString(0, ketQua);
            if (ChuaKyTuDieuKhien(s)) return s;
            return "";
        }
        return $"[{(Keys)vk}]";
    }

    private static bool ChuaKyTuDieuKhien(string text)
    {
        foreach (char kyTu in text)
        {
            if (char.IsControl(kyTu)) return false;
        }
        return true;
    }

    public void Dispose()
    {
        Tat();
        boDem.Dispose();
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandle(string? lpModuleName);

    [DllImport("user32.dll")]
    private static extern short GetKeyState(int nVirtKey);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr processId);

    [DllImport("user32.dll")]
    private static extern IntPtr GetKeyboardLayout(uint idThread);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int ToUnicodeEx(uint wVirtKey, uint wScanCode, byte[] lpKeyState,
        [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pwszBuff, int cchBuff, uint wFlags, IntPtr dwhkl);
}

namespace ThucHanh3.Bai3;

internal record TinDieuKhien(
    string Loai,
    string Lenh = "",
    string NoiDung = "",
    bool ThanhCong = true,
    int Rong = 0,
    int Cao = 0);

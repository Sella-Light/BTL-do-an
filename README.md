# Cánh tay robot 3 bậc tự do + băng tải phân loại màu

Thư mục:
- `ESP32_RobotBangTai/ESP32_RobotBangTai.ino`: code nạp cho ESP32 (Arduino IDE)
- `WinForm_RobotBangTai/`: giao diện WinForm C# (`RobotBangTai.csproj`, `Program.cs`, `MainForm.cs`, `MainForm.Designer.cs`, `Links.cs`, `Kinematics.cs`)
- `Python_DongHoc/dong_hoc.py`: tính động học thuận/ngược, vẽ vùng làm việc (đã nhập số đo D1=98, L1=106, L2=155,3, a=25,7 mm)

## 1. Kịch bản hoạt động (chế độ TỰ ĐỘNG)

1. Băng tải chạy.
2. Cảm biến hồng ngoại LM393 phát hiện vật thì băng dừng.
3. TCS3200 đọc màu (lấy trung bình 5 lần), so với các mẫu đã "học" để xếp vào Đỏ / Xanh lá / Xanh dương / Khác.
4. Nếu điểm gắp nằm sau cảm biến, băng chạy thêm `TRAVEL` ms rồi dừng.
5. Cánh tay thực hiện: mở kẹp → ABOVE → PICK → đóng kẹp → ABOVE → BIN_(màu) → mở kẹp → HOME.
6. Bộ đếm theo màu tăng lên, băng chạy tiếp.

## 2. Sơ đồ nối dây

| Linh kiện | Chân linh kiện | Nối tới |
|---|---|---|
| Servo đế | Tín hiệu (cam) | GPIO 13 |
| Servo vai | Tín hiệu | GPIO 14 |
| Servo khuỷu | Tín hiệu | GPIO 27 |
| Servo kẹp | Tín hiệu | GPIO 26 |
| 4 servo | Đỏ (+) / Nâu (−) | +5V / GND của nguồn tổ ong |
| L298N | ENA (**tháo jumper ENA**) | GPIO 25 |
| L298N | IN1 / IN2 | GPIO 33 / GPIO 32 |
| L298N | OUT1 / OUT2 | Động cơ JGA25-370 |
| L298N | 12V / GND | Đầu ra XL6009 (+) / (−) |
| XL6009 | IN+ / IN− | +5V / GND nguồn tổ ong |
| LM393 | VCC / GND / OUT | 3V3 / GND / GPIO 34 |
| TCS3200 | VCC / GND | 3V3 / GND |
| TCS3200 | S0 / S1 / S2 / S3 | GPIO 21 / 22 / 19 / 18 |
| TCS3200 | OUT | GPIO 35 |
| TCS3200 | OE (nếu có) | GND |
| Nút dừng mềm (2 chân) | Chân 1 / chân 2 | GPIO 23 / GND |
| Công tắc 5A | Nối tiếp trên dây +5V | Chỉ cấp cho servo + XL6009 (ESP32 không đi qua công tắc) |
| ESP32 | VIN / GND | +5V / GND nguồn tổ ong (hoặc chỉ cắm USB khi test) |

Sơ đồ nguồn:
```
220V ─[phích]─[công tắc tổng]─ Nguồn tổ ong 5V 10A (L, N, ⏚)
5V (+) ─[công tắc 5A "TẮT SERVO"]─┬─ V+ 4 servo (+ tụ 1000µF 10V)
                                  └─ XL6009 → 12V → L298N → động cơ băng tải
5V (+) ─────────────────────────── ESP32 VIN
GND chung tất cả
```

Lưu ý về nguồn:
- **Tất cả GND phải nối chung**: nguồn tổ ong, ESP32, L298N, XL6009, cảm biến.
- Dây nguồn servo (+5V/GND) phải đi bằng **dây to hoặc cầu đấu (domino)**, **không đi qua thanh nguồn testboard**. Bốn MG996R có thể kéo vài ampe nên testboard sẽ nóng và sụt áp. Testboard chỉ dùng cho dây tín hiệu.
- Gắn tụ 1000 µF sát cụm servo, đúng cực (chân dài là +, vạch trắng là −). **Tụ 10V chỉ gắn ở đường 5V, không gắn ở đường 12V.**
- Chỉnh biến trở XL6009 (đo bằng đồng hồ, **trước khi** nối vào L298N) ra đúng điện áp định mức của động cơ: 12V nếu là JGA25-370 12V, 6V nếu là loại 6V.
- Cấp TCS3200 và LM393 bằng **3,3V** để chân OUT không vượt 3,3V. Chân GPIO của ESP32 không chịu được 5V.
- Không nối chân 5V-out của L298N vào ESP32.

## 3. Nạp code ESP32

1. Arduino IDE → Boards Manager: cài **esp32 by Espressif**.
2. Library Manager: cài **ESP32Servo** (Kevin Harrington), bản 3.x trở lên nếu core ESP32 là 3.x.
3. Chọn board **ESP32 Dev Module** và đúng cổng COM, rồi bấm Upload.
4. Mở Serial Monitor (115200, chọn *Newline*), gõ `PING`. Nếu nhận được `PONG` là chạy.

## 4. Chạy WinForm

- **Visual Studio 2022** (.NET 8): mở `RobotBangTai.csproj` rồi chạy (F5). Gói NuGet `System.IO.Ports` sẽ tự tải về.
- Nếu dùng **.NET Framework 4.x**: tạo project *Windows Forms App (.NET Framework)*, xóa `Form1`, thêm `MainForm.cs`, `MainForm.Designer.cs`, `Links.cs`, `Kinematics.cs` và `Program.cs` vào. Không cần gói NuGet.
- **Chỉnh giao diện bằng kéo-thả:** trong Solution Explorer, nhấp đúp `MainForm.cs` để mở chế độ Design. Có thể đổi vị trí, cỡ chữ, màu… của nút rồi lưu lại.
  - `MainForm.Designer.cs`: Visual Studio tự sinh khi chỉnh Design, không sửa tay.
  - `MainForm.cs`: phần xử lý (kết nối, gửi lệnh, nhận dữ liệu). Bấm F7 để xem code.
  - Không đổi thuộc tính **Name** của các control có sẵn, vì code đang gọi theo tên đó.
- **Đóng Serial Monitor của Arduino IDE trước khi bấm Kết nối**, vì mỗi cổng COM chỉ một chương trình mở được.

## 4b. Kết nối kép USB + Bluetooth (dự phòng)

ESP32 nhận lệnh từ **cả USB và Bluetooth cùng lúc**, và gửi dữ liệu ra **cả hai** đường.
Trên Windows, Bluetooth của ESP32 hiện ra như **một cổng COM**, nên WinForm mở **2 cổng COM** song song:
- Lệnh đi qua đường **ưu tiên** (USB hoặc Bluetooth), đường còn lại chạy dự phòng.
- Nếu đường đang dùng không nhận được dữ liệu trong **2 giây** (rút cáp, mất sóng Bluetooth…), WinForm **tự chuyển** sang đường kia.
- Đường bị lỗi được **tự kết nối lại** mỗi 3 giây. Khi đường ưu tiên hoạt động lại, WinForm tự quay về đường đó.
- Nhật ký ghi `[USB]` hoặc `[Bluetooth]` sau mỗi lệnh để biết lệnh đi qua đường nào.

**Yêu cầu:** ESP32 **bản thường** (ESP32-WROOM, chọn board *ESP32 Dev Module*). ESP32-S2, S3 và C3 **không có Bluetooth Classic** nên không dùng được cách này. Máy tính phải có Bluetooth (laptop thường có sẵn; máy bàn cần USB Bluetooth).

**Ghép đôi lần đầu (Windows 10/11):**
1. Nạp code, cấp nguồn ESP32.
2. *Settings → Bluetooth & devices → Add device → Bluetooth*, chọn **RobotArm-ESP32** để ghép đôi (không cần mã PIN).
3. Tìm số cổng COM: *Control Panel → Devices and Printers*, hoặc *More Bluetooth settings → tab **COM Ports***. Windows tạo **2 cổng** cho ESP32: chọn cổng **Outgoing** (ví dụ COM7), không chọn cổng Incoming.
4. Trên WinForm: ô **USB** chọn cổng của cáp USB, ô **Bluetooth** chọn cổng Outgoing ở bước 3, rồi bấm **Kết nối**.

Lưu ý:
- Cổng Bluetooth mở lần đầu có thể mất **vài giây**; WinForm tự thử lại, không bị treo.
- Tên Bluetooth đổi được ở dòng `BT_NAME` đầu file `.ino`.
- Nếu Arduino báo **"Sketch too big"**: chọn *Tools → Partition Scheme → **Huge APP (3MB No OTA)*** rồi nạp lại, vì thư viện Bluetooth khá nặng.
- Script Python `--send` cũng gửi được qua cổng COM Bluetooth (đóng WinForm trước).
- **Khi demo:** đang chạy tự động thì rút cáp USB. Nhật ký sẽ hiện "↪ Chuyển sang Bluetooth" và robot vẫn chạy tiếp.

## 4c. Homing

- **Khi bật nguồn:** ESP32 bật **lần lượt** từng servo, cách nhau 0,6 s, theo thứ tự **kẹp → khuỷu → vai → đế**, và đưa từng servo về góc HOME đã lưu. Bật lần lượt để tránh 4 servo cùng giật làm sụt áp, và để tay thu gọn trước rồi mới xoay.
- **Nút HOMING trên WinForm** (lệnh `HOME`): dừng băng tải, mở kẹp, đưa từng khớp về HOME một cách mượt. Nếu đang ở chế độ tự động thì hệ thống chuyển về thủ công.
- **Bấm TỰ ĐỘNG:** luôn homing trước, xong mới chạy băng.
- Trong lúc homing, ô Trạng thái hiện `HOMING`.
- Servo MG996R không có cảm biến vị trí, nên "homing" ở đây là đưa về vị trí HOME đã dạy, không dò công tắc hành trình. **Nhớ dạy vị trí HOME** sao cho tay thu gọn, không chạm băng tải.

## 4d. Tọa độ đầu kẹp (động học trên WinForm)

Nhóm **"8. Tọa độ đầu kẹp (cm)"** trên WinForm:
- **Hiện tại:** WinForm tính **X, Y, Z** của tâm kẹp bằng **động học thuận** từ góc 3 servo trong mỗi dòng `STAT` (5 lần/giây), nên con số chạy theo tay cả ở chế độ tự động.
- **Đi tới** (chỉ ở chế độ thủ công): nhập X, Y, Z, WinForm giải **động học ngược** (ưu tiên nghiệm khuỷu trên) rồi gửi `SERVO 0/1/2` xuống ESP32. Điểm ngoài tầm với hoặc vượt giới hạn góc sẽ báo lỗi, không gửi lệnh.
- **Lấy:** chép tọa độ hiện tại vào ô nhập. Tiện để dạy vị trí: đưa tay tới chỗ cần, bấm Lấy, chỉnh nhẹ X/Y/Z, bấm Đi tới, rồi Lưu góc hiện tại.

Hệ trục: gốc tại tâm trục servo đế, trên mặt bàn; X hướng ra trước, Y sang trái, Z lên trên.

**Thông số động học** nằm trong `WinForm_RobotBangTai/Kinematics.cs` (D1, L1, L2, A, ServoZero, ServoDir, ServoMin/Max, ZMin). Các số này **phải giống** đầu file `Python_DongHoc/dong_hoc.py`. Công thức hai nơi giống nhau và đã được kiểm chứng cho kết quả trùng khớp.

## 5. Quy trình chạy lần đầu

1. Kết nối, chọn chế độ **THỦ CÔNG**.
2. **Dạy góc kẹp**: kéo thanh "Kẹp" tới góc mở vừa đủ rồi bấm *Lưu góc kẹp MỞ*. Làm tương tự với góc kẹp ôm chặt phôi rồi bấm *Lưu góc kẹp ĐÓNG*.
3. **Dạy vị trí**: với mỗi vị trí HOME, ABOVE, PICK, BIN_R, BIN_G, BIN_B, BIN_X, kéo thanh trượt cho tay tới đúng chỗ, chọn tên vị trí rồi bấm *Lưu góc hiện tại*.
4. **Học màu**: đặt phôi đỏ dưới cảm biến (trong hộp che sáng) rồi bấm *Học ĐỎ*. Làm tương tự với xanh lá và xanh dương.
5. Đo thời gian vật đi từ cảm biến tới điểm gắp rồi nhập vào ô *Thời gian… (ms)*. Để 0 nếu đặt cùng chỗ.
6. Bấm *Chạy thử* từng màu để kiểm tra đường đi của tay.
7. Bấm **TỰ ĐỘNG**.

Mọi thông số (vị trí, mẫu màu, tốc độ) được lưu trong bộ nhớ flash của ESP32, nên mất điện không mất dữ liệu.

## 6. Giao thức (giống nhau cho USB 115200 và Bluetooth, mỗi lệnh một dòng)

PC → ESP32:

| Lệnh | Ý nghĩa |
|---|---|
| `PING` | Kiểm tra kết nối, ESP32 trả về `PONG` |
| `MODE AUTO` / `MODE MANUAL` | Đổi chế độ |
| `STOP` | Dừng khẩn cấp (về thủ công, tắt băng) |
| `HOME` | Homing: dừng băng, mở kẹp, đưa từng khớp về HOME (khuỷu → vai → đế) |
| `SERVO i góc` | Đặt góc khớp i (0 = đế, 1 = vai, 2 = khuỷu, 3 = kẹp) |
| `GRIP OPEN` / `GRIP CLOSE` | Mở / đóng kẹp |
| `SPEED x` | Tốc độ servo (độ mỗi 20 ms, 0,3–10) |
| `CONV ON` / `CONV OFF`, `CONVSPD 0–100` | Chạy / dừng băng tải, đặt tốc độ |
| `SAVEPOSE tên` | Lưu góc hiện tại vào HOME/ABOVE/PICK/BIN_R/BIN_G/BIN_B/BIN_X |
| `SAVEGRIP OPEN` / `SAVEGRIP CLOSE` | Lưu góc kẹp |
| `GOTO tên` | Đưa tay tới vị trí đã lưu |
| `TEST R/G/B/X` | Chạy thử một chu trình gắp–thả |
| `READCOLOR` | Đọc màu ngay |
| `LEARN R/G/B` | Học mẫu màu |
| `SET TRAVEL ms`, `SET TOL n` | Thời gian chạy tới điểm gắp; ngưỡng màu |
| `GETCFG`, `COUNTRESET`, `RESETCFG` | Đọc cấu hình, xóa bộ đếm, khôi phục mặc định |

ESP32 → PC:

| Dòng | Ý nghĩa |
|---|---|
| `STAT A/M trạng_thái băng ir g0 g1 g2 g3` | Gửi mỗi 200 ms |
| `COLOR c r g b` | Kết quả đọc màu |
| `COUNT đỏ xanh_lá xanh_dương khác` | Bộ đếm |
| `POSE`, `GRIPCFG`, `COLREF`, `CFG` | Cấu hình |
| `LOG …`, `ERR …` | Thông báo, lỗi |

## 7. Xử lý sự cố

- **Servo giật hoặc ESP32 tự khởi động lại**: nguồn servo yếu hoặc chưa nối chung GND. Kiểm tra lại dây nguồn và tụ.
- **Băng tải chạy ngược chiều**: đảo hai dây động cơ ở OUT1 và OUT2.
- **Hồng ngoại báo sai**: chỉnh biến trở trên module LM393. Đèn báo sáng nghĩa là module đang thấy vật.
- **Đọc màu không ổn định**: che sáng kỹ, giữ khoảng cách từ cảm biến tới vật cố định (1–2 cm), rồi học lại mẫu màu.
- **Bluetooth không kết nối được**: kiểm tra đã ghép đôi chưa, đã chọn đúng cổng **Outgoing** chưa. Thử gỡ thiết bị (Remove device) rồi ghép đôi lại. Khoảng cách nên dưới 5–10 m.
- **Tay va chạm cơ khí**: chỉnh mảng `ANG_MIN` và `ANG_MAX` đầu file `.ino`.

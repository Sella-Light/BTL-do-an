/*
 * ============================================================
 *  CANH TAY ROBOT 3 BAC TU DO + BANG TAI PHAN LOAI MAU
 *  Vi dieu khien : ESP32 (30 hoac 38 chan)
 *  Thu vien can  : ESP32Servo (Kevin Harrington) - cai trong Library Manager
 *                  Preferences (co san trong core ESP32)
 *  Giao tiep PC  : USB Serial 115200 VA Bluetooth SPP "RobotArm-ESP32" (dung song song)
 *                  Moi lenh 1 dong, ket thuc bang '\n'. Du lieu gui ra CA HAI duong.
 * ============================================================
 *
 *  KICH BAN TU DONG:
 *   Bang tai chay -> cam bien hong ngoai thay vat -> dung bang
 *   -> doc mau TCS3200 -> (neu can) chay bang them TRAVEL ms toi diem gap
 *   -> canh tay gap vat -> tha vao khay theo mau -> ve HOME -> bang chay tiep
 *
 *  SO DO CHAN (doi o phan PIN neu ban noi khac):
 *   Servo de (base)      -> GPIO 13
 *   Servo vai (shoulder) -> GPIO 14
 *   Servo khuyu (elbow)  -> GPIO 27
 *   Servo kep (gripper)  -> GPIO 26
 *   L298N ENA            -> GPIO 25 (PWM toc do)  (thao jumper ENA)
 *   L298N IN1            -> GPIO 33
 *   L298N IN2            -> GPIO 32
 *   Hong ngoai LM393 OUT -> GPIO 34 (LOW = co vat)
 *   TCS3200 S0,S1,S2,S3  -> GPIO 21, 22, 19, 18
 *   TCS3200 OUT          -> GPIO 35
 *   Nut dung mem (2 chan)-> GPIO 23 va GND (dung dien tro keo len noi)
 *   TCS3200 & LM393 cap nguon 3.3V cua ESP32 (de chan OUT ra muc 3.3V)
 */

#include <ESP32Servo.h>
#include <Preferences.h>
#include "BluetoothSerial.h"
#include <stdarg.h>

// ======================= KIEU DU LIEU DUNG CHUNG =======================
// Dat o DAU FILE: Arduino IDE tu chen khai bao ham (prototype) truoc ham dau tien,
// nen moi kieu dung trong tham so ham phai duoc khai bao truoc do.
enum StepType { ST_POSE, ST_GRIP, ST_WAIT, ST_JOINT };   // ST_JOINT: dua 1 khop ve goc HOME
struct Step { StepType t; int v; };

// ======================= BLUETOOTH =======================
// Dung Bluetooth Classic (SPP) - chi co tren ESP32 ban thuong (ESP32-WROOM / ESP32 Dev Module),
// KHONG co tren ESP32-S2 / S3 / C3.
#if !defined(CONFIG_BT_ENABLED) || !defined(CONFIG_BLUEDROID_ENABLED)
#error "Bluetooth chua bat. Chon board 'ESP32 Dev Module' (ESP32 ban thuong)."
#endif
const char* BT_NAME = "RobotArm-ESP32";      // ten hien tren may tinh khi ghep doi
BluetoothSerial SerialBT;
bool btWasConnected = false;

// Gui 1 chuoi ra ca USB va Bluetooth
void outRaw(const char* s) {
  Serial.print(s);
  if (SerialBT.hasClient()) SerialBT.print(s);
}
void outf(const char* fmt, ...) {
  char buf[192];
  va_list ap;
  va_start(ap, fmt);
  vsnprintf(buf, sizeof(buf), fmt, ap);
  va_end(ap);
  outRaw(buf);
}
void outln(const String &s) {
  String t = s + "\n";
  outRaw(t.c_str());
}

// ======================= PIN =======================
const int SERVO_PIN[4] = {13, 14, 27, 26};   // de, vai, khuyu, kep
const int MOTOR_ENA = 25;
const int MOTOR_IN1 = 33;
const int MOTOR_IN2 = 32;
const int IR_PIN    = 34;
const int TCS_S0 = 21, TCS_S1 = 22, TCS_S2 = 19, TCS_S3 = 18, TCS_OUT = 35;
const int ESTOP_PIN = 23;                     // nut dung mem: bam = noi GND

// Gioi han goc tung khop de tranh va cham co khi (chinh lai theo thuc te)
// Da do 04/12: de 0-180, vai 40 (dung dung) - 132 (nam ngang), khuyu 0 (thang) - 101, kep 0-85
const int ANG_MIN[4] = {0,   40,  0,   0};
const int ANG_MAX[4] = {180, 132, 101, 85};

// ======================= TU THE (POSE) =======================
// Moi pose gom 3 goc: de, vai, khuyu. Kep dieu khien rieng.
enum PoseId { P_HOME = 0, P_ABOVE, P_PICK, P_BIN_R, P_BIN_G, P_BIN_B, P_BIN_X, POSE_COUNT };
const char* POSE_NAME[POSE_COUNT] = {"HOME", "ABOVE", "PICK", "BIN_R", "BIN_G", "BIN_B", "BIN_X"};

struct Config {
  int pose[POSE_COUNT][3];
  int gripOpen;
  int gripClose;
  int colRef[3][3];       // mau mau hoc duoc: [R/G/B][r,g,b] (do rong xung us)
  int colorTol;           // 0 = luon chon mau gan nhat; >0 = xa hon nguong -> X
  int travelMs;           // thoi gian chay bang tu cam bien toi diem gap (0 = cung cho)
  int convSpeed;          // % toc do bang tai
  float servoStep;        // do moi chu ky 20ms
  uint32_t magic;
};
const uint32_t CFG_MAGIC = 0xB0A70002;   // doi so nay -> ESP32 nap lai gia tri mac dinh
Config cfg;

void loadDefaults() {
  int def[POSE_COUNT][3] = {
    // Tinh bang dong hoc nguoc tu toa do (cm), ban kinh lam viec ~21,5 cm quanh truc de
    {90,  40,  90},   // HOME   - tay tren dung dung, tay truoc nam ngang (17, 0, 22)
    {90,  86,  89},   // ABOVE  - tren diem gap      (21.5, 0, 8)
    {90,  105, 81},   // PICK   - ha xuong gap       (21.5, 0, 3)
    {30,  89,  88},   // BIN_R  - xoay phai 60 do    z = 7
    {150, 89,  88},   // BIN_G  - xoay trai 60 do
    {0,   89,  88},   // BIN_B  - xoay phai 90 do
    {180, 89,  88},   // BIN_X  - xoay trai 90 do (mau khac)
  };
  memcpy(cfg.pose, def, sizeof(def));
  cfg.gripOpen  = 13;     // da do 04/12
  cfg.gripClose = 49;
  int ref[3][3] = {{40, 120, 100}, {110, 60, 90}, {120, 90, 50}};
  memcpy(cfg.colRef, ref, sizeof(ref));
  cfg.colorTol  = 0;
  cfg.travelMs  = 0;
  cfg.convSpeed = 70;
  cfg.servoStep = 1.5f;
  cfg.magic     = CFG_MAGIC;
}

Preferences prefs;
void saveConfig() {
  prefs.begin("robot", false);
  prefs.putBytes("cfg", &cfg, sizeof(cfg));
  prefs.end();
}
void loadConfig() {
  prefs.begin("robot", true);
  size_t n = prefs.getBytes("cfg", &cfg, sizeof(cfg));
  prefs.end();
  if (n != sizeof(cfg) || cfg.magic != CFG_MAGIC) {
    loadDefaults();
    saveConfig();
  }
}

// ======================= SERVO (chuyen dong muot) =======================
// Profile van toc HINH THANG cho tung khop:
//   - tang toc tu tu khi bat dau, giam toc tu tu khi gan toi dich (khong giat)
//   - van toc toi da = cfg.servoStep (do / 20ms)  -> vd 1.5 = 75 do/s
//   - gia toc = van toc toi da * ACCEL_FACTOR (1/s) -> 3.0: dat toc do toi da sau ~0.33s
// Xung PWM tinh bang micro giay (writeMicroseconds) nen min hon 1 do.
Servo sv[4];
float curAng[4];
float vel[4] = {0, 0, 0, 0};     // van toc hien tai (do/s)
int   tgtAng[4];
unsigned long lastServoMs = 0;
const float ACCEL_FACTOR = 3.0f;
const int SERVO_US_MIN = 500;     // xung ung voi 0 do  (MG996R)
const int SERVO_US_MAX = 2400;    // xung ung voi 180 do

int angleToUs(float a) {
  return (int)(SERVO_US_MIN + a * (SERVO_US_MAX - SERVO_US_MIN) / 180.0f + 0.5f);
}

void setTarget(int i, int a) {
  tgtAng[i] = constrain(a, ANG_MIN[i], ANG_MAX[i]);
}
void setPose(int p) {
  for (int i = 0; i < 3; i++) setTarget(i, cfg.pose[p][i]);
}
void updateServos() {
  unsigned long now = millis();
  if (now - lastServoMs < 20) return;
  float dt = (now - lastServoMs) / 1000.0f;
  lastServoMs = now;
  if (dt > 0.1f) dt = 0.1f;

  float vmax = cfg.servoStep * 50.0f;          // do/s
  float amax = vmax * ACCEL_FACTOR;            // do/s^2
  for (int i = 0; i < 4; i++) {
    float d = tgtAng[i] - curAng[i];
    if (fabsf(d) < 0.05f && fabsf(vel[i]) < 1.0f) {   // da toi dich
      curAng[i] = tgtAng[i]; vel[i] = 0;
    } else {
      // van toc mong muon: khong qua vmax, va du nho de kip phanh truoc dich
      float vstop = sqrtf(2.0f * amax * fabsf(d));
      float vdes = (d > 0 ? 1.0f : -1.0f) * fminf(vmax, vstop);
      float dv = vdes - vel[i];
      float maxdv = amax * dt;
      if (dv > maxdv) dv = maxdv; else if (dv < -maxdv) dv = -maxdv;
      vel[i] += dv;
      float step = vel[i] * dt;
      if (step * d > 0 && fabsf(step) >= fabsf(d)) { curAng[i] = tgtAng[i]; vel[i] = 0; }
      else curAng[i] += step;
    }
    sv[i].writeMicroseconds(angleToUs(curAng[i]));
  }
}
bool servosReached() {
  for (int i = 0; i < 4; i++)
    if (fabsf(curAng[i] - tgtAng[i]) > 0.5f) return false;
  return true;
}

// ======================= BANG TAI =======================
ESP32PWM motorPwm;
bool convOn = false;
void conveyor(bool on) {
  convOn = on;
  digitalWrite(MOTOR_IN1, on ? HIGH : LOW);
  digitalWrite(MOTOR_IN2, LOW);
  motorPwm.writeScaled(on ? cfg.convSpeed / 100.0 : 0.0);
}

// ======================= HONG NGOAI =======================
bool irRaw() { return digitalRead(IR_PIN) == LOW; }   // LOW = co vat
bool irStable = false;
unsigned long irChangeMs = 0;
void updateIR() {                      // chong nhieu 30ms
  bool r = irRaw();
  if (r != irStable) {
    if (irChangeMs == 0) irChangeMs = millis();
    else if (millis() - irChangeMs > 30) { irStable = r; irChangeMs = 0; }
  } else irChangeMs = 0;
}

// ======================= CAM BIEN MAU TCS3200 =======================
unsigned long readChannel(bool s2, bool s3) {
  digitalWrite(TCS_S2, s2);
  digitalWrite(TCS_S3, s3);
  delay(3);
  unsigned long v = pulseIn(TCS_OUT, LOW, 40000);
  return v == 0 ? 40000 : v;          // timeout -> rat toi
}
int lastRGB[3] = {0, 0, 0};
void readRGB(int out[3]) {
  const int N = 5;
  unsigned long r = 0, g = 0, b = 0;
  for (int k = 0; k < N; k++) {
    r += readChannel(LOW,  LOW);   // loc do
    g += readChannel(HIGH, HIGH);  // loc xanh la
    b += readChannel(LOW,  HIGH);  // loc xanh duong
  }
  out[0] = r / N; out[1] = g / N; out[2] = b / N;
}
const char COLOR_CH[4] = {'R', 'G', 'B', 'X'};
int classify(const int v[3]) {
  long best = -1; int idx = 3;
  for (int c = 0; c < 3; c++) {
    long d = 0;
    for (int k = 0; k < 3; k++) {
      long e = v[k] - cfg.colRef[c][k];
      d += e * e;
    }
    if (best < 0 || d < best) { best = d; idx = c; }
  }
  if (cfg.colorTol > 0 && best > (long)cfg.colorTol * cfg.colorTol) return 3;
  return idx;
}
int readColorAndReport() {
  readRGB(lastRGB);
  int c = classify(lastRGB);
  outf("COLOR %c %d %d %d\n", COLOR_CH[c], lastRGB[0], lastRGB[1], lastRGB[2]);
  return c;
}

// ======================= CHUOI THAO TAC GAP - THA =======================
// (kieu StepType / Step khai bao o dau file)
Step seq[16];
int seqLen = 0, seqIdx = 0;
bool seqRunning = false, stepStarted = false;
unsigned long stepMs = 0;
int seqColor = 3;
bool seqIsHoming = false;

void addStep(StepType t, int v) { if (seqLen < 16) seq[seqLen++] = {t, v}; }

void startPickPlace(int color) {
  seqLen = 0; seqIdx = 0; stepStarted = false; seqColor = color; seqIsHoming = false;
  addStep(ST_GRIP, 1);                 // mo kep
  addStep(ST_POSE, P_ABOVE);
  addStep(ST_POSE, P_PICK);
  addStep(ST_GRIP, 0);                 // dong kep
  addStep(ST_WAIT, 300);
  addStep(ST_POSE, P_ABOVE);
  addStep(ST_POSE, P_BIN_R + color);
  addStep(ST_GRIP, 1);                 // tha vat
  addStep(ST_WAIT, 250);
  addStep(ST_POSE, P_HOME);
  seqRunning = true;
}
void startGoto(int p) {
  seqLen = 0; seqIdx = 0; stepStarted = false; seqIsHoming = false;
  addStep(ST_POSE, p);
  seqRunning = true;
}

// HOMING: dung bang tai, mo kep, roi dua TUNG KHOP ve HOME theo thu tu an toan:
//   khuyu (co tay lai) -> vai (nang len) -> de (xoay)  => tay thu gon truoc roi moi xoay
void startHoming() {
  conveyor(false);
  seqLen = 0; seqIdx = 0; stepStarted = false; seqIsHoming = true;
  addStep(ST_GRIP, 1);
  addStep(ST_JOINT, 2);
  addStep(ST_JOINT, 1);
  addStep(ST_JOINT, 0);
  seqRunning = true;
  outln("LOG Dang HOMING...");
}

void onSequenceDone();   // khai bao truoc

void runSequence() {
  if (!seqRunning) return;
  Step &s = seq[seqIdx];
  if (!stepStarted) {
    if (s.t == ST_POSE) setPose(s.v);
    else if (s.t == ST_GRIP) setTarget(3, s.v ? cfg.gripOpen : cfg.gripClose);
    else if (s.t == ST_JOINT) setTarget(s.v, cfg.pose[P_HOME][s.v]);
    stepStarted = true;
    stepMs = millis();
  }
  bool done = (s.t == ST_WAIT) ? (millis() - stepMs >= (unsigned long)s.v)
                               : (servosReached() && millis() - stepMs >= 100);
  if (done) {
    seqIdx++;
    stepStarted = false;
    if (seqIdx >= seqLen) { seqRunning = false; onSequenceDone(); }
  }
}

// ======================= MAY TRANG THAI TU DONG =======================
enum Mode { M_MANUAL, M_AUTO };
Mode mode = M_MANUAL;
enum AutoState { A_RUN, A_SETTLE, A_TRAVEL, A_STOPWAIT, A_ARM, A_RESUME };
const char* STATE_NAME[] = {"RUN", "SETTLE", "TRAVEL", "STOPWAIT", "ARM", "RESUME"};
AutoState aState = A_RUN;
unsigned long aMs = 0;
int detectedColor = 3;
int counts[4] = {0, 0, 0, 0};

void sendCounts() {
  outf("COUNT %d %d %d %d\n", counts[0], counts[1], counts[2], counts[3]);
}

void enterAuto() {
  mode = M_AUTO;
  startHoming();              // luon homing truoc khi chay tu dong
  aState = A_RESUME;          // cho homing xong moi chay bang
  aMs = millis();
  outln("LOG Che do TU DONG");
}
void enterManual() {
  mode = M_MANUAL;
  seqRunning = false;
  seqIsHoming = false;
  conveyor(false);
  outln("LOG Che do THU CONG");
}

void onSequenceDone() {
  if (seqIsHoming) {
    seqIsHoming = false;
    outln("LOG HOMING xong");
    return;
  }
  if (mode == M_AUTO && aState == A_ARM) {
    counts[detectedColor]++;
    sendCounts();
    aState = A_RESUME;
    aMs = millis();
  }
}

void runAuto() {
  if (mode != M_AUTO) return;
  switch (aState) {
    case A_RUN:
      if (!convOn) conveyor(true);
      if (irStable) {
        conveyor(false);
        aState = A_SETTLE; aMs = millis();
      }
      break;
    case A_SETTLE:                         // cho vat dung yen
      if (millis() - aMs > 300) {
        detectedColor = readColorAndReport();
        if (cfg.travelMs > 0) { conveyor(true); aState = A_TRAVEL; }
        else                  { aState = A_STOPWAIT; }
        aMs = millis();
      }
      break;
    case A_TRAVEL:                         // chay toi diem gap
      if (millis() - aMs >= (unsigned long)cfg.travelMs) {
        conveyor(false);
        aState = A_STOPWAIT; aMs = millis();
      }
      break;
    case A_STOPWAIT:
      if (millis() - aMs > 300) {
        startPickPlace(detectedColor);
        aState = A_ARM;
      }
      break;
    case A_ARM:
      break;                               // runSequence() lo, xong goi onSequenceDone()
    case A_RESUME:
      if (!seqRunning && millis() - aMs > 300) {
        if (!convOn) conveyor(true);
        // bo qua cam bien mot luc de vat cu (neu con) di qua
        if (millis() - aMs > 800) aState = A_RUN;
      }
      break;
  }
}

// ======================= GIAO TIEP SERIAL =======================
void sendConfig() {
  for (int p = 0; p < POSE_COUNT; p++)
    outf("POSE %s %d %d %d\n", POSE_NAME[p], cfg.pose[p][0], cfg.pose[p][1], cfg.pose[p][2]);
  outf("GRIPCFG %d %d\n", cfg.gripOpen, cfg.gripClose);
  for (int c = 0; c < 3; c++)
    outf("COLREF %c %d %d %d\n", COLOR_CH[c], cfg.colRef[c][0], cfg.colRef[c][1], cfg.colRef[c][2]);
  outf("CFG %d %d %.1f %d\n", cfg.travelMs, cfg.colorTol, cfg.servoStep, cfg.convSpeed);
  sendCounts();
}

int poseByName(const String &n) {
  for (int p = 0; p < POSE_COUNT; p++) if (n == POSE_NAME[p]) return p;
  return -1;
}
int colorByChar(const String &s) {
  if (s.length() == 0) return -1;
  for (int c = 0; c < 4; c++) if (s[0] == COLOR_CH[c]) return c;
  return -1;
}

void handleCommand(String line) {
  line.trim();
  line.toUpperCase();
  if (line.length() == 0) return;

  // tach toi da 5 tu
  String tk[5]; int n = 0, start = 0;
  while (n < 5 && start < (int)line.length()) {
    int sp = line.indexOf(' ', start);
    if (sp < 0) sp = line.length();
    if (sp > start) tk[n++] = line.substring(start, sp);
    start = sp + 1;
  }
  String cmd = tk[0];

  if (cmd == "PING")            { outln("PONG"); }
  else if (cmd == "GETCFG")     { sendConfig(); }
  else if (cmd == "STOP")       { enterManual(); outln("LOG DUNG KHAN CAP"); }
  else if (cmd == "HOME") {                      // homing (dung tu dong neu dang chay)
    if (mode == M_AUTO) enterManual();
    startHoming();
  }
  else if (cmd == "MODE") {
    if (tk[1] == "AUTO") enterAuto(); else enterManual();
  }
  else if (cmd == "SERVO" && n >= 3) {           // SERVO i goc
    if (mode == M_AUTO) { outln("ERR Dang o che do tu dong"); return; }
    int i = tk[1].toInt();
    if (i >= 0 && i < 4) setTarget(i, tk[2].toInt());
  }
  else if (cmd == "GRIP" && n >= 2) {
    if (mode == M_AUTO) { outln("ERR Dang o che do tu dong"); return; }
    setTarget(3, tk[1] == "OPEN" ? cfg.gripOpen : cfg.gripClose);
  }
  else if (cmd == "SPEED" && n >= 2) {
    cfg.servoStep = constrain(tk[1].toFloat(), 0.3f, 10.0f); saveConfig();
  }
  else if (cmd == "CONV" && n >= 2) {
    if (mode == M_AUTO) { outln("ERR Dang o che do tu dong"); return; }
    conveyor(tk[1] == "ON");
  }
  else if (cmd == "CONVSPD" && n >= 2) {
    cfg.convSpeed = constrain(tk[1].toInt(), 0, 100); saveConfig();
    if (convOn) conveyor(true);
  }
  else if (cmd == "SAVEPOSE" && n >= 2) {        // luu goc hien tai vao pose
    int p = poseByName(tk[1]);
    if (p < 0) { outln("ERR Ten pose sai"); return; }
    for (int i = 0; i < 3; i++) cfg.pose[p][i] = tgtAng[i];
    saveConfig();
    outf("POSE %s %d %d %d\n", POSE_NAME[p], cfg.pose[p][0], cfg.pose[p][1], cfg.pose[p][2]);
  }
  else if (cmd == "SAVEGRIP" && n >= 2) {        // SAVEGRIP OPEN | CLOSE
    if (tk[1] == "OPEN") cfg.gripOpen = tgtAng[3]; else cfg.gripClose = tgtAng[3];
    saveConfig();
    outf("GRIPCFG %d %d\n", cfg.gripOpen, cfg.gripClose);
  }
  else if (cmd == "GOTO" && n >= 2) {
    if (mode == M_AUTO) { outln("ERR Dang o che do tu dong"); return; }
    int p = poseByName(tk[1]);
    if (p >= 0) startGoto(p);
  }
  else if (cmd == "TEST" && n >= 2) {            // TEST R : chay thu gap-tha
    if (mode == M_AUTO) { outln("ERR Dang o che do tu dong"); return; }
    int c = colorByChar(tk[1]);
    if (c >= 0) startPickPlace(c);
  }
  else if (cmd == "READCOLOR") { readColorAndReport(); }
  else if (cmd == "LEARN" && n >= 2) {           // LEARN R|G|B
    int c = colorByChar(tk[1]);
    if (c < 0 || c > 2) { outln("ERR Chi hoc R, G, B"); return; }
    int v[3]; readRGB(v);
    for (int k = 0; k < 3; k++) cfg.colRef[c][k] = v[k];
    saveConfig();
    outf("COLREF %c %d %d %d\n", COLOR_CH[c], v[0], v[1], v[2]);
  }
  else if (cmd == "SET" && n >= 3) {
    if (tk[1] == "TRAVEL") cfg.travelMs = max(0L, tk[2].toInt());
    else if (tk[1] == "TOL") cfg.colorTol = max(0L, tk[2].toInt());
    saveConfig();
    outf("CFG %d %d %.1f %d\n", cfg.travelMs, cfg.colorTol, cfg.servoStep, cfg.convSpeed);
  }
  else if (cmd == "COUNTRESET") { for (int c = 0; c < 4; c++) counts[c] = 0; sendCounts(); }
  else if (cmd == "RESETCFG")   { loadDefaults(); saveConfig(); sendConfig(); }
  else { outln("ERR Lenh khong hop le: " + line); }
}

// ======================= NHAN LENH TU USB + WI-FI =======================
String inBufSerial, inBufBt;
void feedChar(String &buf, char ch) {
  if (ch == '\n' || ch == '\r') {
    if (buf.length()) { String cmd = buf; buf = ""; handleCommand(cmd); }
  } else if (buf.length() < 80) buf += ch;
}
void readInputs() {
  while (Serial.available()) feedChar(inBufSerial, (char)Serial.read());
  while (SerialBT.available()) feedChar(inBufBt, (char)SerialBT.read());
}

// ======================= WI-FI =======================
// ======================= BLUETOOTH =======================
void setupBluetooth() {
  if (SerialBT.begin(BT_NAME)) {
    outf("LOG Bluetooth san sang, ten: %s\n", BT_NAME);
  } else {
    outln("ERR Khong khoi dong duoc Bluetooth");
  }
}
// Phat hien may tinh vua ket noi / ngat Bluetooth
void handleBluetooth() {
  bool now = SerialBT.hasClient();
  if (now && !btWasConnected) {
    inBufBt = "";
    outln("LOG May tinh da ket noi qua Bluetooth");
    sendConfig();
  } else if (!now && btWasConnected) {
    Serial.println("LOG Bluetooth da ngat");
  }
  btWasConnected = now;
}

// ======================= NUT DUNG MEM (GPIO 23) =======================
// Bam nut -> dung bang tai, huy chu trinh gap, ve che do THU CONG.
// Khong phu thuoc ket noi USB / Bluetooth.
void checkEstop() {
  static unsigned long lowSince = 0;
  static bool reported = false;
  if (digitalRead(ESTOP_PIN) == LOW) {
    if (lowSince == 0) lowSince = millis();
    else if (millis() - lowSince > 30 && !reported) {        // chong doi phim 30ms
      reported = true;
      if (mode == M_AUTO || seqRunning || convOn) {
        enterManual();
        outln("LOG DUNG KHAN (nut cung)");
      }
    }
  } else { lowSince = 0; reported = false; }
}

unsigned long lastStatMs = 0;
void sendStatus() {
  if (millis() - lastStatMs < 200) return;
  lastStatMs = millis();
  outf("STAT %c %s %d %d %d %d %d %d\n",
                mode == M_AUTO ? 'A' : 'M',
                (seqRunning && seqIsHoming) ? "HOMING"
                  : (mode == M_AUTO ? STATE_NAME[aState] : (seqRunning ? "MOVING" : "IDLE")),
                convOn ? 1 : 0, irStable ? 1 : 0,
                (int)roundf(curAng[0]), (int)roundf(curAng[1]),
                (int)roundf(curAng[2]), (int)roundf(curAng[3]));
}

// ======================= SETUP / LOOP =======================
void setup() {
  Serial.begin(115200);
  loadConfig();

  pinMode(MOTOR_IN1, OUTPUT);
  pinMode(MOTOR_IN2, OUTPUT);
  pinMode(IR_PIN, INPUT);
  pinMode(ESTOP_PIN, INPUT_PULLUP);
  pinMode(TCS_S0, OUTPUT); pinMode(TCS_S1, OUTPUT);
  pinMode(TCS_S2, OUTPUT); pinMode(TCS_S3, OUTPUT);
  pinMode(TCS_OUT, INPUT);
  digitalWrite(TCS_S0, HIGH);       // thang tan so 20%
  digitalWrite(TCS_S1, LOW);

  ESP32PWM::allocateTimer(0);
  ESP32PWM::allocateTimer(1);
  ESP32PWM::allocateTimer(2);
  ESP32PWM::allocateTimer(3);

  motorPwm.attachPin(MOTOR_ENA, 1000, 10);   // PWM 1kHz cho L298N
  conveyor(false);

  // ===== HOMING KHI KHOI DONG =====
  // Servo MG996R khong bao vi tri, nen khi cap xung lan dau no se chay thang toi goc HOME.
  // Bat LAN LUOT tung servo (cach nhau 600ms) theo thu tu an toan:
  //   kep -> khuyu -> vai -> de
  // => tranh 4 servo cung giat (sut ap, reset ESP32) va tay thu gon truoc khi xoay.
  for (int i = 0; i < 3; i++) { tgtAng[i] = cfg.pose[P_HOME][i]; curAng[i] = tgtAng[i]; }
  tgtAng[3] = cfg.gripOpen; curAng[3] = tgtAng[3];
  const int HOMING_ORDER[4] = {3, 2, 1, 0};
  Serial.println("LOG Homing khi khoi dong...");
  for (int k = 0; k < 4; k++) {
    int i = HOMING_ORDER[k];
    sv[i].setPeriodHertz(50);
    sv[i].attach(SERVO_PIN[i], SERVO_US_MIN, SERVO_US_MAX);   // MG996R
    sv[i].writeMicroseconds(angleToUs(curAng[i]));
    delay(600);
  }
  Serial.println("LOG Homing xong");

  setupBluetooth();
  outln("LOG ESP32 san sang");
  sendConfig();
}

void loop() {
  checkEstop();
  handleBluetooth();
  readInputs();
  updateIR();
  runAuto();
  runSequence();
  updateServos();
  sendStatus();
}

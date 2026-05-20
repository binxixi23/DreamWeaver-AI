// --- DREAMWEAVER AI: CORE HARDWARE INTERACTION & SAFETY SYSTEM ---

const int PELTIER_PIN = 3;       // Chân PWM kích dòng tấm nhiệt Peltier
const int ATOMIZER_PIN = 5;      // Chân PWM kích dòng bộ phun sương/mùi hương
const int PULSE_SENSOR_PIN = A0; // Chân đọc dữ liệu analog cảm biến nhịp tim

const int MAX_SAFE_BPM = 120;    // Ngưỡng nhịp tim an toàn tối đa
unsigned long lastHeartbeat = 0;
int currentBpm = 75;

void setup() {
  pinMode(PELTIER_PIN, OUTPUT);
  pinMode(ATOMIZER_PIN, OUTPUT);
  
  digitalWrite(PELTIER_PIN, LOW);
  digitalWrite(ATOMIZER_PIN, LOW);
  
  Serial.begin(9600);
}

void loop() {
  // 1. Quét chỉ số nhịp tim liên tục để phòng ngừa sốc cảm xúc
  int pulseRaw = analogRead(PULSE_SENSOR_PIN);
  if (pulseRaw > 550) { 
    unsigned long now = millis();
    unsigned long duration = now - lastHeartbeat;
    if (duration > 400 && duration < 1200) { 
      currentBpm = 60000 / duration;
      lastHeartbeat = now;
    }
  }

  // Lệnh ngắt khẩn cấp cơ chế y khoa bổ trợ
  if (currentBpm > MAX_SAFE_BPM) {
    emergencyStop();
  }

  // 2. Tiếp nhận và xử lý lệnh từ Unity gửi qua cổng Serial
  if (Serial.available() > 0) {
    char cmdType = Serial.read(); 
    
    if (cmdType == 'W') { // Nhận lệnh thay đổi tốc độ gió ảo (Ví dụ: W150)
      int intensity = Serial.parseInt();
      intensity = constrain(intensity, 0, 255);
      analogWrite(ATOMIZER_PIN, intensity);
    }
    else if (cmdType == 'M') { // Nhận lệnh khởi động kịch bản Vòng Tay Mẹ (Bật nhiệt)
      analogWrite(PELTIER_PIN, 150); 
    }
    else if (cmdType == 'S') { // Nhận lệnh tắt hệ thống (Đứng yên/Standby)
      resetHardware();
    }
  }
}

void emergencyStop() {
  resetHardware();
  while(true) {
    Serial.println("EMERGENCY_HEART_RATE_TOO_HIGH"); // Phát cảnh báo liên tục cho Unity
    delay(1000);
  }
}

void resetHardware() {
  digitalWrite(PELTIER_PIN, LOW);
  digitalWrite(ATOMIZER_PIN, LOW);
}

<p align="center">
  <img src="image_6604d1d8.png" alt="DreamWeaver AI Banner - Modern Room looking to the Past" width="100%">
</p>

# 🌟 DreamWeaver AI: Immersive Multi-Sensory Dream Generation System

DreamWeaver AI is an open-source, multi-sensory AI Agent ecosystem designed to bridge technology, cognitive psychology, and human emotion. By integrating 3D Virtual Reality (VR), advanced haptics, and digital olfactory (scent) feedback, DreamWeaver AI allows users to step into safe emotional sanctuaries—whether it is weaving a nostalgic childhood memory or simulating a bright, motivating future.

Slogan: **"Wear Your Dreams, Heal Your Soul."**

---

## 🚀 Key Features

*   **🧠 AI Hypnotherapy Agent:** Built-in cognitive conversation engine utilizing the Milton Model of conversational hypnosis. It dynamically gauges user emotions (Anger vs. Sadness) via real-time Natural Language Processing (NLP) and Voice Biometrics to steer the multi-sensory narrative branch.
*   **🌐 Real-Time Cloud Sync:** Native `UnityWebRequest` networking architecture. Automatically streams user biometric telemetry (BPM history) to the cloud and fetches personalized dynamic configuration layers from remote servers instantly.
*   **🌬️ The Dream Engine (Multi-Sensory Sync):** Synchronizes virtual VR environments (ambient wind, warm sunlight) with physical hardware (Peltier thermal plates, scent atomizers) using Unity and Arduino via clean PWM controls.
*   **🩺 Biometric Safety Guard:** Real-time pulse/heart-rate (BPM) monitoring via optical PPG sensors. Automatically triggers a calming "Soft Landing" visual color shift or emergency hardware shutdown if emotional distress or rapid heart rate is detected.
*   **⚡ Zero-Lag Threading:** Powered by `Ardity`, isolating serial communication to a background thread to maintain a locked 90+ FPS in VR, preventing motion sickness.

---

## 🛠️ Hardware Prototype Architecture (Danh sách linh kiện)
1.  **Visuals:** Meta Quest 3 / 3S Standalone VR Headset
2.  **Core Brain:** Arduino Uno R4 / Nano Microcontroller
3.  **Actuator Drivers:** IRF520 MOSFET Modules
4.  **Biometrics:** Pulse Sensor Amped (Optical Heart-Rate Monitor)
5.  **Sensory Output:** TEC1-12706 Peltier Plate (Thermal), Ultrasonic Mist Atomizer (Scent)
6.  **Power:** External 12V DC Power Supply (2A+)

---

## 📝 Giới Thiệu Dự Án (Tiếng Việt)

**DreamWeaver AI (Trình Dệt Giấc Mơ)** là một hệ sinh thái mã nguồn mở kết hợp giữa thiết bị đeo đa giác quan và AI Agent nhằm hỗ trợ chữa lành tinh thần và phục hồi động lực sống. 

Không giống như các ứng dụng VR thông thường chỉ có hình ảnh và âm thanh, DreamWeaver AI đóng vai trò như một **Nhà thôi miên công nghệ thông minh**. Thông qua các câu hỏi truy vấn tiềm thức, AI Agent sẽ thấu hiểu tính cách và trạng thái tinh thần ngầm của người dùng. Nếu bạn tức giận, AI sẽ giúp bạn xả năng lượng tiêu cực qua các xung kích haptic mạnh mẽ. Nếu bạn buồn bã, AI sẽ dìu dắt bạn vào "Trạm Ký Ức" thân thương, kích hoạt mùi hương căn bếp cũ và hơi ấm từ vòng tay gia đình để chữa lành tổn thương một cách tự nhiên tại nhà.

### 🌅 Kịch Bản Trải Nghiệm: Trạm Ký Ức (Bãi Cỏ Tuổi Thơ)
<p align="center">
  <img src="image_b21bf348.png" alt="DreamWeaver AI Environment - Dream Meadow" width="90%">
</p>

Người dùng sẽ được đưa về một không gian bãi cỏ xanh ngập tràn ánh nắng ấm, bướm bay và hoa tươi rực rỡ. Phần cứng sẽ đồng bộ để tỏa hương cỏ tươi và phát nhiệt ấm áp khi người dùng tương tác với người thân trong tiềm thức, tạo ra một điểm tựa tinh thần vững chắc để họ đứng vững lại trong cuộc sống thực tại.

### Cấu trúc mã nguồn hiện tại:
*   `/src-arduino`: Mã nguồn điều khiển phần cứng qua xung PWM và giám sát nhịp tim an toàn của người dùng.
*   `/src-unity`: Các mã nguồn C# quản lý luồng (Threading), đồng bộ thời tiết, hiển thị đồ thị VR (`AnimaGraphRenderer.cs`), tương tác đám mây thời gian thực và điều phối cây quyết định thôi miên (`AnimaHypnoticAgent.cs`).

---

## 📄 License & Medical Disclaimer
This project is licensed under the MIT License. 
*Disclaimer: DreamWeaver AI is an experiential wellness prototype and is not a substitute for professional medical diagnosis or psychiatric treatment.*

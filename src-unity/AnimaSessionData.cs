using System;
using System.Collections.Generic;

[Serializable]
public class HeartRatePoint
{
    public int time_offset_seconds;
    public int bpm;
}

[Serializable]
public class BiometricSummary
{
    public int starting_bpm;
    public int ending_bpm;
    public int max_bpm;
    public int min_bpm;
    public int average_bpm;
}

[Serializable]
public class SessionRecord
{
    public string session_id;
    public string timestamp;
    public string selected_scenario;
    public string detected_initial_emotion;
    public int duration_seconds;
    public BiometricSummary biometric_summary;
    public List<HeartRatePoint> heart_rate_timeline;
    public bool safety_protocol_triggered;
    public string safety_trigger_reason;
    public int user_feedback_score;
}

[Serializable]
public class UserSessionHistory
{
    public string user_id;
    public int total_sessions_completed;
    public List<SessionRecord> session_history;
}

// Cấu trúc nhận kịch bản cấu hình thời gian thực từ đám mây (Cloud Config)
[Serializable]
public class CloudDreamConfig
{
    public string target_scenario_id;
    public float global_wind_multiplier;
    public float target_peltier_temperature;
    public string cloud_status_message;
}

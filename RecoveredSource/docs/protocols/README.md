# Danh mục giao thức

| Giao thức | Tài liệu | Thành phần |
|---|---|---|
| TCP điều khiển chính | [DEVICE_TCP.md](DEVICE_TCP.md) | `DeviceCommunicator`, `command` |
| TCP phụ trợ | [SECONDARY_TCP.md](SECONDARY_TCP.md) | `SocketManager`, `Command` |
| VNC và UDP | [VNC_UDP.md](VNC_UDP.md) | `MyVncControl`, `UDPClient` |
| SSH/SFTP | [SSH_SFTP.md](SSH_SFTP.md) | `sshcommand`, `SshChecker`, WinSCP |
| HTTP cục bộ | [LOCAL_HTTP.md](LOCAL_HTTP.md) | upload, Lua runner, proxy controller |
| HTTP bên ngoài | [EXTERNAL_HTTP.md](EXTERNAL_HTTP.md) | adapter API và model phiên |
| Ngôn ngữ kịch bản | [SCRIPT_LANGUAGE.md](SCRIPT_LANGUAGE.md) | script parser/runtime |

Giao thức TCP được mô tả chắc chắn từ phía Windows. Implementation server phía thiết bị không có trong bộ mã khôi phục.

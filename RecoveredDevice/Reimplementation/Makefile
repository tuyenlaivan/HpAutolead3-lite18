ARCHS = arm64
TARGET = iphone:clang:latest:12.0

include $(THEOS)/makefiles/common.mk

TOOL_NAME = kidsdaemon-recovered
kidsdaemon-recovered_FILES = src/main.m src/connection.m src/TCPServer.m src/KAIPCBridge.m src/KAHTTPServer.m src/KADeviceHTTPServices.m src/KARFBServer.m src/kidsauto_MainController.m
kidsdaemon-recovered_CFLAGS = -fobjc-arc -Iinclude
kidsdaemon-recovered_FRAMEWORKS = Foundation CoreFoundation AdSupport UIKit
kidsdaemon-recovered_INSTALL_PATH = /usr/local/bin

include $(THEOS_MAKE_PATH)/tool.mk

TWEAK_NAME = KidsDaemonBridge
KidsDaemonBridge_FILES = src/KASpringBoardBridge.m
KidsDaemonBridge_CFLAGS = -fobjc-arc
KidsDaemonBridge_FRAMEWORKS = Foundation CoreFoundation UIKit CoreGraphics
INSTALL_TARGET_PROCESSES = SpringBoard

include $(THEOS_MAKE_PATH)/tweak.mk

after-install::
	install.exec "launchctl unload /Library/LaunchDaemons/com.recovered.kidsdaemon.plist 2>/dev/null || true"
	install.exec "launchctl load /Library/LaunchDaemons/com.recovered.kidsdaemon.plist"

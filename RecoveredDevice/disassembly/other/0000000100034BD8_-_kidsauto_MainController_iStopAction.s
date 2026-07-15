; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController iStopAction]
; address: 0x100034BD8
; inferred-size: 32

0x0000000100034BD8:	and      	w10, w10, #1
0x0000000100034BDC:	and      	w10, w10, w11
0x0000000100034BE0:	strb     	w10, [sp, #0x21f]
0x0000000100034BE4:	subs     	x8, x8, x9
0x0000000100034BE8:	b.ne     	#0x100034c6c
0x0000000100034BEC:	b        	#0x100034bf0
0x0000000100034BF0:	ldur     	x8, [x29, #-0xe0]
0x0000000100034BF4:	str      	x8, [sp, #0xd8]

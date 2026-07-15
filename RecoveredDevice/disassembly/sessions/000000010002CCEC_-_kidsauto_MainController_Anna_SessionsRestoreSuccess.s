; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController Anna_SessionsRestoreSuccess]
; address: 0x10002CCEC
; inferred-size: 72

0x000000010002CCEC:	stur     	xzr, [x29, #-0x18]
0x000000010002CCF0:	bl       	#0x100105814
0x000000010002CCF4:	ldr      	w3, [sp]
0x000000010002CCF8:	ldr      	w4, [sp, #4]
0x000000010002CCFC:	ldr      	x1, [sp, #8]
0x000000010002CD00:	mov      	w8, #1
0x000000010002CD04:	str      	w8, [sp, #0x14]
0x000000010002CD08:	and      	w9, w3, w8
0x000000010002CD0C:	sturb    	w9, [x29, #-0x19]
0x000000010002CD10:	and      	w8, w4, w8
0x000000010002CD14:	sturb    	w8, [x29, #-0x1a]
0x000000010002CD18:	sub      	x0, x29, #0x28
0x000000010002CD1C:	str      	x0, [sp, #0x40]
0x000000010002CD20:	stur     	xzr, [x29, #-0x28]
0x000000010002CD24:	bl       	#0x100105814
0x000000010002CD28:	mov      	x1, #0
0x000000010002CD2C:	mov      	x0, x1
0x000000010002CD30:	bl       	#0x100105394

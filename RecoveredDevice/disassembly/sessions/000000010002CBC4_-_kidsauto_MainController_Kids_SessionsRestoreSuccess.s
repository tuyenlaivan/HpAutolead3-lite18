; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController Kids_SessionsRestoreSuccess]
; address: 0x10002CBC4
; inferred-size: 72

0x000000010002CBC4:	ldr      	x1, [sp, #0x10]
0x000000010002CBC8:	mov      	x9, x0
0x000000010002CBCC:	ldr      	x0, [sp, #0x18]
0x000000010002CBD0:	str      	x9, [sp, #0x60]
0x000000010002CBD4:	ldrb     	w8, [x8, #0x38]
0x000000010002CBD8:	and      	w8, w8, #1
0x000000010002CBDC:	strb     	w8, [sp, #0x68]
0x000000010002CBE0:	bl       	#0x100105388
0x000000010002CBE4:	ldr      	x0, [sp, #0x18]
0x000000010002CBE8:	bl       	#0x1001057c0
0x000000010002CBEC:	ldr      	x0, [sp, #0x20]
0x000000010002CBF0:	mov      	x1, #0
0x000000010002CBF4:	str      	x1, [sp, #0x30]
0x000000010002CBF8:	bl       	#0x100105814
0x000000010002CBFC:	ldr      	x0, [sp, #0x28]
0x000000010002CC00:	ldr      	x1, [sp, #0x30]
0x000000010002CC04:	bl       	#0x100105814
0x000000010002CC08:	ldp      	x29, x30, [sp, #0x80]

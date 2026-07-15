; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController moveMouse_be46:y:]
; address: 0x10002E244
; inferred-size: 112

0x000000010002E244:	ldr      	x1, [sp, #0x60]
0x000000010002E248:	sub      	x0, x29, #0x38
0x000000010002E24C:	bl       	#0x100105814
0x000000010002E250:	ldr      	x0, [sp, #0x58]
0x000000010002E254:	ldr      	x1, [sp, #0x60]
0x000000010002E258:	bl       	#0x100105814
0x000000010002E25C:	stur     	wzr, [x29, #-0x24]
0x000000010002E260:	b        	#0x10002e264
0x000000010002E264:	ldur     	x0, [x29, #-0xc0]
0x000000010002E268:	bl       	#0x1001056e8
0x000000010002E26C:	ldp      	x29, x30, [sp, #0x190]
0x000000010002E270:	ldp      	x28, x27, [sp, #0x180]
0x000000010002E274:	add      	sp, sp, #0x1a0
0x000000010002E278:	ret      	
0x000000010002E27C:	sub      	sp, sp, #0x60
0x000000010002E280:	stp      	x29, x30, [sp, #0x50]
0x000000010002E284:	add      	x29, sp, #0x50
0x000000010002E288:	str      	x0, [sp, #0x10]
0x000000010002E28C:	mov      	x8, x0
0x000000010002E290:	stur     	x8, [x29, #-8]
0x000000010002E294:	stur     	x0, [x29, #-0x10]
0x000000010002E298:	adrp     	x8, #0x10014f000
0x000000010002E29C:	ldr      	x0, [x8, #0x938]
0x000000010002E2A0:	bl       	#0x1001056d0
0x000000010002E2A4:	str      	x0, [sp, #0x18]
0x000000010002E2A8:	b        	#0x10002e2ac
0x000000010002E2AC:	ldr      	x8, [sp, #0x10]
0x000000010002E2B0:	ldr      	x9, [sp, #0x18]

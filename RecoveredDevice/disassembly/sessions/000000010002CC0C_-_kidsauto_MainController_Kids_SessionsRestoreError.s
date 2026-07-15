; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController Kids_SessionsRestoreError:]
; address: 0x10002CC0C
; inferred-size: 112

0x000000010002CC0C:	add      	sp, sp, #0x90
0x000000010002CC10:	ret      	
0x000000010002CC14:	sub      	sp, sp, #0x40
0x000000010002CC18:	stp      	x29, x30, [sp, #0x30]
0x000000010002CC1C:	add      	x29, sp, #0x30
0x000000010002CC20:	str      	x0, [sp]
0x000000010002CC24:	mov      	x8, x0
0x000000010002CC28:	stur     	x8, [x29, #-8]
0x000000010002CC2C:	stur     	x0, [x29, #-0x10]
0x000000010002CC30:	bl       	#0x1001056f4
0x000000010002CC34:	str      	x0, [sp, #0x10]
0x000000010002CC38:	adrp     	x8, #0x10014f000
0x000000010002CC3C:	ldr      	x0, [x8, #0x920]
0x000000010002CC40:	bl       	#0x1001056d0
0x000000010002CC44:	mov      	x8, x0
0x000000010002CC48:	ldr      	x0, [sp]
0x000000010002CC4C:	add      	x9, sp, #0x18
0x000000010002CC50:	str      	x9, [sp, #8]
0x000000010002CC54:	str      	x8, [sp, #0x18]
0x000000010002CC58:	ldr      	x2, [x0, #0x20]
0x000000010002CC5C:	ldr      	x0, [sp, #0x18]
0x000000010002CC60:	adrp     	x8, #0x10014c000
0x000000010002CC64:	ldr      	x1, [x8, #0xcb8]
0x000000010002CC68:	bl       	#0x100105778
0x000000010002CC6C:	ldr      	x9, [sp]
0x000000010002CC70:	ldr      	x0, [sp, #0x18]
0x000000010002CC74:	ldr      	x2, [x9, #0x28]
0x000000010002CC78:	ldrb     	w8, [x9, #0x30]

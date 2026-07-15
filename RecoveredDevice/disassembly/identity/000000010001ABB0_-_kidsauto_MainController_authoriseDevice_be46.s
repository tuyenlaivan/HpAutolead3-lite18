; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController authoriseDevice_be46:]
; address: 0x10001ABB0
; inferred-size: 264

0x000000010001ABB0:	ldr      	x0, [x8, #0x7b0]
0x000000010001ABB4:	adrp     	x8, #0x10014c000
0x000000010001ABB8:	ldr      	x1, [x8, #0xbf8]
0x000000010001ABBC:	bl       	#0x100105778
0x000000010001ABC0:	mov      	x29, x29
0x000000010001ABC4:	bl       	#0x1001057f0
0x000000010001ABC8:	str      	x0, [sp, #8]
0x000000010001ABCC:	ldur     	x4, [x29, #-0x40]
0x000000010001ABD0:	adrp     	x8, #0x10014d000
0x000000010001ABD4:	ldr      	x1, [x8, #0x1c0]
0x000000010001ABD8:	adrp     	x2, #0x100134000
0x000000010001ABDC:	add      	x2, x2, #0x1e0
0x000000010001ABE0:	mov      	x3, #0
0x000000010001ABE4:	str      	x3, [sp, #0x38]
0x000000010001ABE8:	bl       	#0x100105778
0x000000010001ABEC:	ldr      	x0, [sp, #8]
0x000000010001ABF0:	bl       	#0x1001057c0
0x000000010001ABF4:	mov      	w0, #2
0x000000010001ABF8:	bl       	#0x100105928
0x000000010001ABFC:	adrp     	x0, #0x100130000
0x000000010001AC00:	ldr      	x0, [x0, #0x5b8]
0x000000010001AC04:	bl       	#0x1001057e4
0x000000010001AC08:	mov      	x29, x29
0x000000010001AC0C:	bl       	#0x1001057f0
0x000000010001AC10:	mov      	x1, x0
0x000000010001AC14:	ldr      	x0, [sp, #0x10]
0x000000010001AC18:	str      	x1, [sp, #0x20]
0x000000010001AC1C:	add      	x8, sp, #0x48
0x000000010001AC20:	str      	x8, [sp, #0x18]
0x000000010001AC24:	adrp     	x9, #0x100130000
0x000000010001AC28:	ldr      	x9, [x9, #0x518]
0x000000010001AC2C:	str      	x9, [sp, #0x48]
0x000000010001AC30:	mov      	w9, #-0x3e000000
0x000000010001AC34:	str      	w9, [sp, #0x50]
0x000000010001AC38:	str      	wzr, [sp, #0x54]
0x000000010001AC3C:	adrp     	x9, #0x10001a000
0x000000010001AC40:	add      	x9, x9, #0xccc
0x000000010001AC44:	str      	x9, [sp, #0x58]
0x000000010001AC48:	adrp     	x9, #0x100130000
0x000000010001AC4C:	add      	x9, x9, #0xee0
0x000000010001AC50:	str      	x9, [sp, #0x60]
0x000000010001AC54:	add      	x8, x8, #0x20
0x000000010001AC58:	str      	x8, [sp, #0x28]
0x000000010001AC5C:	ldr      	x0, [x0, #0x28]
0x000000010001AC60:	bl       	#0x1001057cc
0x000000010001AC64:	ldr      	x1, [sp, #0x18]
0x000000010001AC68:	mov      	x8, x0
0x000000010001AC6C:	ldr      	x0, [sp, #0x20]
0x000000010001AC70:	str      	x8, [sp, #0x68]
0x000000010001AC74:	bl       	#0x100105388
0x000000010001AC78:	ldr      	x0, [sp, #0x20]
0x000000010001AC7C:	bl       	#0x1001057c0
0x000000010001AC80:	ldr      	x0, [sp, #0x28]
0x000000010001AC84:	ldr      	x1, [sp, #0x38]
0x000000010001AC88:	bl       	#0x100105814
0x000000010001AC8C:	ldr      	x0, [sp, #0x30]
0x000000010001AC90:	ldr      	x1, [sp, #0x38]
0x000000010001AC94:	bl       	#0x100105814
0x000000010001AC98:	ldr      	x0, [sp, #0x40]
0x000000010001AC9C:	bl       	#0x1001056e8
0x000000010001ACA0:	adrp     	x8, #0x100130000
0x000000010001ACA4:	ldr      	x8, [x8, #0x598]
0x000000010001ACA8:	ldr      	x8, [x8]
0x000000010001ACAC:	ldur     	x9, [x29, #-8]
0x000000010001ACB0:	subs     	x8, x8, x9
0x000000010001ACB4:	b.ne     	#0x10001acc8

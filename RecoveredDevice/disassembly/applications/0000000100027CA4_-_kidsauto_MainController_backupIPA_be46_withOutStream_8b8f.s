; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController backupIPA_be46:withOutStream_8b8f:]
; address: 0x100027CA4
; inferred-size: 320

0x0000000100027CA4:	mov      	w8, #1
0x0000000100027CA8:	and      	w8, w8, #1
0x0000000100027CAC:	and      	w8, w8, #1
0x0000000100027CB0:	strb     	w8, [sp, #0x207]
0x0000000100027CB4:	mov      	w8, #0
0x0000000100027CB8:	str      	w8, [sp, #0x84]
0x0000000100027CBC:	cbz      	x0, #0x100027d1c
0x0000000100027CC0:	b        	#0x100027cc4
0x0000000100027CC4:	ldr      	x0, [sp, #0x210]
0x0000000100027CC8:	adrp     	x8, #0x10014c000
0x0000000100027CCC:	ldr      	x1, [x8, #0xdd0]
0x0000000100027CD0:	adrp     	x2, #0x100133000
0x0000000100027CD4:	add      	x2, x2, #0xc60
0x0000000100027CD8:	bl       	#0x100105778
0x0000000100027CDC:	mov      	x29, x29
0x0000000100027CE0:	bl       	#0x1001057f0
0x0000000100027CE4:	mov      	x8, x0
0x0000000100027CE8:	str      	x8, [sp, #0x1f8]
0x0000000100027CEC:	mov      	w8, #1
0x0000000100027CF0:	and      	w8, w8, #1
0x0000000100027CF4:	and      	w8, w8, #1
0x0000000100027CF8:	strb     	w8, [sp, #0x1f7]
0x0000000100027CFC:	adrp     	x8, #0x10014c000
0x0000000100027D00:	ldr      	x1, [x8, #0xc30]
0x0000000100027D04:	bl       	#0x100105778
0x0000000100027D08:	and      	w8, w0, #1
0x0000000100027D0C:	subs     	w8, w8, #1
0x0000000100027D10:	cset     	w8, eq
0x0000000100027D14:	str      	w8, [sp, #0x84]
0x0000000100027D18:	b        	#0x100027d1c
0x0000000100027D1C:	ldr      	w8, [sp, #0x84]
0x0000000100027D20:	str      	w8, [sp, #0x5c]
0x0000000100027D24:	ldrb     	w8, [sp, #0x1f7]
0x0000000100027D28:	tbz      	w8, #0, #0x100027d3c
0x0000000100027D2C:	b        	#0x100027d30
0x0000000100027D30:	ldr      	x0, [sp, #0x1f8]
0x0000000100027D34:	bl       	#0x1001057c0
0x0000000100027D38:	b        	#0x100027d3c
0x0000000100027D3C:	ldrb     	w8, [sp, #0x207]
0x0000000100027D40:	tbz      	w8, #0, #0x100027d54
0x0000000100027D44:	b        	#0x100027d48
0x0000000100027D48:	ldr      	x0, [sp, #0x208]
0x0000000100027D4C:	bl       	#0x1001057c0
0x0000000100027D50:	b        	#0x100027d54
0x0000000100027D54:	ldr      	w8, [sp, #0x5c]
0x0000000100027D58:	tbz      	w8, #0, #0x100027d84
0x0000000100027D5C:	b        	#0x100027d60
0x0000000100027D60:	ldr      	x0, [sp, #0x218]
0x0000000100027D64:	adrp     	x8, #0x10014d000
0x0000000100027D68:	ldr      	x1, [x8, #0x3f8]
0x0000000100027D6C:	adrp     	x2, #0x100132000
0x0000000100027D70:	add      	x2, x2, #0x840
0x0000000100027D74:	adrp     	x3, #0x100136000
0x0000000100027D78:	add      	x3, x3, #0x40
0x0000000100027D7C:	bl       	#0x100105778
0x0000000100027D80:	b        	#0x100027d84
0x0000000100027D84:	add      	x8, sp, #0x220
0x0000000100027D88:	str      	x8, [sp, #0x40]
0x0000000100027D8C:	ldr      	x8, [sp, #0x220]
0x0000000100027D90:	str      	x8, [sp, #0x18]
0x0000000100027D94:	add      	x8, sp, #0x218
0x0000000100027D98:	str      	x8, [sp, #0x38]
0x0000000100027D9C:	ldr      	x8, [sp, #0x218]
0x0000000100027DA0:	str      	x8, [sp, #8]
0x0000000100027DA4:	add      	x8, sp, #0x1b8
0x0000000100027DA8:	str      	x8, [sp, #0x10]
0x0000000100027DAC:	adrp     	x9, #0x100130000
0x0000000100027DB0:	ldr      	x9, [x9, #0x518]
0x0000000100027DB4:	str      	x9, [sp, #0x1b8]
0x0000000100027DB8:	mov      	w9, #-0x3e000000
0x0000000100027DBC:	str      	w9, [sp, #0x1c0]
0x0000000100027DC0:	str      	wzr, [sp, #0x1c4]
0x0000000100027DC4:	adrp     	x9, #0x100027000
0x0000000100027DC8:	add      	x9, x9, #0xefc
0x0000000100027DCC:	str      	x9, [sp, #0x1c8]
0x0000000100027DD0:	adrp     	x9, #0x100131000
0x0000000100027DD4:	add      	x9, x9, #0x150
0x0000000100027DD8:	str      	x9, [sp, #0x1d0]
0x0000000100027DDC:	add      	x8, x8, #0x20
0x0000000100027DE0:	str      	x8, [sp, #0x30]

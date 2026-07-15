; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController deleteBackupList_be46:withOutStream_8b8f:]
; address: 0x10002BCC4
; inferred-size: 348

0x000000010002BCC4:	sub      	x0, x29, #0x18
0x000000010002BCC8:	str      	x0, [sp, #0x38]
0x000000010002BCCC:	mov      	x8, #0
0x000000010002BCD0:	str      	x8, [sp, #0x40]
0x000000010002BCD4:	stur     	xzr, [x29, #-0x18]
0x000000010002BCD8:	bl       	#0x100105814
0x000000010002BCDC:	ldr      	x1, [sp]
0x000000010002BCE0:	sub      	x0, x29, #0x20
0x000000010002BCE4:	str      	x0, [sp, #0x30]
0x000000010002BCE8:	stur     	xzr, [x29, #-0x20]
0x000000010002BCEC:	bl       	#0x100105814
0x000000010002BCF0:	mov      	x1, #0
0x000000010002BCF4:	mov      	x0, x1
0x000000010002BCF8:	bl       	#0x100105394
0x000000010002BCFC:	mov      	x29, x29
0x000000010002BD00:	bl       	#0x1001057f0
0x000000010002BD04:	str      	x0, [sp, #0x10]
0x000000010002BD08:	add      	x8, sp, #0x48
0x000000010002BD0C:	str      	x8, [sp, #8]
0x000000010002BD10:	adrp     	x9, #0x100130000
0x000000010002BD14:	ldr      	x9, [x9, #0x518]
0x000000010002BD18:	str      	x9, [sp, #0x48]
0x000000010002BD1C:	mov      	w9, #-0x3e000000
0x000000010002BD20:	str      	w9, [sp, #0x50]
0x000000010002BD24:	str      	wzr, [sp, #0x54]
0x000000010002BD28:	adrp     	x9, #0x10002b000
0x000000010002BD2C:	add      	x9, x9, #0xde4
0x000000010002BD30:	str      	x9, [sp, #0x58]
0x000000010002BD34:	adrp     	x9, #0x100130000
0x000000010002BD38:	add      	x9, x9, #0xfe0
0x000000010002BD3C:	str      	x9, [sp, #0x60]
0x000000010002BD40:	add      	x8, x8, #0x20
0x000000010002BD44:	str      	x8, [sp, #0x28]
0x000000010002BD48:	ldur     	x0, [x29, #-0x18]
0x000000010002BD4C:	bl       	#0x1001057cc
0x000000010002BD50:	ldr      	x8, [sp, #8]
0x000000010002BD54:	str      	x0, [sp, #0x68]
0x000000010002BD58:	add      	x8, x8, #0x28
0x000000010002BD5C:	str      	x8, [sp, #0x20]
0x000000010002BD60:	ldur     	x0, [x29, #-8]
0x000000010002BD64:	bl       	#0x1001057cc
0x000000010002BD68:	ldr      	x8, [sp, #8]
0x000000010002BD6C:	str      	x0, [sp, #0x70]
0x000000010002BD70:	add      	x8, x8, #0x30
0x000000010002BD74:	str      	x8, [sp, #0x18]
0x000000010002BD78:	ldur     	x0, [x29, #-0x20]
0x000000010002BD7C:	bl       	#0x1001057cc
0x000000010002BD80:	ldr      	x1, [sp, #8]
0x000000010002BD84:	mov      	x8, x0
0x000000010002BD88:	ldr      	x0, [sp, #0x10]
0x000000010002BD8C:	str      	x8, [sp, #0x78]
0x000000010002BD90:	bl       	#0x100105388
0x000000010002BD94:	ldr      	x0, [sp, #0x10]
0x000000010002BD98:	bl       	#0x1001057c0
0x000000010002BD9C:	ldr      	x0, [sp, #0x18]
0x000000010002BDA0:	ldr      	x1, [sp, #0x40]
0x000000010002BDA4:	bl       	#0x100105814
0x000000010002BDA8:	ldr      	x0, [sp, #0x20]
0x000000010002BDAC:	ldr      	x1, [sp, #0x40]
0x000000010002BDB0:	bl       	#0x100105814
0x000000010002BDB4:	ldr      	x0, [sp, #0x28]
0x000000010002BDB8:	ldr      	x1, [sp, #0x40]
0x000000010002BDBC:	bl       	#0x100105814
0x000000010002BDC0:	ldr      	x0, [sp, #0x30]
0x000000010002BDC4:	ldr      	x1, [sp, #0x40]
0x000000010002BDC8:	bl       	#0x100105814
0x000000010002BDCC:	ldr      	x0, [sp, #0x38]
0x000000010002BDD0:	ldr      	x1, [sp, #0x40]
0x000000010002BDD4:	bl       	#0x100105814
0x000000010002BDD8:	ldp      	x29, x30, [sp, #0xa0]
0x000000010002BDDC:	add      	sp, sp, #0xb0
0x000000010002BDE0:	ret      	
0x000000010002BDE4:	sub      	sp, sp, #0xa0
0x000000010002BDE8:	stp      	x29, x30, [sp, #0x90]
0x000000010002BDEC:	add      	x29, sp, #0x90
0x000000010002BDF0:	str      	x0, [sp]
0x000000010002BDF4:	mov      	x8, x0
0x000000010002BDF8:	stur     	x8, [x29, #-8]
0x000000010002BDFC:	stur     	x0, [x29, #-0x10]
0x000000010002BE00:	adrp     	x8, #0x10014f000
0x000000010002BE04:	ldr      	x0, [x8, #0x918]
0x000000010002BE08:	bl       	#0x1001056d0
0x000000010002BE0C:	mov      	x8, x0
0x000000010002BE10:	ldr      	x0, [sp]
0x000000010002BE14:	sub      	x9, x29, #0x18
0x000000010002BE18:	str      	x9, [sp, #0x38]
0x000000010002BE1C:	stur     	x8, [x29, #-0x18]

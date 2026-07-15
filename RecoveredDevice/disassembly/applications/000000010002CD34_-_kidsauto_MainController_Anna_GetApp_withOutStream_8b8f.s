; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController Anna_GetApp:withOutStream_8b8f:]
; address: 0x10002CD34
; inferred-size: 320

0x000000010002CD34:	mov      	x29, x29
0x000000010002CD38:	bl       	#0x1001057f0
0x000000010002CD3C:	str      	x0, [sp, #0x20]
0x000000010002CD40:	add      	x8, sp, #0x58
0x000000010002CD44:	str      	x8, [sp, #0x18]
0x000000010002CD48:	adrp     	x9, #0x100130000
0x000000010002CD4C:	ldr      	x9, [x9, #0x518]
0x000000010002CD50:	str      	x9, [sp, #0x58]
0x000000010002CD54:	mov      	w9, #-0x3e000000
0x000000010002CD58:	str      	w9, [sp, #0x60]
0x000000010002CD5C:	str      	wzr, [sp, #0x64]
0x000000010002CD60:	adrp     	x9, #0x10002c000
0x000000010002CD64:	add      	x9, x9, #0xe38
0x000000010002CD68:	str      	x9, [sp, #0x68]
0x000000010002CD6C:	adrp     	x9, #0x100131000
0x000000010002CD70:	add      	x9, x9, #0x2a0
0x000000010002CD74:	str      	x9, [sp, #0x70]
0x000000010002CD78:	add      	x8, x8, #0x20
0x000000010002CD7C:	str      	x8, [sp, #0x38]
0x000000010002CD80:	ldur     	x0, [x29, #-8]
0x000000010002CD84:	bl       	#0x1001057cc
0x000000010002CD88:	ldr      	x8, [sp, #0x18]
0x000000010002CD8C:	str      	x0, [sp, #0x78]
0x000000010002CD90:	add      	x8, x8, #0x28
0x000000010002CD94:	str      	x8, [sp, #0x30]
0x000000010002CD98:	ldur     	x0, [x29, #-0x28]
0x000000010002CD9C:	bl       	#0x1001057cc
0x000000010002CDA0:	ldr      	x8, [sp, #0x18]
0x000000010002CDA4:	str      	x0, [sp, #0x80]
0x000000010002CDA8:	add      	x8, x8, #0x30
0x000000010002CDAC:	str      	x8, [sp, #0x28]
0x000000010002CDB0:	ldur     	x0, [x29, #-0x18]
0x000000010002CDB4:	bl       	#0x1001057cc
0x000000010002CDB8:	ldr      	w9, [sp, #0x14]
0x000000010002CDBC:	ldr      	x1, [sp, #0x18]
0x000000010002CDC0:	mov      	x8, x0
0x000000010002CDC4:	ldr      	x0, [sp, #0x20]
0x000000010002CDC8:	str      	x8, [sp, #0x88]
0x000000010002CDCC:	ldurb    	w8, [x29, #-0x19]
0x000000010002CDD0:	and      	w8, w8, w9
0x000000010002CDD4:	strb     	w8, [sp, #0x90]
0x000000010002CDD8:	ldurb    	w8, [x29, #-0x1a]
0x000000010002CDDC:	and      	w8, w8, #1
0x000000010002CDE0:	strb     	w8, [sp, #0x91]
0x000000010002CDE4:	bl       	#0x100105388
0x000000010002CDE8:	ldr      	x0, [sp, #0x20]
0x000000010002CDEC:	bl       	#0x1001057c0
0x000000010002CDF0:	ldr      	x0, [sp, #0x28]
0x000000010002CDF4:	ldr      	x1, [sp, #0x50]
0x000000010002CDF8:	bl       	#0x100105814
0x000000010002CDFC:	ldr      	x0, [sp, #0x30]
0x000000010002CE00:	ldr      	x1, [sp, #0x50]
0x000000010002CE04:	bl       	#0x100105814
0x000000010002CE08:	ldr      	x0, [sp, #0x38]
0x000000010002CE0C:	ldr      	x1, [sp, #0x50]
0x000000010002CE10:	bl       	#0x100105814
0x000000010002CE14:	ldr      	x0, [sp, #0x40]
0x000000010002CE18:	ldr      	x1, [sp, #0x50]
0x000000010002CE1C:	bl       	#0x100105814
0x000000010002CE20:	ldr      	x0, [sp, #0x48]
0x000000010002CE24:	ldr      	x1, [sp, #0x50]
0x000000010002CE28:	bl       	#0x100105814
0x000000010002CE2C:	ldp      	x29, x30, [sp, #0xc0]
0x000000010002CE30:	add      	sp, sp, #0xd0
0x000000010002CE34:	ret      	
0x000000010002CE38:	sub      	sp, sp, #0x90
0x000000010002CE3C:	stp      	x29, x30, [sp, #0x80]
0x000000010002CE40:	add      	x29, sp, #0x80
0x000000010002CE44:	str      	x0, [sp, #8]
0x000000010002CE48:	mov      	x8, x0
0x000000010002CE4C:	stur     	x8, [x29, #-8]
0x000000010002CE50:	mov      	x8, x0
0x000000010002CE54:	stur     	x8, [x29, #-0x10]
0x000000010002CE58:	ldr      	x1, [x0, #0x28]
0x000000010002CE5C:	ldr      	x8, [x0, #0x20]
0x000000010002CE60:	add      	x0, x8, #0x70
0x000000010002CE64:	bl       	#0x100105814
0x000000010002CE68:	ldr      	x0, [sp, #8]
0x000000010002CE6C:	ldr      	x0, [x0, #0x20]
0x000000010002CE70:	adrp     	x8, #0x10014d000

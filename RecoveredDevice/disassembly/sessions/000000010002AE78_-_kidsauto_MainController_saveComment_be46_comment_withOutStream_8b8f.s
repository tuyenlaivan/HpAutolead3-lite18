; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController saveComment_be46:comment:withOutStream_8b8f:]
; address: 0x10002AE78
; inferred-size: 356

0x000000010002AE78:	ldr      	x0, [sp, #0x60]
0x000000010002AE7C:	ldr      	x1, [sp, #0xb8]
0x000000010002AE80:	bl       	#0x100105814
0x000000010002AE84:	ldr      	x0, [sp, #0x68]
0x000000010002AE88:	ldr      	x1, [sp, #0xb8]
0x000000010002AE8C:	bl       	#0x100105814
0x000000010002AE90:	ldr      	x0, [sp, #0x70]
0x000000010002AE94:	ldr      	x1, [sp, #0xb8]
0x000000010002AE98:	bl       	#0x100105814
0x000000010002AE9C:	ldr      	x0, [sp, #0x78]
0x000000010002AEA0:	ldr      	x1, [sp, #0xb8]
0x000000010002AEA4:	bl       	#0x100105814
0x000000010002AEA8:	ldr      	x0, [sp, #0x80]
0x000000010002AEAC:	ldr      	x1, [sp, #0xb8]
0x000000010002AEB0:	bl       	#0x100105814
0x000000010002AEB4:	ldr      	x0, [sp, #0x88]
0x000000010002AEB8:	ldr      	x1, [sp, #0xb8]
0x000000010002AEBC:	bl       	#0x100105814
0x000000010002AEC0:	ldr      	x0, [sp, #0x90]
0x000000010002AEC4:	ldr      	x1, [sp, #0xb8]
0x000000010002AEC8:	bl       	#0x100105814
0x000000010002AECC:	ldr      	x0, [sp, #0x98]
0x000000010002AED0:	ldr      	x1, [sp, #0xb8]
0x000000010002AED4:	bl       	#0x100105814
0x000000010002AED8:	ldr      	x0, [sp, #0xa0]
0x000000010002AEDC:	ldr      	x1, [sp, #0xb8]
0x000000010002AEE0:	bl       	#0x100105814
0x000000010002AEE4:	ldr      	x1, [sp, #0xb8]
0x000000010002AEE8:	sub      	x0, x29, #0x48
0x000000010002AEEC:	bl       	#0x100105814
0x000000010002AEF0:	ldur     	x0, [x29, #-0xd0]
0x000000010002AEF4:	bl       	#0x1001056e8
0x000000010002AEF8:	ldr      	x0, [sp, #0xa8]
0x000000010002AEFC:	ldr      	x1, [sp, #0xb8]
0x000000010002AF00:	bl       	#0x100105814
0x000000010002AF04:	ldr      	x1, [sp, #0xb8]
0x000000010002AF08:	sub      	x0, x29, #0x38
0x000000010002AF0C:	bl       	#0x100105814
0x000000010002AF10:	ldr      	x0, [sp, #0xb0]
0x000000010002AF14:	ldr      	x1, [sp, #0xb8]
0x000000010002AF18:	bl       	#0x100105814
0x000000010002AF1C:	ldp      	x29, x30, [sp, #0x1d0]
0x000000010002AF20:	ldp      	x28, x27, [sp, #0x1c0]
0x000000010002AF24:	add      	sp, sp, #0x1e0
0x000000010002AF28:	ret      	
0x000000010002AF2C:	sub      	sp, sp, #0xe0
0x000000010002AF30:	stp      	x29, x30, [sp, #0xd0]
0x000000010002AF34:	add      	x29, sp, #0xd0
0x000000010002AF38:	stur     	x0, [x29, #-0x48]
0x000000010002AF3C:	mov      	x8, x0
0x000000010002AF40:	stur     	x8, [x29, #-8]
0x000000010002AF44:	mov      	x8, x0
0x000000010002AF48:	stur     	x8, [x29, #-0x10]
0x000000010002AF4C:	ldr      	x8, [x0, #0x20]
0x000000010002AF50:	stur     	x8, [x29, #-0x50]
0x000000010002AF54:	ldr      	x8, [x0, #0x28]
0x000000010002AF58:	stur     	x8, [x29, #-0x58]
0x000000010002AF5C:	ldr      	x0, [x0, #0x30]
0x000000010002AF60:	adrp     	x8, #0x10014c000
0x000000010002AF64:	ldr      	x1, [x8, #0xc30]
0x000000010002AF68:	bl       	#0x100105778
0x000000010002AF6C:	ldur     	x2, [x29, #-0x58]
0x000000010002AF70:	mov      	x8, x0
0x000000010002AF74:	ldur     	x0, [x29, #-0x50]
0x000000010002AF78:	adrp     	x9, #0x10014d000
0x000000010002AF7C:	ldr      	x1, [x9, #0x498]
0x000000010002AF80:	and      	w3, w8, #1
0x000000010002AF84:	bl       	#0x100105778
0x000000010002AF88:	ldur     	x0, [x29, #-0x48]
0x000000010002AF8C:	ldrb     	w8, [x0, #0x50]
0x000000010002AF90:	tbz      	w8, #0, #0x10002b078
0x000000010002AF94:	b        	#0x10002af98
0x000000010002AF98:	adrp     	x8, #0x10014f000
0x000000010002AF9C:	ldr      	x0, [x8, #0x900]
0x000000010002AFA0:	adrp     	x8, #0x10014d000
0x000000010002AFA4:	ldr      	x1, [x8, #0x468]
0x000000010002AFA8:	bl       	#0x100105778
0x000000010002AFAC:	mov      	x29, x29
0x000000010002AFB0:	bl       	#0x1001057f0
0x000000010002AFB4:	ldur     	x8, [x29, #-0x48]
0x000000010002AFB8:	stur     	x0, [x29, #-0x60]
0x000000010002AFBC:	ldr      	x0, [x8, #0x38]
0x000000010002AFC0:	adrp     	x8, #0x10014c000
0x000000010002AFC4:	str      	x8, [sp, #0x48]
0x000000010002AFC8:	ldr      	x1, [x8, #0xbc8]
0x000000010002AFCC:	mov      	x2, #0
0x000000010002AFD0:	bl       	#0x100105778
0x000000010002AFD4:	mov      	x29, x29
0x000000010002AFD8:	bl       	#0x1001057f0

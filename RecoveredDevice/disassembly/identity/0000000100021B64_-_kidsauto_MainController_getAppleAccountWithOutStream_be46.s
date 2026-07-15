; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController getAppleAccountWithOutStream_be46:]
; address: 0x100021B64
; inferred-size: 248

0x0000000100021B64:	str      	x8, [sp, #0xf8]
0x0000000100021B68:	sub      	x8, x29, #0x68
0x0000000100021B6C:	str      	x8, [sp, #0x20]
0x0000000100021B70:	str      	x8, [sp, #0x100]
0x0000000100021B74:	bl       	#0x100105388
0x0000000100021B78:	ldr      	x0, [sp, #0x10]
0x0000000100021B7C:	bl       	#0x1001057c0
0x0000000100021B80:	ldr      	x0, [sp, #0x18]
0x0000000100021B84:	mov      	x1, #0
0x0000000100021B88:	str      	x1, [sp, #0x28]
0x0000000100021B8C:	bl       	#0x100105814
0x0000000100021B90:	ldr      	x1, [sp, #0x28]
0x0000000100021B94:	sub      	x0, x29, #0x70
0x0000000100021B98:	bl       	#0x100105814
0x0000000100021B9C:	ldr      	x0, [sp, #0x20]
0x0000000100021BA0:	mov      	w1, #8
0x0000000100021BA4:	bl       	#0x100105238
0x0000000100021BA8:	ldr      	x0, [sp, #0xc8]
0x0000000100021BAC:	ldr      	x1, [sp, #0x28]
0x0000000100021BB0:	bl       	#0x100105814
0x0000000100021BB4:	adrp     	x8, #0x100130000
0x0000000100021BB8:	ldr      	x8, [x8, #0x598]
0x0000000100021BBC:	ldr      	x8, [x8]
0x0000000100021BC0:	ldur     	x9, [x29, #-0x18]
0x0000000100021BC4:	subs     	x8, x8, x9
0x0000000100021BC8:	b.ne     	#0x100021be8
0x0000000100021BCC:	b        	#0x100021bd0
0x0000000100021BD0:	ldp      	x29, x30, [sp, #0x1c0]
0x0000000100021BD4:	ldp      	x28, x27, [sp, #0x1b0]
0x0000000100021BD8:	add      	sp, sp, #0x1d0
0x0000000100021BDC:	ret      	
0x0000000100021BE0:	ldur     	x0, [x29, #-0x78]
0x0000000100021BE4:	bl       	#0x100105250
0x0000000100021BE8:	bl       	#0x100105298
0x0000000100021BEC:	sub      	sp, sp, #0x20
0x0000000100021BF0:	stp      	x29, x30, [sp, #0x10]
0x0000000100021BF4:	add      	x29, sp, #0x10
0x0000000100021BF8:	mov      	x8, x0
0x0000000100021BFC:	mov      	x0, x8
0x0000000100021C00:	str      	x0, [sp, #8]
0x0000000100021C04:	mov      	x0, x8
0x0000000100021C08:	str      	x0, [sp]
0x0000000100021C0C:	ldr      	x0, [x8, #0x20]
0x0000000100021C10:	ldr      	x9, [x8, #0x28]
0x0000000100021C14:	ldr      	x9, [x9, #8]
0x0000000100021C18:	ldr      	x3, [x9, #0x28]
0x0000000100021C1C:	ldr      	x8, [x8, #0x20]
0x0000000100021C20:	ldr      	x4, [x8, #0x68]
0x0000000100021C24:	adrp     	x8, #0x10014c000
0x0000000100021C28:	ldr      	x1, [x8, #0xdb0]
0x0000000100021C2C:	adrp     	x2, #0x100133000
0x0000000100021C30:	add      	x2, x2, #0x340
0x0000000100021C34:	bl       	#0x100105778
0x0000000100021C38:	ldp      	x29, x30, [sp, #0x10]
0x0000000100021C3C:	add      	sp, sp, #0x20
0x0000000100021C40:	ret      	
0x0000000100021C44:	sub      	sp, sp, #0x70
0x0000000100021C48:	stp      	x29, x30, [sp, #0x60]
0x0000000100021C4C:	add      	x29, sp, #0x60
0x0000000100021C50:	mov      	x8, x1
0x0000000100021C54:	mov      	x1, x2
0x0000000100021C58:	str      	x3, [sp, #0x20]

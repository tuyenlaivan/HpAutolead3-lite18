; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController closeApplication_be46:]
; address: 0x10001DD50
; inferred-size: 248

0x000000010001DD50:	bl       	#0x100105778
0x000000010001DD54:	ldr      	x1, [sp, #0x28]
0x000000010001DD58:	mov      	x2, x0
0x000000010001DD5C:	add      	x0, sp, #0x50
0x000000010001DD60:	bl       	#0x100104c68
0x000000010001DD64:	stur     	wzr, [x29, #-0x34]
0x000000010001DD68:	b        	#0x10001dd6c
0x000000010001DD6C:	add      	x0, sp, #0x48
0x000000010001DD70:	mov      	x1, #0
0x000000010001DD74:	bl       	#0x100105814
0x000000010001DD78:	ldur     	w8, [x29, #-0x34]
0x000000010001DD7C:	cbz      	w8, #0x10001dd88
0x000000010001DD80:	b        	#0x10001dd84
0x000000010001DD84:	b        	#0x10001dd8c
0x000000010001DD88:	b        	#0x10001dce4
0x000000010001DD8C:	sub      	x0, x29, #0x18
0x000000010001DD90:	add      	x1, sp, #0x50
0x000000010001DD94:	bl       	#0x100104c50
0x000000010001DD98:	adrp     	x8, #0x10014f000
0x000000010001DD9C:	ldr      	x0, [x8, #0x8d0]
0x000000010001DDA0:	adrp     	x8, #0x10014d000
0x000000010001DDA4:	ldr      	x1, [x8, #0x648]
0x000000010001DDA8:	mov      	x2, #0x20
0x000000010001DDAC:	bl       	#0x100105778
0x000000010001DDB0:	mov      	x29, x29
0x000000010001DDB4:	bl       	#0x1001057f0
0x000000010001DDB8:	str      	x0, [sp, #0x40]
0x000000010001DDBC:	str      	wzr, [sp, #0x3c]
0x000000010001DDC0:	b        	#0x10001ddc4
0x000000010001DDC4:	ldr      	w8, [sp, #0x3c]
0x000000010001DDC8:	subs     	w8, w8, #0x10
0x000000010001DDCC:	b.ge     	#0x10001de18
0x000000010001DDD0:	b        	#0x10001ddd4
0x000000010001DDD4:	ldr      	x0, [sp, #0x40]
0x000000010001DDD8:	ldrsw    	x9, [sp, #0x3c]
0x000000010001DDDC:	sub      	x8, x29, #0x18
0x000000010001DDE0:	ldrb     	w10, [x8, x9]
0x000000010001DDE4:	adrp     	x8, #0x10014d000
0x000000010001DDE8:	ldr      	x1, [x8, #0x378]
0x000000010001DDEC:	adrp     	x2, #0x100137000
0x000000010001DDF0:	add      	x2, x2, #0x440
0x000000010001DDF4:	mov      	x9, sp
0x000000010001DDF8:	mov      	x8, x10
0x000000010001DDFC:	str      	x8, [x9]
0x000000010001DE00:	bl       	#0x100105778
0x000000010001DE04:	b        	#0x10001de08
0x000000010001DE08:	ldr      	w8, [sp, #0x3c]
0x000000010001DE0C:	add      	w8, w8, #1
0x000000010001DE10:	str      	w8, [sp, #0x3c]
0x000000010001DE14:	b        	#0x10001ddc4
0x000000010001DE18:	add      	x8, sp, #0x40
0x000000010001DE1C:	str      	x8, [sp, #0x20]
0x000000010001DE20:	ldr      	x0, [sp, #0x40]
0x000000010001DE24:	bl       	#0x1001057cc
0x000000010001DE28:	ldr      	x9, [sp, #0x30]
0x000000010001DE2C:	mov      	x8, x0
0x000000010001DE30:	ldr      	x0, [sp, #0x20]
0x000000010001DE34:	str      	x8, [x9]
0x000000010001DE38:	mov      	w8, #1
0x000000010001DE3C:	stur     	w8, [x29, #-0x34]
0x000000010001DE40:	mov      	x1, #0
0x000000010001DE44:	bl       	#0x100105814

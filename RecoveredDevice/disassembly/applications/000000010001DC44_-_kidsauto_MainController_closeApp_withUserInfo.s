; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController closeApp:withUserInfo:]
; address: 0x10001DC44
; inferred-size: 268

0x000000010001DC44:	subs     	x8, x8, x9
0x000000010001DC48:	b.ne     	#0x10001dc5c
0x000000010001DC4C:	b        	#0x10001dc50
0x000000010001DC50:	ldp      	x29, x30, [sp, #0x90]
0x000000010001DC54:	add      	sp, sp, #0xa0
0x000000010001DC58:	ret      	
0x000000010001DC5C:	bl       	#0x100105298
0x000000010001DC60:	sub      	sp, sp, #0xf0
0x000000010001DC64:	stp      	x29, x30, [sp, #0xe0]
0x000000010001DC68:	add      	x29, sp, #0xe0
0x000000010001DC6C:	sub      	x8, x29, #0x20
0x000000010001DC70:	str      	x8, [sp, #0x30]
0x000000010001DC74:	mov      	x1, x0
0x000000010001DC78:	adrp     	x8, #0x100130000
0x000000010001DC7C:	ldr      	x8, [x8, #0x598]
0x000000010001DC80:	ldr      	x8, [x8]
0x000000010001DC84:	stur     	x8, [x29, #-8]
0x000000010001DC88:	sub      	x0, x29, #0x28
0x000000010001DC8C:	stur     	xzr, [x29, #-0x28]
0x000000010001DC90:	bl       	#0x100105814
0x000000010001DC94:	adrp     	x8, #0x10014f000
0x000000010001DC98:	ldr      	x0, [x8, #0x958]
0x000000010001DC9C:	ldur     	x2, [x29, #-0x28]
0x000000010001DCA0:	adrp     	x8, #0x10014d000
0x000000010001DCA4:	ldr      	x1, [x8, #0x638]
0x000000010001DCA8:	bl       	#0x100105778
0x000000010001DCAC:	mov      	x29, x29
0x000000010001DCB0:	bl       	#0x1001057f0
0x000000010001DCB4:	stur     	x0, [x29, #-0x30]
0x000000010001DCB8:	ldur     	x8, [x29, #-0x30]
0x000000010001DCBC:	cbnz     	x8, #0x10001dcd8
0x000000010001DCC0:	b        	#0x10001dcc4
0x000000010001DCC4:	ldr      	x8, [sp, #0x30]
0x000000010001DCC8:	str      	xzr, [x8]
0x000000010001DCCC:	mov      	w8, #1
0x000000010001DCD0:	stur     	w8, [x29, #-0x34]
0x000000010001DCD4:	b        	#0x10001de4c
0x000000010001DCD8:	add      	x0, sp, #0x50
0x000000010001DCDC:	bl       	#0x100104c5c
0x000000010001DCE0:	b        	#0x10001dce4
0x000000010001DCE4:	b        	#0x10001dce8
0x000000010001DCE8:	ldur     	x0, [x29, #-0x30]
0x000000010001DCEC:	adrp     	x8, #0x10014d000
0x000000010001DCF0:	ldr      	x1, [x8, #0x640]
0x000000010001DCF4:	mov      	x2, #0x400
0x000000010001DCF8:	bl       	#0x100105778
0x000000010001DCFC:	mov      	x29, x29
0x000000010001DD00:	bl       	#0x1001057f0
0x000000010001DD04:	str      	x0, [sp, #0x48]
0x000000010001DD08:	ldr      	x0, [sp, #0x48]
0x000000010001DD0C:	adrp     	x8, #0x10014c000
0x000000010001DD10:	ldr      	x1, [x8, #0xde0]
0x000000010001DD14:	bl       	#0x100105778
0x000000010001DD18:	cbnz     	x0, #0x10001dd2c
0x000000010001DD1C:	b        	#0x10001dd20
0x000000010001DD20:	mov      	w8, #3
0x000000010001DD24:	stur     	w8, [x29, #-0x34]
0x000000010001DD28:	b        	#0x10001dd6c
0x000000010001DD2C:	ldr      	x0, [sp, #0x48]
0x000000010001DD30:	bl       	#0x1001057d8
0x000000010001DD34:	adrp     	x8, #0x10014c000
0x000000010001DD38:	ldr      	x1, [x8, #0xdd8]
0x000000010001DD3C:	bl       	#0x100105778
0x000000010001DD40:	str      	x0, [sp, #0x28]
0x000000010001DD44:	ldr      	x0, [sp, #0x48]
0x000000010001DD48:	adrp     	x8, #0x10014c000
0x000000010001DD4C:	ldr      	x1, [x8, #0xde0]

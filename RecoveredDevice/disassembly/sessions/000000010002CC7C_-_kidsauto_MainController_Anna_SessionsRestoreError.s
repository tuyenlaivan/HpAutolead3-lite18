; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController Anna_SessionsRestoreError:]
; address: 0x10002CC7C
; inferred-size: 112

0x000000010002CC7C:	ldr      	x9, [x9, #0x20]
0x000000010002CC80:	ldr      	x4, [x9, #0x70]
0x000000010002CC84:	adrp     	x9, #0x10014d000
0x000000010002CC88:	ldr      	x1, [x9, #0x4e0]
0x000000010002CC8C:	and      	w3, w8, #1
0x000000010002CC90:	bl       	#0x100105778
0x000000010002CC94:	ldr      	x0, [sp, #8]
0x000000010002CC98:	mov      	x1, #0
0x000000010002CC9C:	bl       	#0x100105814
0x000000010002CCA0:	ldr      	x0, [sp, #0x10]
0x000000010002CCA4:	bl       	#0x1001056e8
0x000000010002CCA8:	ldp      	x29, x30, [sp, #0x30]
0x000000010002CCAC:	add      	sp, sp, #0x40
0x000000010002CCB0:	ret      	
0x000000010002CCB4:	sub      	sp, sp, #0xd0
0x000000010002CCB8:	stp      	x29, x30, [sp, #0xc0]
0x000000010002CCBC:	add      	x29, sp, #0xc0
0x000000010002CCC0:	mov      	x8, x1
0x000000010002CCC4:	mov      	x1, x2
0x000000010002CCC8:	str      	w3, [sp]
0x000000010002CCCC:	str      	w4, [sp, #4]
0x000000010002CCD0:	str      	x5, [sp, #8]
0x000000010002CCD4:	stur     	x0, [x29, #-8]
0x000000010002CCD8:	stur     	x8, [x29, #-0x10]
0x000000010002CCDC:	sub      	x0, x29, #0x18
0x000000010002CCE0:	str      	x0, [sp, #0x48]
0x000000010002CCE4:	mov      	x8, #0
0x000000010002CCE8:	str      	x8, [sp, #0x50]

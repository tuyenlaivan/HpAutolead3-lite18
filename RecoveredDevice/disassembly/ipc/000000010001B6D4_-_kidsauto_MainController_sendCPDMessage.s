; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController sendCPDMessage:]
; address: 0x10001B6D4
; inferred-size: 164

0x000000010001B6D4:	mov      	x29, x29
0x000000010001B6D8:	bl       	#0x1001057f0
0x000000010001B6DC:	str      	x0, [sp, #8]
0x000000010001B6E0:	ldur     	x4, [x29, #-0x18]
0x000000010001B6E4:	adrp     	x8, #0x10014d000
0x000000010001B6E8:	ldr      	x1, [x8, #0x1c0]
0x000000010001B6EC:	adrp     	x2, #0x100134000
0x000000010001B6F0:	add      	x2, x2, #0x1e0
0x000000010001B6F4:	mov      	x3, #0
0x000000010001B6F8:	str      	x3, [sp, #0x18]
0x000000010001B6FC:	bl       	#0x100105778
0x000000010001B700:	ldr      	x0, [sp, #8]
0x000000010001B704:	bl       	#0x1001057c0
0x000000010001B708:	ldr      	x0, [sp, #0x10]
0x000000010001B70C:	ldr      	x1, [sp, #0x18]
0x000000010001B710:	bl       	#0x100105814
0x000000010001B714:	ldr      	x0, [sp, #0x20]
0x000000010001B718:	bl       	#0x1001056e8
0x000000010001B71C:	ldp      	x29, x30, [sp, #0x40]
0x000000010001B720:	add      	sp, sp, #0x50
0x000000010001B724:	ret      	
0x000000010001B728:	sub      	sp, sp, #0x1e0
0x000000010001B72C:	stp      	x28, x27, [sp, #0x1c0]
0x000000010001B730:	stp      	x29, x30, [sp, #0x1d0]
0x000000010001B734:	add      	x29, sp, #0x1d0
0x000000010001B738:	str      	x0, [sp, #0xb8]
0x000000010001B73C:	mov      	x8, x0
0x000000010001B740:	stur     	x8, [x29, #-0x18]
0x000000010001B744:	stur     	x0, [x29, #-0x20]
0x000000010001B748:	bl       	#0x1001056f4
0x000000010001B74C:	mov      	x1, x0
0x000000010001B750:	ldr      	x0, [sp, #0xb8]
0x000000010001B754:	str      	x1, [sp, #0xc0]
0x000000010001B758:	ldr      	x0, [x0, #0x20]
0x000000010001B75C:	adrp     	x8, #0x10014c000
0x000000010001B760:	ldr      	x1, [x8, #0xbd0]
0x000000010001B764:	bl       	#0x100105778
0x000000010001B768:	stur     	w0, [x29, #-0x24]
0x000000010001B76C:	adrp     	x8, #0x10014f000
0x000000010001B770:	str      	x8, [sp, #0xd8]
0x000000010001B774:	ldr      	x0, [x8, #0x7f0]

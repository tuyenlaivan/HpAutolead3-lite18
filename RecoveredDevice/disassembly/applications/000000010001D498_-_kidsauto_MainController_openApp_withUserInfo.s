; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController openApp:withUserInfo:]
; address: 0x10001D498
; inferred-size: 272

0x000000010001D498:	str      	x0, [sp, #8]
0x000000010001D49C:	ldr      	x4, [sp, #0x20]
0x000000010001D4A0:	adrp     	x8, #0x10014d000
0x000000010001D4A4:	ldr      	x1, [x8, #0x1c0]
0x000000010001D4A8:	adrp     	x2, #0x100134000
0x000000010001D4AC:	add      	x2, x2, #0x1e0
0x000000010001D4B0:	mov      	x3, #0
0x000000010001D4B4:	str      	x3, [sp, #0x18]
0x000000010001D4B8:	bl       	#0x100105778
0x000000010001D4BC:	ldr      	x0, [sp, #8]
0x000000010001D4C0:	bl       	#0x1001057c0
0x000000010001D4C4:	ldr      	x0, [sp, #0x10]
0x000000010001D4C8:	ldr      	x1, [sp, #0x18]
0x000000010001D4CC:	bl       	#0x100105814
0x000000010001D4D0:	adrp     	x8, #0x100130000
0x000000010001D4D4:	ldr      	x8, [x8, #0x598]
0x000000010001D4D8:	ldr      	x8, [x8]
0x000000010001D4DC:	ldur     	x9, [x29, #-8]
0x000000010001D4E0:	subs     	x8, x8, x9
0x000000010001D4E4:	b.ne     	#0x10001d4f8
0x000000010001D4E8:	b        	#0x10001d4ec
0x000000010001D4EC:	ldp      	x29, x30, [sp, #0x60]
0x000000010001D4F0:	add      	sp, sp, #0x70
0x000000010001D4F4:	ret      	
0x000000010001D4F8:	bl       	#0x100105298
0x000000010001D4FC:	sub      	sp, sp, #0x90
0x000000010001D500:	stp      	x29, x30, [sp, #0x80]
0x000000010001D504:	add      	x29, sp, #0x80
0x000000010001D508:	str      	x0, [sp, #8]
0x000000010001D50C:	mov      	x8, x0
0x000000010001D510:	stur     	x8, [x29, #-8]
0x000000010001D514:	stur     	x0, [x29, #-0x10]
0x000000010001D518:	bl       	#0x1001056f4
0x000000010001D51C:	str      	x0, [sp, #0x38]
0x000000010001D520:	adrp     	x8, #0x10014f000
0x000000010001D524:	ldr      	x0, [x8, #0x7b0]
0x000000010001D528:	adrp     	x8, #0x10014c000
0x000000010001D52C:	ldr      	x1, [x8, #0xbf8]
0x000000010001D530:	bl       	#0x100105778
0x000000010001D534:	mov      	x29, x29
0x000000010001D538:	bl       	#0x1001057f0
0x000000010001D53C:	str      	x0, [sp]
0x000000010001D540:	adrp     	x8, #0x10014c000
0x000000010001D544:	ldr      	x1, [x8, #0xc00]
0x000000010001D548:	adrp     	x2, #0x100134000
0x000000010001D54C:	add      	x2, x2, #0x940
0x000000010001D550:	mov      	x4, #0
0x000000010001D554:	str      	x4, [sp, #0x30]
0x000000010001D558:	mov      	x3, x4
0x000000010001D55C:	mov      	w8, #1
0x000000010001D560:	and      	w5, w8, #1
0x000000010001D564:	bl       	#0x100105778
0x000000010001D568:	ldr      	x0, [sp]
0x000000010001D56C:	bl       	#0x1001057c0
0x000000010001D570:	adrp     	x0, #0x100130000
0x000000010001D574:	ldr      	x0, [x0, #0x5b8]
0x000000010001D578:	bl       	#0x1001057e4
0x000000010001D57C:	mov      	x29, x29
0x000000010001D580:	bl       	#0x1001057f0
0x000000010001D584:	mov      	x1, x0
0x000000010001D588:	ldr      	x0, [sp, #8]
0x000000010001D58C:	str      	x1, [sp, #0x18]
0x000000010001D590:	add      	x8, sp, #0x40
0x000000010001D594:	str      	x8, [sp, #0x10]
0x000000010001D598:	adrp     	x9, #0x100130000
0x000000010001D59C:	ldr      	x9, [x9, #0x518]
0x000000010001D5A0:	str      	x9, [sp, #0x40]
0x000000010001D5A4:	mov      	w9, #-0x3e000000

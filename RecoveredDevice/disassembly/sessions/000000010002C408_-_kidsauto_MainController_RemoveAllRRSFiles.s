; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController RemoveAllRRSFiles:]
; address: 0x10002C408
; inferred-size: 276

0x000000010002C408:	ldr      	x0, [x8, #0x20]
0x000000010002C40C:	ldr      	x3, [x8, #0x28]
0x000000010002C410:	ldr      	x4, [x8, #0x30]
0x000000010002C414:	adrp     	x8, #0x10014c000
0x000000010002C418:	ldr      	x1, [x8, #0xdb0]
0x000000010002C41C:	adrp     	x2, #0x100133000
0x000000010002C420:	add      	x2, x2, #0x420
0x000000010002C424:	bl       	#0x100105778
0x000000010002C428:	ldp      	x29, x30, [sp, #0x10]
0x000000010002C42C:	add      	sp, sp, #0x20
0x000000010002C430:	ret      	
0x000000010002C434:	sub      	sp, sp, #0xb0
0x000000010002C438:	stp      	x29, x30, [sp, #0xa0]
0x000000010002C43C:	add      	x29, sp, #0xa0
0x000000010002C440:	mov      	x8, x1
0x000000010002C444:	mov      	x1, x2
0x000000010002C448:	str      	x3, [sp]
0x000000010002C44C:	stur     	x0, [x29, #-8]
0x000000010002C450:	stur     	x8, [x29, #-0x10]
0x000000010002C454:	sub      	x0, x29, #0x18
0x000000010002C458:	str      	x0, [sp, #0x38]
0x000000010002C45C:	mov      	x8, #0
0x000000010002C460:	str      	x8, [sp, #0x40]
0x000000010002C464:	stur     	xzr, [x29, #-0x18]
0x000000010002C468:	bl       	#0x100105814
0x000000010002C46C:	ldr      	x1, [sp]
0x000000010002C470:	sub      	x0, x29, #0x20
0x000000010002C474:	str      	x0, [sp, #0x30]
0x000000010002C478:	stur     	xzr, [x29, #-0x20]
0x000000010002C47C:	bl       	#0x100105814
0x000000010002C480:	mov      	x1, #0
0x000000010002C484:	mov      	x0, x1
0x000000010002C488:	bl       	#0x100105394
0x000000010002C48C:	mov      	x29, x29
0x000000010002C490:	bl       	#0x1001057f0
0x000000010002C494:	str      	x0, [sp, #0x10]
0x000000010002C498:	add      	x8, sp, #0x48
0x000000010002C49C:	str      	x8, [sp, #8]
0x000000010002C4A0:	adrp     	x9, #0x100130000
0x000000010002C4A4:	ldr      	x9, [x9, #0x518]
0x000000010002C4A8:	str      	x9, [sp, #0x48]
0x000000010002C4AC:	mov      	w9, #-0x3e000000
0x000000010002C4B0:	str      	w9, [sp, #0x50]
0x000000010002C4B4:	str      	wzr, [sp, #0x54]
0x000000010002C4B8:	adrp     	x9, #0x10002c000
0x000000010002C4BC:	add      	x9, x9, #0x574
0x000000010002C4C0:	str      	x9, [sp, #0x58]
0x000000010002C4C4:	adrp     	x9, #0x100130000
0x000000010002C4C8:	add      	x9, x9, #0xfe0
0x000000010002C4CC:	str      	x9, [sp, #0x60]
0x000000010002C4D0:	add      	x8, x8, #0x20
0x000000010002C4D4:	str      	x8, [sp, #0x28]
0x000000010002C4D8:	ldur     	x0, [x29, #-0x18]
0x000000010002C4DC:	bl       	#0x1001057cc
0x000000010002C4E0:	ldr      	x8, [sp, #8]
0x000000010002C4E4:	str      	x0, [sp, #0x68]
0x000000010002C4E8:	add      	x8, x8, #0x28
0x000000010002C4EC:	str      	x8, [sp, #0x20]
0x000000010002C4F0:	ldur     	x0, [x29, #-8]
0x000000010002C4F4:	bl       	#0x1001057cc
0x000000010002C4F8:	ldr      	x8, [sp, #8]
0x000000010002C4FC:	str      	x0, [sp, #0x70]
0x000000010002C500:	add      	x8, x8, #0x30
0x000000010002C504:	str      	x8, [sp, #0x18]
0x000000010002C508:	ldur     	x0, [x29, #-0x20]
0x000000010002C50C:	bl       	#0x1001057cc
0x000000010002C510:	ldr      	x1, [sp, #8]
0x000000010002C514:	mov      	x8, x0
0x000000010002C518:	ldr      	x0, [sp, #0x10]

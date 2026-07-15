; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController TouchToText:]
; address: 0x10002F994
; inferred-size: 100

0x000000010002F994:	str      	x0, [sp, #0x98]
0x000000010002F998:	cbz      	x0, #0x10002f9ac
0x000000010002F99C:	b        	#0x10002f9a0
0x000000010002F9A0:	ldr      	x8, [sp, #0x98]
0x000000010002F9A4:	str      	x8, [sp, #0x90]
0x000000010002F9A8:	b        	#0x10002f9bc
0x000000010002F9AC:	adrp     	x8, #0x100132000
0x000000010002F9B0:	add      	x8, x8, #0xf40
0x000000010002F9B4:	str      	x8, [sp, #0x90]
0x000000010002F9B8:	b        	#0x10002f9bc
0x000000010002F9BC:	ldr      	x0, [sp, #0x90]
0x000000010002F9C0:	bl       	#0x1001057cc
0x000000010002F9C4:	mov      	x8, x0
0x000000010002F9C8:	ldr      	x0, [sp, #0x98]
0x000000010002F9CC:	add      	x9, sp, #0x178
0x000000010002F9D0:	str      	x9, [sp, #0x68]
0x000000010002F9D4:	str      	x8, [sp, #0x178]
0x000000010002F9D8:	bl       	#0x1001057c0
0x000000010002F9DC:	ldur     	x0, [x29, #-0xc0]
0x000000010002F9E0:	ldur     	x13, [x29, #-0xc8]
0x000000010002F9E4:	add      	x8, sp, #0x190
0x000000010002F9E8:	str      	x8, [sp, #0x80]
0x000000010002F9EC:	ldr      	x12, [sp, #0x190]
0x000000010002F9F0:	add      	x8, sp, #0x188
0x000000010002F9F4:	str      	x8, [sp, #0x78]

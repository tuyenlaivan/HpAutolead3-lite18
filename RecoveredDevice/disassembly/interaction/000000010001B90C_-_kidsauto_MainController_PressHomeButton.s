; source: E:\Code\Tools\HpAutolead3-lite18\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon
; symbol: -[kidsauto_MainController PressHomeButton:]
; address: 0x10001B90C
; inferred-size: 260

0x000000010001B90C:	fsub     	s0, s0, s2
0x000000010001B910:	fdiv     	s0, s0, s1
0x000000010001B914:	fmul     	s0, s0, s1
0x000000010001B918:	ldur     	s1, [x29, #-0x74]
0x000000010001B91C:	fadd     	s0, s0, s1
0x000000010001B920:	stur     	s0, [x29, #-0x98]
0x000000010001B924:	fmov     	s0, wzr
0x000000010001B928:	stur     	s0, [x29, #-0x9c]
0x000000010001B92C:	stur     	s0, [x29, #-0xa0]
0x000000010001B930:	ldur     	w8, [x29, #-0x24]
0x000000010001B934:	subs     	w8, w8, #1
0x000000010001B938:	b.ne     	#0x10001b98c
0x000000010001B93C:	b        	#0x10001b940
0x000000010001B940:	adrp     	x8, #0x10014f000
0x000000010001B944:	str      	x8, [sp, #0xa8]
0x000000010001B948:	ldr      	x0, [x8, #0x800]
0x000000010001B94C:	ldur     	s0, [x29, #-0x7c]
0x000000010001B950:	ldur     	s1, [x29, #-0x80]
0x000000010001B954:	adrp     	x8, #0x10014d000
0x000000010001B958:	str      	x8, [sp, #0xb0]
0x000000010001B95C:	ldr      	x1, [x8, #0x1d0]
0x000000010001B960:	bl       	#0x100105778
0x000000010001B964:	ldr      	x9, [sp, #0xa8]
0x000000010001B968:	ldr      	x8, [sp, #0xb0]
0x000000010001B96C:	stur     	s0, [x29, #-0x9c]
0x000000010001B970:	ldr      	x0, [x9, #0x800]
0x000000010001B974:	ldur     	s0, [x29, #-0x8c]
0x000000010001B978:	ldur     	s1, [x29, #-0x90]
0x000000010001B97C:	ldr      	x1, [x8, #0x1d0]
0x000000010001B980:	bl       	#0x100105778
0x000000010001B984:	stur     	s0, [x29, #-0xa0]
0x000000010001B988:	b        	#0x10001bc8c
0x000000010001B98C:	ldur     	w8, [x29, #-0x24]
0x000000010001B990:	subs     	w8, w8, #2
0x000000010001B994:	b.ne     	#0x10001b9e8
0x000000010001B998:	b        	#0x10001b99c
0x000000010001B99C:	adrp     	x8, #0x10014f000
0x000000010001B9A0:	str      	x8, [sp, #0x98]
0x000000010001B9A4:	ldr      	x0, [x8, #0x800]
0x000000010001B9A8:	ldur     	s0, [x29, #-0x80]
0x000000010001B9AC:	ldur     	s1, [x29, #-0x84]
0x000000010001B9B0:	adrp     	x8, #0x10014d000
0x000000010001B9B4:	str      	x8, [sp, #0xa0]
0x000000010001B9B8:	ldr      	x1, [x8, #0x1d0]
0x000000010001B9BC:	bl       	#0x100105778
0x000000010001B9C0:	ldr      	x9, [sp, #0x98]
0x000000010001B9C4:	ldr      	x8, [sp, #0xa0]
0x000000010001B9C8:	stur     	s0, [x29, #-0x9c]
0x000000010001B9CC:	ldr      	x0, [x9, #0x800]
0x000000010001B9D0:	ldur     	s0, [x29, #-0x8c]
0x000000010001B9D4:	ldur     	s1, [x29, #-0x90]
0x000000010001B9D8:	ldr      	x1, [x8, #0x1d0]
0x000000010001B9DC:	bl       	#0x100105778
0x000000010001B9E0:	stur     	s0, [x29, #-0xa0]
0x000000010001B9E4:	b        	#0x10001bc88
0x000000010001B9E8:	ldur     	w8, [x29, #-0x24]
0x000000010001B9EC:	subs     	w8, w8, #3
0x000000010001B9F0:	b.ne     	#0x10001ba44
0x000000010001B9F4:	b        	#0x10001b9f8
0x000000010001B9F8:	adrp     	x8, #0x10014f000
0x000000010001B9FC:	str      	x8, [sp, #0x88]
0x000000010001BA00:	ldr      	x0, [x8, #0x800]
0x000000010001BA04:	ldur     	s0, [x29, #-0x84]
0x000000010001BA08:	ldur     	s1, [x29, #-0x88]
0x000000010001BA0C:	adrp     	x8, #0x10014d000

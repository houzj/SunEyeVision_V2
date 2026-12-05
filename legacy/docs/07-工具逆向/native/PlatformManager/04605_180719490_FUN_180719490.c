
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180719490(void)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  undefined4 uStack_a0;
  undefined4 uStack_98;
  undefined4 uStack_90;
  undefined4 uStack_88;
  undefined1 auStack_78 [4];
  undefined4 uStack_74;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  uStack_74 = 0;
  FUN_180718c90();
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  FUN_180577de0(&uStack_68,&UNK_18076dfb0,0x20);
  uVar1 = FUN_1806e3830();
  lVar2 = FUN_1806d5c30(uVar1,&uStack_68);
  if (0xf < uStack_50) {
    func_0x000180745cac(CONCAT71(uStack_67,uStack_68));
  }
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  if (lVar2 == 0) {
    auStack_78[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_18076dfe0,0x73);
    uStack_74 = 1;
    uVar1 = FUN_1806e5700(uVar1,&UNK_1807c54a0);
    func_0x0001806e5630(auStack_78,uVar1);
    FUN_1806e55d0(auStack_48);
  }
  uRam000000018085cf58 = *(undefined8 *)(lVar2 + 0x50);
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x30;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085cf60 =
       FUN_1806eb7e0(uRam000000018085cf58,uRam000000018085cea8,&UNK_18076e024,0x10);
  lRam000000018085cf68 = *(longlong *)(lVar2 + 0x50) + 0xa8;
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0xd8;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085cf70 =
       FUN_1806eb7e0(lRam000000018085cf68,uRam000000018085cf50,&UNK_18076e028,0x10);
  lRam000000018085cf78 = *(longlong *)(lVar2 + 0x50) + 0x150;
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0xe8;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085cf80 =
       FUN_1806eb7e0(lRam000000018085cf78,uRam000000018085cf18,&UNK_18076e058,0x10);
  uRam000000018085cf88 = *(undefined8 *)(lRam000000018085cf78 + 0x50);
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x20;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085cf98 =
       FUN_1806eb7e0(uRam000000018085cf88,uRam000000018085d128,&UNK_18076e080,0x10);
  lRam000000018085cfa0 = *(longlong *)(lRam000000018085cf78 + 0x50) + 0xa8;
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x20;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085cfa8 =
       FUN_1806eb7e0(lRam000000018085cfa0,uRam000000018085ceb8,&UNK_18076e088,0x10);
  lRam000000018085cfb0 = *(longlong *)(lVar2 + 0x50) + 0x1f8;
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x58;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085cfb8 =
       FUN_1806eb7e0(lRam000000018085cfb0,uRam000000018085d120,&UNK_18076e090,0x10);
  uRam000000018085cfc0 = *(undefined8 *)(lRam000000018085cfb0 + 0x60);
  lRam000000018085cfc8 = *(longlong *)(lRam000000018085cfb0 + 0x60) + 0x38;
  lRam000000018085cfd0 = *(longlong *)(lVar2 + 0x50) + 0x2a0;
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x28;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085cfd8 =
       FUN_1806eb7e0(lRam000000018085cfd0,uRam000000018085cec0,&UNK_18076e0b8,0x10);
  lRam000000018085cfe0 = *(longlong *)(lVar2 + 0x50) + 0x348;
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x40;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085cfe8 =
       FUN_1806eb7e0(lRam000000018085cfe0,uRam000000018085ced8,&UNK_18076e0c0,0x10);
  lRam000000018085cff0 = *(longlong *)(lVar2 + 0x50) + 0x3f0;
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x30;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085cff8 =
       FUN_1806eb7e0(lRam000000018085cff0,uRam000000018085cef8,&UNK_18076e0d0,0x10);
  lRam000000018085d000 = *(longlong *)(lVar2 + 0x50) + 0x498;
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x40;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085d008 =
       FUN_1806eb7e0(lRam000000018085d000,uRam000000018085cf20,&UNK_18076e0e0,0x10);
  lRam000000018085d010 = *(longlong *)(lVar2 + 0x50) + 0x540;
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x40;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085d018 =
       FUN_1806eb7e0(lRam000000018085d010,uRam000000018085cf40,&UNK_18076e0f0,0x10);
  lRam000000018085d020 = *(longlong *)(lVar2 + 0x50) + 0x5e8;
  uStack_88 = 0xffffffff;
  uStack_90 = 0x20;
  uStack_98 = 0x80;
  uStack_a0 = 8;
  uStack_a8 = 0xffffffff;
  uRam000000018085d028 =
       FUN_1806eb7e0(lRam000000018085d020,uRam000000018085cef0,&UNK_18076e108,0x28);
  uRam000000018085d030 = *(undefined8 *)(lRam000000018085d020 + 0x60);
  lRam000000018085d038 = *(longlong *)(lVar2 + 0x50) + 0x690;
  uStack_88 = 0xffffffff;
  uStack_90 = 0x20;
  uStack_98 = 0x50;
  uStack_a0 = 8;
  uStack_a8 = 0xffffffff;
  uRam000000018085d040 =
       FUN_1806eb7e0(lRam000000018085d038,uRam000000018085cf10,&UNK_18076e148,0x28);
  lRam000000018085d048 = *(longlong *)(lVar2 + 0x50) + 0x738;
  uStack_88 = 0xffffffff;
  uStack_90 = 0x20;
  uStack_98 = 0x58;
  uStack_a0 = 8;
  uStack_a8 = 0xffffffff;
  uRam000000018085d050 =
       FUN_1806eb7e0(lRam000000018085d048,uRam000000018085cf90,&UNK_18076e160,0x28);
  uRam000000018085d058 = *(undefined8 *)(lRam000000018085d048 + 0x60);
  lRam000000018085d060 = *(longlong *)(lRam000000018085d048 + 0x60) + 0x38;
  lRam000000018085d068 = *(longlong *)(lVar2 + 0x50) + 0x7e0;
  uStack_88 = 0xffffffff;
  uStack_90 = 0x20;
  uStack_98 = 0x48;
  uStack_a0 = 8;
  uStack_a8 = 0xffffffff;
  uRam000000018085d070 =
       FUN_1806eb7e0(lRam000000018085d068,uRam000000018085ced0,&UNK_18076e17c,0x28);
  lRam000000018085d078 = *(longlong *)(lVar2 + 0x50) + 0x888;
  uStack_88 = 0xffffffff;
  uStack_90 = 0x20;
  uStack_98 = 0x50;
  uStack_a0 = 8;
  uStack_a8 = 0xffffffff;
  uRam000000018085d080 =
       FUN_1806eb7e0(lRam000000018085d078,uRam000000018085cee0,&UNK_18076e180,0x28);
  lRam000000018085d088 = *(longlong *)(lVar2 + 0x50) + 0x930;
  uStack_88 = 0xffffffff;
  uStack_90 = 0x20;
  uStack_98 = 0x50;
  uStack_a0 = 8;
  uStack_a8 = 0xffffffff;
  uRam000000018085d090 =
       FUN_1806eb7e0(lRam000000018085d088,uRam000000018085cf08,&UNK_18076e190,0x28);
  lRam000000018085d098 = *(longlong *)(lVar2 + 0x50) + 0x9d8;
  uStack_88 = 0xffffffff;
  uStack_90 = 0x20;
  uStack_98 = 0x50;
  uStack_a0 = 8;
  uStack_a8 = 0xffffffff;
  uRam000000018085d0a0 =
       FUN_1806eb7e0(lRam000000018085d098,uRam000000018085cf30,&UNK_18076e198,0x28);
  lRam000000018085d0a8 = *(longlong *)(lVar2 + 0x50) + 0xa80;
  uStack_88 = 0xffffffff;
  uStack_90 = 0x20;
  uStack_98 = 0x50;
  uStack_a0 = 8;
  uStack_a8 = 0xffffffff;
  uRam000000018085d0b0 =
       FUN_1806eb7e0(lRam000000018085d0a8,uRam000000018085d118,&UNK_18076e1a0,0x28);
  lRam000000018085d0b8 = *(longlong *)(lVar2 + 0x50) + 0xb28;
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x60;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085d0c0 =
       FUN_1806eb7e0(lRam000000018085d0b8,uRam000000018085cee8,&UNK_18076e1a8,0x10);
  uRam000000018085d0c8 = *(undefined8 *)(lRam000000018085d0b8 + 0x50);
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x28;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085d0d0 =
       FUN_1806eb7e0(uRam000000018085d0c8,uRam000000018085ceb0,&UNK_18076e1c8,0x10);
  lRam000000018085d0d8 = *(longlong *)(lVar2 + 0x50) + 0xbd0;
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x30;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085d0e0 =
       FUN_1806eb7e0(lRam000000018085d0d8,uRam000000018085cf38,&UNK_18076e1d0,0x10);
  uRam000000018085d0e8 = *(undefined8 *)(lRam000000018085d0d8 + 0x50);
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x70;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085d0f0 =
       FUN_1806eb7e0(uRam000000018085d0e8,uRam000000018085cf00,&UNK_18076e1d8,0x10);
  lRam000000018085d0f8 = *(longlong *)(lVar2 + 0x50) + 0xc78;
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x30;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085d100 =
       FUN_1806eb7e0(lRam000000018085d0f8,uRam000000018085cec8,&UNK_18076e1ec,0x10);
  uRam000000018085d108 = *(undefined8 *)(lRam000000018085d0f8 + 0x50);
  uStack_88 = 0xffffffff;
  uStack_90 = 8;
  uStack_98 = 0x40;
  uStack_a0 = 0xffffffff;
  uStack_a8 = 0xffffffff;
  uRam000000018085d110 =
       FUN_1806eb7e0(uRam000000018085d108,uRam000000018085cf48,&UNK_18076e1f0,0x10);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_c8);
  return;
}


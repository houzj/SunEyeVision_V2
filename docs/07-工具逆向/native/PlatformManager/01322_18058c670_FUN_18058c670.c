
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058c670(undefined1 *param_1)

{
  longlong lVar1;
  int iVar2;
  longlong lVar3;
  undefined1 auStack_f8 [32];
  uint uStack_d8;
  uint uStack_d0;
  uint uStack_c8;
  uint uStack_c0;
  uint uStack_b8;
  uint uStack_b0;
  uint uStack_a8;
  uint uStack_a0;
  uint uStack_98;
  uint uStack_90;
  undefined8 uStack_88;
  undefined4 uStack_80;
  undefined4 uStack_78;
  undefined8 uStack_74;
  uint uStack_6c;
  char acStack_68 [64];
  ulonglong uStack_28;
  longlong lVar4;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  lVar3 = 0;
  uStack_80 = 0;
  acStack_68[0] = '\0';
  acStack_68[1] = '\0';
  acStack_68[2] = '\0';
  acStack_68[3] = '\0';
  acStack_68[4] = '\0';
  acStack_68[5] = '\0';
  acStack_68[6] = '\0';
  acStack_68[7] = '\0';
  acStack_68[8] = '\0';
  acStack_68[9] = '\0';
  acStack_68[10] = '\0';
  acStack_68[0xb] = '\0';
  acStack_68[0xc] = '\0';
  acStack_68[0xd] = '\0';
  acStack_68[0xe] = '\0';
  acStack_68[0xf] = '\0';
  acStack_68[0x10] = '\0';
  acStack_68[0x11] = '\0';
  acStack_68[0x12] = '\0';
  acStack_68[0x13] = '\0';
  acStack_68[0x14] = '\0';
  acStack_68[0x15] = '\0';
  acStack_68[0x16] = '\0';
  acStack_68[0x17] = '\0';
  acStack_68[0x18] = '\0';
  acStack_68[0x19] = '\0';
  acStack_68[0x1a] = '\0';
  acStack_68[0x1b] = '\0';
  acStack_68[0x1c] = '\0';
  acStack_68[0x1d] = '\0';
  acStack_68[0x1e] = '\0';
  acStack_68[0x1f] = '\0';
  acStack_68[0x20] = '\0';
  acStack_68[0x21] = '\0';
  acStack_68[0x22] = '\0';
  acStack_68[0x23] = '\0';
  acStack_68[0x24] = '\0';
  acStack_68[0x25] = '\0';
  acStack_68[0x26] = '\0';
  acStack_68[0x27] = '\0';
  acStack_68[0x28] = '\0';
  acStack_68[0x29] = '\0';
  acStack_68[0x2a] = '\0';
  acStack_68[0x2b] = '\0';
  acStack_68[0x2c] = '\0';
  acStack_68[0x2d] = '\0';
  acStack_68[0x2e] = '\0';
  acStack_68[0x2f] = '\0';
  acStack_68[0x30] = '\0';
  acStack_68[0x31] = '\0';
  acStack_68[0x32] = '\0';
  acStack_68[0x33] = '\0';
  acStack_68[0x34] = '\0';
  acStack_68[0x35] = '\0';
  acStack_68[0x36] = '\0';
  acStack_68[0x37] = '\0';
  acStack_68[0x38] = '\0';
  acStack_68[0x39] = '\0';
  acStack_68[0x3a] = '\0';
  acStack_68[0x3b] = '\0';
  acStack_68[0x3c] = '\0';
  acStack_68[0x3d] = '\0';
  acStack_68[0x3e] = '\0';
  acStack_68[0x3f] = 0;
  uStack_78 = 0;
  uStack_74 = 0;
  uStack_6c = 0;
  iVar2 = UuidCreate(&uStack_78);
  if (iVar2 == 0) {
    uStack_90 = uStack_6c >> 0x18;
    uStack_98 = uStack_6c >> 0x10 & 0xff;
    uStack_a0 = uStack_6c >> 8 & 0xff;
    uStack_a8 = uStack_6c & 0xff;
    uStack_b0 = (uint)uStack_74._7_1_;
    uStack_b8 = (uint)uStack_74._6_1_;
    uStack_c0 = (uint)uStack_74._5_1_;
    uStack_c8 = (uint)uStack_74._4_1_;
    uStack_d0 = (uint)uStack_74._2_2_;
    uStack_d8 = (uint)(ushort)uStack_74;
    _snprintf(acStack_68,0x3f,&UNK_1807ca640,uStack_78);
  }
  else {
    QueryPerformanceCounter(&uStack_88);
    _snprintf(acStack_68,0x3f,&UNK_1807ca638,uStack_88);
  }
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  if (acStack_68[0] != '\0') {
    lVar4 = -1;
    do {
      lVar3 = lVar4 + 1;
      lVar1 = lVar4 + 1;
      lVar4 = lVar3;
    } while (acStack_68[lVar1] != '\0');
  }
  FUN_180577de0(param_1,acStack_68,lVar3);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_f8);
  return;
}


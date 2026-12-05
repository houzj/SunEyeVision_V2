
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805bd600(longlong param_1)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  undefined8 uStack_88;
  undefined1 uStack_80;
  undefined8 uStack_70;
  undefined8 uStack_68;
  char acStack_58 [64];
  ulonglong uStack_18;
  longlong lVar5;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  *(undefined1 *)(param_1 + 0xed) = 1;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar3 = FUN_18057a310();
    uStack_98 = 0x8a4;
    FUN_18057a4b0(uVar3,2,&UNK_1807d1210,&UNK_1807d11e8);
  }
  uStack_68 = 0xf;
  uStack_70 = 0;
  uStack_80 = 0;
  acStack_58[0] = '\0';
  acStack_58[1] = '\0';
  acStack_58[2] = '\0';
  acStack_58[3] = '\0';
  acStack_58[4] = '\0';
  acStack_58[5] = '\0';
  acStack_58[6] = '\0';
  acStack_58[7] = '\0';
  acStack_58[8] = '\0';
  acStack_58[9] = '\0';
  acStack_58[10] = '\0';
  acStack_58[0xb] = '\0';
  acStack_58[0xc] = '\0';
  acStack_58[0xd] = '\0';
  acStack_58[0xe] = '\0';
  acStack_58[0xf] = '\0';
  acStack_58[0x10] = '\0';
  acStack_58[0x11] = '\0';
  acStack_58[0x12] = '\0';
  acStack_58[0x13] = '\0';
  acStack_58[0x14] = '\0';
  acStack_58[0x15] = '\0';
  acStack_58[0x16] = '\0';
  acStack_58[0x17] = '\0';
  acStack_58[0x18] = '\0';
  acStack_58[0x19] = '\0';
  acStack_58[0x1a] = '\0';
  acStack_58[0x1b] = '\0';
  acStack_58[0x1c] = '\0';
  acStack_58[0x1d] = '\0';
  acStack_58[0x1e] = '\0';
  acStack_58[0x1f] = '\0';
  acStack_58[0x20] = '\0';
  acStack_58[0x21] = '\0';
  acStack_58[0x22] = '\0';
  acStack_58[0x23] = '\0';
  acStack_58[0x24] = '\0';
  acStack_58[0x25] = '\0';
  acStack_58[0x26] = '\0';
  acStack_58[0x27] = '\0';
  acStack_58[0x28] = '\0';
  acStack_58[0x29] = '\0';
  acStack_58[0x2a] = '\0';
  acStack_58[0x2b] = '\0';
  acStack_58[0x2c] = '\0';
  acStack_58[0x2d] = '\0';
  acStack_58[0x2e] = '\0';
  acStack_58[0x2f] = '\0';
  acStack_58[0x30] = '\0';
  acStack_58[0x31] = '\0';
  acStack_58[0x32] = '\0';
  acStack_58[0x33] = '\0';
  acStack_58[0x34] = '\0';
  acStack_58[0x35] = '\0';
  acStack_58[0x36] = '\0';
  acStack_58[0x37] = '\0';
  acStack_58[0x38] = '\0';
  acStack_58[0x39] = '\0';
  acStack_58[0x3a] = '\0';
  acStack_58[0x3b] = '\0';
  acStack_58[0x3c] = '\0';
  acStack_58[0x3d] = '\0';
  acStack_58[0x3e] = '\0';
  acStack_58[0x3f] = 0;
  _snprintf(acStack_58,0x3f,&UNK_1807c90b0,0x7f0);
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  lVar5 = -1;
  do {
    lVar4 = lVar5 + 1;
    lVar1 = lVar5 + 1;
    lVar5 = lVar4;
  } while (acStack_58[lVar1] != '\0');
  FUN_1806203a0(0x1808f6af0,acStack_58,lVar4,1);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_b8);
  return;
}


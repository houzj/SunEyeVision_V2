
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063bb80(undefined1 *param_1)

{
  longlong lVar1;
  undefined4 uVar2;
  longlong lVar3;
  undefined1 auStack_58 [32];
  undefined4 uStack_38;
  char acStack_30 [32];
  ulonglong uStack_10;
  longlong lVar4;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  lVar3 = 0;
  uStack_38 = 0;
  acStack_30[0] = '\0';
  acStack_30[1] = '\0';
  acStack_30[2] = '\0';
  acStack_30[3] = '\0';
  acStack_30[4] = '\0';
  acStack_30[5] = '\0';
  acStack_30[6] = '\0';
  acStack_30[7] = '\0';
  acStack_30[8] = '\0';
  acStack_30[9] = '\0';
  acStack_30[10] = '\0';
  acStack_30[0xb] = '\0';
  acStack_30[0xc] = '\0';
  acStack_30[0xd] = '\0';
  acStack_30[0xe] = '\0';
  acStack_30[0xf] = '\0';
  acStack_30[0x10] = '\0';
  acStack_30[0x11] = '\0';
  acStack_30[0x12] = '\0';
  acStack_30[0x13] = '\0';
  acStack_30[0x14] = '\0';
  acStack_30[0x15] = '\0';
  acStack_30[0x16] = '\0';
  acStack_30[0x17] = '\0';
  acStack_30[0x18] = '\0';
  acStack_30[0x19] = '\0';
  acStack_30[0x1a] = '\0';
  acStack_30[0x1b] = '\0';
  acStack_30[0x1c] = '\0';
  acStack_30[0x1d] = '\0';
  acStack_30[0x1e] = '\0';
  acStack_30[0x1f] = 0;
  uVar2 = GetLastError();
  _snprintf(acStack_30,0x1f,&UNK_1807c90b0,uVar2);
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  if (acStack_30[0] != '\0') {
    lVar4 = -1;
    do {
      lVar3 = lVar4 + 1;
      lVar1 = lVar4 + 1;
      lVar4 = lVar3;
    } while (acStack_30[lVar1] != '\0');
  }
  FUN_180577de0(param_1,acStack_30,lVar3);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}


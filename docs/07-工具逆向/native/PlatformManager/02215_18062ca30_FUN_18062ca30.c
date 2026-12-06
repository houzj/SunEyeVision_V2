
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062ca30(undefined8 param_1,longlong *param_2,undefined8 param_3)

{
  longlong lVar1;
  undefined4 uVar2;
  int iVar3;
  undefined8 *puVar4;
  longlong lVar5;
  longlong lVar6;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar7;
  undefined1 auStack_58 [32];
  char acStack_38 [32];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  acStack_38[0] = '\0';
  puVar4 = (undefined8 *)(*param_2 + 0x20);
  acStack_38[1] = '\0';
  acStack_38[2] = '\0';
  acStack_38[3] = '\0';
  acStack_38[4] = '\0';
  acStack_38[5] = '\0';
  acStack_38[6] = '\0';
  acStack_38[7] = '\0';
  acStack_38[8] = '\0';
  acStack_38[9] = '\0';
  acStack_38[10] = '\0';
  acStack_38[0xb] = '\0';
  acStack_38[0xc] = '\0';
  acStack_38[0xd] = '\0';
  acStack_38[0xe] = '\0';
  acStack_38[0xf] = '\0';
  acStack_38[0x10] = '\0';
  acStack_38[0x11] = '\0';
  acStack_38[0x12] = '\0';
  acStack_38[0x13] = '\0';
  acStack_38[0x14] = '\0';
  acStack_38[0x15] = '\0';
  acStack_38[0x16] = '\0';
  acStack_38[0x17] = '\0';
  acStack_38[0x18] = '\0';
  acStack_38[0x19] = '\0';
  acStack_38[0x1a] = '\0';
  acStack_38[0x1b] = '\0';
  acStack_38[0x1c] = '\0';
  acStack_38[0x1d] = '\0';
  acStack_38[0x1e] = '\0';
  acStack_38[0x1f] = 0;
  if (0xf < *(ulonglong *)(*param_2 + 0x38)) {
    puVar4 = (undefined8 *)*puVar4;
  }
  uVar2 = atoi(puVar4);
  uVar7 = extraout_XMM0_Da;
  if ((uRam0000000180976944 & 1) == 0) {
    uRam0000000180976944 = uRam0000000180976944 | 1;
    puRam0000000180976948 = &UNK_1807ecd40;
    uRam0000000180976950 = 0;
    uRam0000000180976958 = 0;
    uVar7 = FUN_180745c88(FUN_18075fac0);
  }
  iVar3 = FUN_1806b1cf0(uVar7,uVar2);
  if (iVar3 == 0) {
    _snprintf();
    if (acStack_38[0] == '\0') {
      lVar5 = 0;
    }
    else {
      lVar6 = -1;
      do {
        lVar5 = lVar6 + 1;
        lVar1 = lVar6 + 1;
        lVar6 = lVar5;
      } while (acStack_38[lVar1] != '\0');
    }
    FUN_180596e20(param_3,0,acStack_38,lVar5);
  }
  else {
    _snprintf(acStack_38,0x1f,&UNK_1807d7c04,iVar3);
    if (acStack_38[0] == '\0') {
      lVar5 = 0;
    }
    else {
      lVar6 = -1;
      do {
        lVar5 = lVar6 + 1;
        lVar1 = lVar6 + 1;
        lVar6 = lVar5;
      } while (acStack_38[lVar1] != '\0');
    }
    FUN_180577de0(param_3,acStack_38,lVar5);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}


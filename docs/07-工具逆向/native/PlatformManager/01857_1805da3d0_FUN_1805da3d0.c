
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805da3d0(undefined8 param_1,undefined8 param_2)

{
  longlong lVar1;
  char cVar2;
  undefined4 uVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined1 auStack_a8 [32];
  undefined *puStack_88;
  char *pcStack_80;
  undefined8 auStack_78 [3];
  ulonglong uStack_60;
  char acStack_58 [64];
  ulonglong uStack_18;
  longlong lVar8;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar5 = FUN_18057a310();
    puStack_88 = (undefined *)CONCAT44(puStack_88._4_4_,0x7ff);
    FUN_18057a4b0(uVar5,2,&UNK_1807d69a0,&UNK_1807d69c8);
  }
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
  GetCurrentProcessId();
  puVar6 = (undefined8 *)FUN_18058f9c0(auStack_78);
  uVar3 = GetCurrentProcessId();
  if (0xf < (ulonglong)puVar6[3]) {
    puVar6 = (undefined8 *)*puVar6;
  }
  pcStack_80 = (char *)CONCAT44(pcStack_80._4_4_,uVar3);
  puStack_88 = &UNK_1807d6a10;
  _snprintf(acStack_58,0x3f,&UNK_1807cbcd8,puVar6);
  if (0xf < uStack_60) {
    __3_YAXPEAX_Z(auStack_78[0]);
  }
  iVar4 = FUN_1805e3840(param_1,acStack_58);
  if (iVar4 == 0) {
    if (acStack_58[0] == '\0') {
      lVar7 = 0;
    }
    else {
      lVar8 = -1;
      do {
        lVar7 = lVar8 + 1;
        lVar1 = lVar8 + 1;
        lVar8 = lVar7;
      } while (acStack_58[lVar1] != '\0');
    }
    FUN_180577de0(param_2,acStack_58,lVar7);
  }
  cVar2 = FUN_18057a5b0(1);
  if (cVar2 != '\0') {
    uVar5 = FUN_18057a310();
    pcStack_80 = acStack_58;
    puStack_88 = (undefined *)CONCAT44(puStack_88._4_4_,0x809);
    FUN_18057a4b0(uVar5,1,&UNK_1807d69f0,&UNK_1807d69c8);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_a8);
  return;
}


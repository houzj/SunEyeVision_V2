
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e16f0(void)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined8 in_R9;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined *puStack_70;
  char acStack_68 [64];
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  iVar3 = FUN_1805e1820();
  if (iVar3 == 0) {
    FUN_180596e20(in_R9,0,&UNK_1807d7da4,3);
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_70 = &UNK_1807d7dc0;
      uStack_78 = 0x1263;
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807d7ea0);
    }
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
    _snprintf(acStack_68,0x3f,&UNK_1807d7c04,iVar3);
    if (acStack_68[0] == '\0') {
      FUN_180577de0(in_R9,acStack_68,0);
    }
    else {
      lVar5 = -1;
      do {
        lVar1 = lVar5 + 1;
        lVar5 = lVar5 + 1;
      } while (acStack_68[lVar1] != '\0');
      FUN_180577de0(in_R9,acStack_68);
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_98);
  return;
}


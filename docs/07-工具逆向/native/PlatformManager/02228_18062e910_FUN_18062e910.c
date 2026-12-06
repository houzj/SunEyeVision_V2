
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062e910(undefined8 param_1,longlong param_2,int param_3,undefined8 param_4)

{
  longlong lVar1;
  int iVar2;
  longlong lVar3;
  undefined1 auStack_58 [32];
  char acStack_38 [32];
  ulonglong uStack_18;
  longlong lVar4;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  iVar2 = FUN_180659ca0(param_1,param_2 + 5,param_3 + -5);
  if (iVar2 != 0) {
    acStack_38[0] = '\0';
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
    _snprintf(acStack_38,0x1f,&UNK_1807d7c04,iVar2);
    if (acStack_38[0] == '\0') {
      lVar3 = 0;
    }
    else {
      lVar4 = -1;
      do {
        lVar3 = lVar4 + 1;
        lVar1 = lVar4 + 1;
        lVar4 = lVar3;
      } while (acStack_38[lVar1] != '\0');
    }
    FUN_180577de0(param_4,acStack_38,lVar3);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}


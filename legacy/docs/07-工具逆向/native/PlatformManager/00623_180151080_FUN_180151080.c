
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180151080(longlong param_1,char param_2,int *param_3)

{
  int iVar1;
  undefined1 auStack_48 [32];
  undefined1 auStack_28 [4];
  undefined2 uStack_24;
  short sStack_22;
  ushort uStack_20;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  if (*param_3 == 0) {
    iVar1 = GetConsoleScreenBufferInfo(*(undefined8 *)(param_1 + 0xd8),auStack_28);
    if (iVar1 == 0) {
      iVar1 = GetLastError();
      *param_3 = iVar1;
    }
    else {
      FUN_180150924(auStack_28);
      *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x4000000;
      *(short *)(param_1 + 0xf2) = sStack_22 - sRam0000000180854f98;
      *(undefined2 *)(param_1 + 0xf0) = uStack_24;
      if (param_2 != '\0') {
        *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x8000000;
        *(ushort *)(param_1 + 0xf4) = uStack_20 & 0x88;
      }
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_48);
  return;
}


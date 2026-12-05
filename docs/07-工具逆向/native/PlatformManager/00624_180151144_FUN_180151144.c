
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180151144(longlong param_1,char param_2,int *param_3)

{
  int iVar1;
  undefined1 auStack_58 [32];
  undefined1 uStack_38;
  int *piStack_30;
  undefined1 auStack_28 [8];
  ushort uStack_20;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  if (*param_3 == 0) {
    if ((*(uint *)(param_1 + 0x38) & 0x4000000) != 0) {
      uStack_38 = 0;
      piStack_30 = param_3;
      iVar1 = FUN_180150aa0(param_1,(int)*(short *)(param_1 + 0xf0),0,
                            (int)*(short *)(param_1 + 0xf2));
      if (iVar1 != 0) goto code_r0x0001801511ff;
    }
    if (((param_2 != '\0') && ((*(uint *)(param_1 + 0x38) & 0x8000000) != 0)) &&
       ((iVar1 = GetConsoleScreenBufferInfo(*(undefined8 *)(param_1 + 0xd8),auStack_28), iVar1 == 0
        || (iVar1 = SetConsoleTextAttribute
                              (*(undefined8 *)(param_1 + 0xd8),
                               *(ushort *)(param_1 + 0xf4) | uStack_20 & 0xff77), iVar1 == 0)))) {
      iVar1 = GetLastError();
      *param_3 = iVar1;
    }
  }
code_r0x0001801511ff:
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}


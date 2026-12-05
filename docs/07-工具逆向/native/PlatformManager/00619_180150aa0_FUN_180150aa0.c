
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180150aa0(longlong param_1,undefined4 param_2,undefined1 param_3,undefined4 param_4,
                  undefined1 param_5,int *param_6)

{
  int iVar1;
  undefined4 uVar2;
  undefined1 auStack_88 [32];
  undefined1 uStack_68;
  undefined1 auStack_58 [24];
  ulonglong uStack_40;
  
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if (*param_6 == 0) {
    do {
      iVar1 = GetConsoleScreenBufferInfo(*(undefined8 *)(param_1 + 0xd8),auStack_58);
      if (iVar1 == 0) {
        iVar1 = GetLastError();
        *param_6 = iVar1;
      }
      uStack_68 = param_5;
      uVar2 = FUN_1801509c0(auStack_58,param_2,param_3,param_4);
      iVar1 = SetConsoleCursorPosition(*(undefined8 *)(param_1 + 0xd8),uVar2);
      if (iVar1 != 0) goto code_r0x000180150b40;
      iVar1 = GetLastError();
    } while (iVar1 == 0x57);
    iVar1 = GetLastError();
    *param_6 = iVar1;
  }
code_r0x000180150b40:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_88);
  return;
}



/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180150b5c(longlong param_1,int *param_2)

{
  int iVar1;
  undefined1 auStack_68 [32];
  undefined4 *puStack_48;
  undefined4 uStack_38;
  undefined4 uStack_34;
  short sStack_30;
  short sStack_2e;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  uStack_38 = 0;
  if (*param_2 == 0) {
    iVar1 = SetConsoleTextAttribute(*(undefined8 *)(param_1 + 0xd8),7);
    if ((iVar1 != 0) &&
       (iVar1 = SetConsoleCursorPosition(*(undefined8 *)(param_1 + 0xd8),0), iVar1 != 0)) {
      do {
        iVar1 = GetConsoleScreenBufferInfo(*(undefined8 *)(param_1 + 0xd8),&sStack_30);
        if (iVar1 == 0) break;
        puStack_48 = &uStack_34;
        iVar1 = FillConsoleOutputCharacterW
                          (*(undefined8 *)(param_1 + 0xd8),0x20,(int)sStack_2e * (int)sStack_30,
                           uStack_38);
        if (iVar1 != 0) {
          puStack_48 = &uStack_34;
          iVar1 = FillConsoleOutputAttribute(*(undefined8 *)(param_1 + 0xd8),7,uStack_34,uStack_38);
          if (iVar1 != 0) {
            uRam0000000180854f98 = 0;
            FUN_180150924(&sStack_30);
            goto code_r0x000180150c43;
          }
        }
        iVar1 = GetLastError();
      } while (iVar1 == 0x57);
    }
    iVar1 = GetLastError();
    *param_2 = iVar1;
  }
code_r0x000180150c43:
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_68);
  return;
}


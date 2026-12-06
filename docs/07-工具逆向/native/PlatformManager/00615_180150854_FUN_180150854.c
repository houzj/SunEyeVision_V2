
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180150854(longlong param_1)

{
  int *piVar1;
  uint uVar2;
  longlong lVar3;
  int iVar4;
  undefined4 uVar5;
  undefined1 auStack_58 [32];
  undefined1 auStack_38 [8];
  undefined1 auStack_30 [24];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) & 0xfffffeff;
  piVar1 = (int *)(param_1 + 100);
  *piVar1 = *piVar1 + -1;
  lVar3 = *(longlong *)(param_1 + 0x10);
  uVar2 = *(uint *)(param_1 + 0x38);
  if ((((*piVar1 == 0) && ((uVar2 & 1) == 0)) && ((uVar2 & 0x40) != 0)) &&
     (*(uint *)(param_1 + 0x38) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)) {
    piVar1 = (int *)(lVar3 + 0x10);
    *piVar1 = *piVar1 + -1;
  }
  if (((*(uint *)(param_1 + 0x38) & 0x20000) != 0) && ((*(uint *)(param_1 + 0x38) & 0x2000000) != 0)
     ) {
    func_0x000180746610(auStack_30,0,0x14);
    iVar4 = WriteConsoleInputW(*(undefined8 *)(param_1 + 0xd8),auStack_30,1,auStack_38);
    if (iVar4 == 0) {
      uVar5 = GetLastError();
      FUN_180148494(lVar3,uVar5);
      goto code_r0x00018015090a;
    }
  }
  if (*(longlong *)(param_1 + 0xe0) != 0) {
    CloseHandle();
    *(undefined8 *)(param_1 + 0xe0) = 0;
  }
code_r0x00018015090a:
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}


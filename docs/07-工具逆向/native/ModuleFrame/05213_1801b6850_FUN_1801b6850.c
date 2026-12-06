
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1801b6850(longlong param_1)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  longlong lVar5;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  iVar4 = 0;
  local_28 = 0;
  iVar3 = 0;
  if ((*(byte *)(param_1 + 0x28) & 1) != 0) {
    iVar3 = 2;
  }
  iVar3 = iVar3 + *(int *)(param_1 + 0x38) * 2;
  if (0 < *(int *)(param_1 + 0x38)) {
    lVar5 = 0;
    do {
      uVar1 = FUN_1801b7e30(*(undefined8 *)(*(longlong *)(param_1 + 0x40) + 8 + lVar5));
      if (uVar1 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = FUN_1801a6f90(uVar1);
      }
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 8;
      iVar3 = iVar3 + iVar2 + uVar1;
    } while (iVar4 < *(int *)(param_1 + 0x38));
  }
  iVar4 = FUN_1801ddc40(param_1 + 8);
  iVar3 = iVar3 + iVar4;
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    iVar4 = FUN_18019f750(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe);
    iVar3 = iVar3 + iVar4;
  }
  *(int *)(param_1 + 0x2c) = iVar3;
  return iVar3;
}


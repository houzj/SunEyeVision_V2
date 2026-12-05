
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1801b75c0(longlong param_1)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  uint uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar5 = 0;
  iVar3 = 0;
  local_28 = 0;
  uVar1 = *(uint *)(param_1 + 0x28);
  if ((uVar1 & 0xf) != 0) {
    iVar3 = 0;
    if ((uVar1 & 1) != 0) {
      iVar3 = 2;
    }
    if ((uVar1 >> 1 & 1) != 0) {
      iVar3 = iVar3 + 2;
    }
    if ((uVar1 >> 2 & 1) != 0) {
      iVar3 = iVar3 + 2;
    }
    if ((uVar1 >> 3 & 1) != 0) {
      iVar3 = iVar3 + 2;
    }
  }
  iVar3 = iVar3 + *(int *)(param_1 + 0x38) * 2;
  uVar6 = uVar5;
  if (0 < *(int *)(param_1 + 0x38)) {
    do {
      uVar1 = FUN_1801b7e30(*(undefined8 *)(*(longlong *)(param_1 + 0x40) + 8 + uVar6));
      if (uVar1 < 0x80) {
        iVar2 = 1;
      }
      else {
        iVar2 = FUN_1801a6f90(uVar1);
      }
      uVar4 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar4;
      iVar3 = iVar3 + iVar2 + uVar1;
      uVar6 = uVar6 + 8;
    } while ((int)uVar4 < *(int *)(param_1 + 0x38));
  }
  iVar2 = FUN_1801ddc40(param_1 + 8);
  iVar3 = iVar3 + iVar2;
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    iVar2 = FUN_18019f750(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe);
    iVar3 = iVar3 + iVar2;
  }
  *(int *)(param_1 + 0x2c) = iVar3;
  return iVar3;
}


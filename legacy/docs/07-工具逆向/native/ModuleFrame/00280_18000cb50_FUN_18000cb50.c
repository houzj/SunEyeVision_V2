
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18000cb50(longlong param_1,undefined8 param_2)

{
  ulonglong uVar1;
  uint uVar2;
  ulonglong uVar3;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar1 = 0;
  local_28 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_18019eec0(1,*(undefined4 *)(param_1 + 0x30),param_2);
  }
  uVar3 = uVar1;
  if (0 < *(int *)(param_1 + 0x20)) {
    do {
      FUN_18019e590(2,*(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8 + uVar1),param_2);
      uVar2 = (int)uVar3 + 1;
      uVar1 = uVar1 + 8;
      uVar3 = (ulonglong)uVar2;
    } while ((int)uVar2 < *(int *)(param_1 + 0x20));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1801a20a0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}


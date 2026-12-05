
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801c5380(longlong param_1,undefined8 param_2)

{
  uint uVar1;
  uint uVar2;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar2 = 0;
  local_28 = 0;
  if ((*(byte *)(param_1 + 0x28) & 1) != 0) {
    FUN_18019e460(1,*(undefined1 *)(param_1 + 0x48),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 1 & 1) != 0) {
    FUN_18019e460(2,*(undefined1 *)(param_1 + 0x49),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 2 & 1) != 0) {
    FUN_18019e460(3,*(undefined1 *)(param_1 + 0x4a),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 3 & 1) != 0) {
    FUN_18019e460(7,*(undefined1 *)(param_1 + 0x4b),param_2);
  }
  uVar1 = *(uint *)(param_1 + 0x38);
  if (uVar1 != 0) {
    do {
      FUN_18019ed00(999,*(undefined8 *)
                         (*(longlong *)(param_1 + 0x40) + 8 + (longlong)(int)uVar2 * 8),param_2);
      uVar2 = uVar2 + 1;
    } while (uVar2 < uVar1);
  }
  FUN_1801e1b10(param_1 + 8,1000,0x20000000,param_2);
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    FUN_1801a20a0(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe,param_2);
  }
  return;
}


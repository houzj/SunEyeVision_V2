
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801c5ac0(longlong param_1,undefined8 param_2)

{
  uint uVar1;
  uint uVar2;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar2 = 0;
  local_28 = 0;
  uVar1 = *(uint *)(param_1 + 0x20);
  if (uVar1 != 0) {
    do {
      FUN_18019ed00(2,*(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar2 = uVar2 + 1;
    } while (uVar2 < uVar1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    FUN_18019f200(3,*(undefined8 *)(param_1 + 0x30),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    FUN_18019f500(4,*(undefined8 *)(param_1 + 0x38),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    FUN_18019f500(5,*(undefined8 *)(param_1 + 0x40),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    FUN_18019e870(6,*(undefined8 *)(param_1 + 0x48),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
    FUN_18019e700(7,*(undefined8 *)(param_1 + 0x50),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) {
    FUN_18019f200(8,*(undefined8 *)(param_1 + 0x58),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1801a20a0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}



/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180003200(longlong param_1,undefined8 param_2)

{
  uint uVar1;
  uint uVar2;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar2 = 0;
  local_28 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_18019eec0(1,*(undefined4 *)(param_1 + 0x30),param_2);
  }
  uVar1 = *(uint *)(param_1 + 0x20);
  if (uVar1 != 0) {
    do {
      FUN_18019ed00(2,*(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar2 = uVar2 + 1;
    } while (uVar2 < uVar1);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1801a20a0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}



/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_18000cc00(longlong param_1,undefined8 param_2,undefined1 *param_3)

{
  undefined8 uVar1;
  ulonglong uVar2;
  uint uVar3;
  ulonglong uVar4;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar2 = 0;
  local_28 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    param_3 = (undefined1 *)FUN_180001db0(1,*(undefined4 *)(param_1 + 0x30));
  }
  uVar4 = uVar2;
  if (0 < *(int *)(param_1 + 0x20)) {
    do {
      uVar1 = *(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8 + uVar2);
      *param_3 = 0x12;
      param_3 = (undefined1 *)FUN_1801a7270(uVar1,param_3 + 1);
      uVar3 = (int)uVar4 + 1;
      uVar2 = uVar2 + 8;
      uVar4 = (ulonglong)uVar3;
    } while ((int)uVar3 < *(int *)(param_1 + 0x20));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    param_3 = (undefined1 *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  return param_3;
}


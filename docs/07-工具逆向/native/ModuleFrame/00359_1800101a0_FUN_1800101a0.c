
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800101a0(undefined8 param_1,longlong param_2)

{
  ulonglong uVar1;
  uint uVar2;
  ulonglong uVar3;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined1 local_40 [16];
  undefined8 local_30;
  undefined8 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  uVar1 = 0;
  local_48 = 0;
  uVar3 = uVar1;
  if (0 < *(int *)(param_2 + 0x30)) {
    do {
      local_28 = 0xf;
      local_30 = 0;
      local_40[0] = 0;
      FUN_180006470(local_40,*(undefined8 *)(*(longlong *)(param_2 + 0x38) + 8 + uVar1),0,
                    0xffffffffffffffff);
      FUN_1800100f0(param_1,local_40);
      uVar2 = (int)uVar3 + 1;
      uVar1 = uVar1 + 8;
      uVar3 = (ulonglong)uVar2;
    } while ((int)uVar2 < *(int *)(param_2 + 0x30));
  }
  return 0;
}


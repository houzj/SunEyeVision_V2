
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_180090bd0(longlong param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined1 auStack_58 [32];
  undefined4 local_38;
  undefined1 local_30;
  undefined7 uStack_2f;
  longlong local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  local_38 = 0;
  if (((*(uint *)(param_1 + 0x70) & 2) == 0) &&
     (uVar1 = **(ulonglong **)(param_1 + 0x40), uVar1 != 0)) {
    local_18 = 0xf;
    uVar2 = *(ulonglong *)(param_1 + 0x68);
    if (*(ulonglong *)(param_1 + 0x68) < uVar1) {
      uVar2 = uVar1;
    }
    local_20 = 0;
    local_30 = 0;
    FUN_180006300(&local_30,**(longlong **)(param_1 + 0x20),uVar2 - **(longlong **)(param_1 + 0x20))
    ;
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    if (local_18 < 0x10) {
      if (local_20 + 1U != 0) {
        memmove(param_2,&local_30,local_20 + 1U);
        param_2[2] = local_20;
        param_2[3] = local_18;
        return param_2;
      }
    }
    else {
      *param_2 = CONCAT71(uStack_2f,local_30);
    }
    param_2[3] = local_18;
    param_2[2] = local_20;
  }
  else {
    if (((*(uint *)(param_1 + 0x70) & 4) == 0) && (**(longlong **)(param_1 + 0x38) != 0)) {
      local_18 = 0xf;
      local_20 = 0;
      local_30 = 0;
      FUN_180006300(&local_30,**(longlong **)(param_1 + 0x18),
                    ((longlong)**(int **)(param_1 + 0x50) + **(longlong **)(param_1 + 0x38)) -
                    **(longlong **)(param_1 + 0x18));
    }
    else {
      local_18 = 0xf;
      local_20 = 0;
      local_30 = 0;
    }
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    if (local_18 < 0x10) {
      if (local_20 + 1U != 0) {
        memmove(param_2,&local_30,local_20 + 1U);
      }
    }
    else {
      *param_2 = CONCAT71(uStack_2f,local_30);
    }
    param_2[3] = local_18;
    param_2[2] = local_20;
  }
  return param_2;
}


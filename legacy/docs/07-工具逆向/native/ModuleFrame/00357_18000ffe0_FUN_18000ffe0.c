
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18000ffe0(longlong *param_1,int param_2,undefined8 *param_3)

{
  int iVar1;
  undefined8 uVar2;
  undefined1 auStack_68 [48];
  undefined4 local_38;
  undefined8 local_30;
  undefined8 *local_28;
  ulonglong local_20;
  
  local_30 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  local_38 = 0;
  local_28 = param_3;
  if (param_2 < 0) {
    if (0xf < (ulonglong)param_3[3]) {
      operator_delete((void *)*param_3);
    }
    param_3[3] = 0xf;
    param_3[2] = 0;
    *(undefined1 *)param_3 = 0;
    uVar2 = 0xe0000014;
  }
  else {
    FUN_18000fb90();
    iVar1 = (**(code **)(*param_1 + 0x18))(param_1);
    if (param_2 < iVar1) {
      FUN_180006470(*(undefined8 *)(*(longlong *)(param_1[2] + 0x38) + 8 + (longlong)param_2 * 8),
                    param_3,0,0xffffffffffffffff);
    }
    else {
      uVar2 = FUN_18000de60(param_1[2] + 0x28);
      FUN_180006470(uVar2,param_3,0,0xffffffffffffffff);
    }
    if (0xf < (ulonglong)param_3[3]) {
      operator_delete((void *)*param_3);
    }
    param_3[3] = 0xf;
    param_3[2] = 0;
    *(undefined1 *)param_3 = 0;
    uVar2 = 0;
  }
  return uVar2;
}


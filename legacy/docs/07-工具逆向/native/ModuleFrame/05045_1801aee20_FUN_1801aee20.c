
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1801aee20(undefined8 *param_1,undefined4 *param_2)

{
  byte bVar1;
  ulonglong uVar2;
  ulonglong extraout_RAX;
  undefined1 auStack_68 [32];
  char local_48 [8];
  undefined1 local_40 [16];
  undefined8 local_30;
  undefined8 local_28;
  undefined8 local_20;
  undefined8 *local_18;
  ulonglong local_10;
  
  local_20 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  *param_2 = 0;
  local_18 = param_1;
  uVar2 = FUN_1801b06d0(param_1,local_48);
  if ((char)uVar2 == '\0') {
    if (0xf < (ulonglong)param_1[3]) {
      operator_delete((void *)*param_1);
      uVar2 = extraout_RAX;
    }
    uVar2 = uVar2 & 0xffffffffffffff00;
  }
  else {
    if (local_48[0] == '\0') {
      local_28 = 0xf;
      local_30 = 0;
      local_40[0] = 0;
      FUN_180006470(local_40,param_1,0,0xffffffffffffffff);
      bVar1 = FUN_1801aef80(local_40,param_2);
    }
    else {
      bVar1 = FUN_1801aef10(param_1,param_2);
    }
    if (0xf < (ulonglong)param_1[3]) {
      operator_delete((void *)*param_1);
    }
    uVar2 = (ulonglong)bVar1;
  }
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  return uVar2;
}


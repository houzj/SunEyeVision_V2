
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong VM_M_QueryModuleConfigParam(undefined8 param_1,char *param_2)

{
  ulonglong uVar1;
  undefined1 auStack_258 [32];
  undefined1 *local_238;
  undefined4 local_228;
  undefined1 local_224 [524];
  ulonglong local_18;
  
                    /* 0x1412a0  153  VM_M_QueryModuleConfigParam */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_258;
  local_228 = 0;
  memset(local_224,0,0x200);
  uVar1 = VM_M_QueryModuleConfigParamEx(param_1,&local_228);
  if ((int)uVar1 == 0) {
    local_238 = local_224;
    *(undefined4 *)(param_2 + 0x40) = local_228;
    _snprintf_s(param_2,0x40,0xffffffffffffffff,"%s");
    uVar1 = uVar1 & 0xffffffff;
  }
  return uVar1;
}


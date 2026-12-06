
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180158200(longlong param_1)

{
  DWORD DVar1;
  int *piVar2;
  undefined1 auStack_248 [32];
  undefined8 local_228;
  undefined1 local_220 [16];
  undefined8 local_210;
  undefined8 local_208;
  undefined1 local_200 [56];
  _TIME_DYNAMIC_ZONE_INFORMATION local_1c8;
  ulonglong local_18;
  
  local_228 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_248;
  DVar1 = GetDynamicTimeZoneInformation(&local_1c8);
  if (DVar1 != 0xffffffff) {
    if (*(int *)(param_1 + 0x20) != 0) {
      local_1c8.StandardBias = local_1c8.DaylightBias;
    }
    return -local_1c8.StandardBias - local_1c8.Bias;
  }
  local_208 = 0xf;
  local_210 = 0;
  local_220[0] = 0;
  FUN_180006300(local_220,"Failed getting timezone info. ",0x1e);
  piVar2 = _errno();
  FUN_180157f70(local_200,local_220,*piVar2);
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_200,(ThrowInfo *)&DAT_1802a03d8);
}


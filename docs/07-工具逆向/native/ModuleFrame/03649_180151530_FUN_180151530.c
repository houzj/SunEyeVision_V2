
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180151530(longlong param_1)

{
  undefined1 auStack_d8 [32];
  undefined1 local_b8;
  undefined7 uStack_b7;
  undefined8 local_a8;
  ulonglong local_a0;
  undefined8 local_98;
  undefined1 *local_90;
  undefined **local_88 [3];
  undefined1 local_70 [16];
  undefined8 local_60;
  undefined8 local_58;
  undefined **local_50 [3];
  undefined1 local_38 [16];
  undefined8 local_28;
  undefined8 local_20;
  ulonglong local_18;
  
  local_98 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  if (*(longlong *)(param_1 + 0x20) == 0) {
    local_a0 = 0xf;
    local_a8 = 0;
    local_b8 = 0;
    FUN_180006300(&local_b8,"Failed re opening file - was not opened before",0x2e);
    local_90 = &local_b8;
    std::exception::exception((exception *)local_88);
    local_88[0] = spdlog::spdlog_ex::vftable;
    local_58 = 0xf;
    local_60 = 0;
    local_70[0] = 0;
    FUN_18001f540(local_70,&local_b8);
    if (0xf < local_a0) {
      operator_delete((void *)CONCAT71(uStack_b7,local_b8));
    }
    local_a0 = 0xf;
    local_a8 = 0;
    local_b8 = 0;
    std::exception::exception((exception *)local_50,(exception *)local_88);
    local_50[0] = spdlog::spdlog_ex::vftable;
    local_20 = 0xf;
    local_28 = 0;
    local_38[0] = 0;
    FUN_180006470(local_38,local_70,0,0xffffffffffffffff);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_50,(ThrowInfo *)&DAT_1802a03d8);
  }
  FUN_180151370(param_1,param_1 + 0x10,1);
  return;
}


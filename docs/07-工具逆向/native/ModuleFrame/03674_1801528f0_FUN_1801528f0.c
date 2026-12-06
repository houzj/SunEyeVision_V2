
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_1801528f0(longlong param_1,undefined8 param_2,longlong param_3)

{
  _Thrd_imp_t *p_Var1;
  undefined1 auStack_118 [32];
  undefined **local_f8 [2];
  undefined8 local_e8;
  ulonglong local_e0;
  code *local_d8;
  longlong local_d0;
  _Thrd_imp_t *local_c8;
  longlong local_c0;
  _Thrd_imp_t *local_b8;
  undefined8 local_b0;
  undefined **local_a8 [3];
  undefined1 local_90 [16];
  undefined8 local_80;
  undefined8 local_78;
  undefined **local_70 [3];
  undefined1 local_58 [16];
  undefined8 local_48;
  undefined8 local_40;
  ulonglong local_38;
  
  local_b0 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_c0 = param_1;
  FUN_180151f80();
  *(undefined8 *)(param_1 + 0x50) = 0;
  *(undefined8 *)(param_1 + 0x58) = 0;
  *(undefined8 *)(param_1 + 0x60) = 0;
  *(undefined8 *)(param_1 + 0x80) = 0;
  if (999 < param_3 - 1U) {
    local_e0 = 0xf;
    local_e8 = 0;
    local_f8[0] = (undefined **)((ulonglong)local_f8[0] & 0xffffffffffffff00);
    FUN_180006300(local_f8,"spdlog::thread_pool(): invalid threads_n param (valid range is 1-1000)",
                  0x46);
    local_c8 = (_Thrd_imp_t *)local_f8;
    std::exception::exception((exception *)local_a8);
    local_a8[0] = spdlog::spdlog_ex::vftable;
    local_78 = 0xf;
    local_80 = 0;
    local_90[0] = 0;
    FUN_18001f540(local_90,local_f8);
    if (0xf < local_e0) {
      operator_delete(local_f8[0]);
    }
    local_e0 = 0xf;
    local_e8 = 0;
    local_f8[0] = (undefined **)((ulonglong)local_f8[0] & 0xffffffffffffff00);
    std::exception::exception((exception *)local_70,(exception *)local_a8);
    local_70[0] = spdlog::spdlog_ex::vftable;
    local_40 = 0xf;
    local_48 = 0;
    local_58[0] = 0;
    FUN_180006470(local_58,local_90,0,0xffffffffffffffff);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_70,(ThrowInfo *)&DAT_1802a03d8);
  }
  for (; param_3 != 0; param_3 = param_3 + -1) {
    if (*(longlong *)(param_1 + 0x58) == *(longlong *)(param_1 + 0x60)) {
      FUN_1801522b0(param_1 + 0x50);
    }
    p_Var1 = *(_Thrd_imp_t **)(param_1 + 0x58);
    local_c8 = p_Var1;
    local_b8 = p_Var1;
    if (p_Var1 != (_Thrd_imp_t *)0x0) {
      std::_Pad::_Pad((_Pad *)local_f8);
      local_f8[0] = std::
                    _LaunchPad<std::_Bind<1,void,std::_Pmf_wrap<void_(__cdecl_spdlog::details::thread_pool::*)(void)___ptr64,void,spdlog::details::thread_pool>,spdlog::details::thread_pool*___ptr64>_>
                    ::vftable;
      local_d8 = FUN_180152680;
      local_d0 = param_1;
      std::_Pad::_Launch((_Pad *)local_f8,p_Var1);
      std::_Pad::~_Pad((_Pad *)local_f8);
    }
    *(longlong *)(param_1 + 0x58) = *(longlong *)(param_1 + 0x58) + 0x10;
  }
  return param_1;
}


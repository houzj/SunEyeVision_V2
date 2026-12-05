
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

exception * FUN_180157f70(exception *param_1,undefined8 *param_2,undefined4 param_3)

{
  exception *peVar1;
  exception *peVar2;
  undefined1 auStack_298 [32];
  exception *local_278;
  undefined8 local_270;
  undefined8 *local_268;
  undefined8 uStack_260;
  ulonglong local_250;
  undefined **local_248;
  undefined1 *local_240;
  undefined8 local_238;
  undefined8 local_230;
  undefined1 local_228 [512];
  ulonglong local_28;
  
  local_270 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_298;
  local_278 = param_1;
  std::exception::exception(param_1);
  *(undefined ***)param_1 = spdlog::spdlog_ex::vftable;
  peVar1 = param_1 + 0x18;
  *(undefined8 *)(param_1 + 0x30) = 0xf;
  *(undefined8 *)(param_1 + 0x28) = 0;
  *peVar1 = (exception)0x0;
  local_238 = 0;
  local_248 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  local_240 = local_228;
  local_230 = 500;
  local_268 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    local_268 = (undefined8 *)*param_2;
  }
  uStack_260 = param_2[2];
  FUN_180157d00(&local_248,param_3,&local_268);
  peVar2 = (exception *)FUN_180157f30(&local_268,&local_248);
  if (peVar1 != peVar2) {
    if (0xf < *(ulonglong *)(param_1 + 0x30)) {
      operator_delete(*(void **)peVar1);
    }
    *(undefined8 *)(param_1 + 0x30) = 0xf;
    *(undefined8 *)(param_1 + 0x28) = 0;
    *peVar1 = (exception)0x0;
    FUN_18001f540(peVar1,peVar2);
  }
  if (0xf < local_250) {
    operator_delete(local_268);
  }
  local_248 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  if (local_240 != local_228) {
    operator_delete(local_240);
  }
  return param_1;
}


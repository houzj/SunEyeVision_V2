
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 *
FUN_1801518b0(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  undefined1 auStack_88 [32];
  undefined8 *local_68;
  undefined8 local_60;
  undefined8 *local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_60 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  local_68 = param_1;
  local_58 = param_2;
  FUN_180148af0();
  *param_1 = spdlog::sinks::base_sink<std::mutex>::vftable;
  iVar1 = _Mtx_init(param_1 + 3,2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  *param_1 = spdlog::sinks::rotating_file_sink<std::mutex>::vftable;
  param_1[7] = 7;
  param_1[6] = 0;
  *(undefined2 *)(param_1 + 4) = 0;
  FUN_18003ee10(param_1 + 4,param_2);
  param_1[8] = param_3;
  param_1[9] = param_4;
  *(undefined4 *)(param_1 + 0xb) = 5;
  *(undefined4 *)((longlong)param_1 + 0x5c) = 10;
  param_1[0xc] = 0;
  param_1[0x10] = 7;
  param_1[0xf] = 0;
  *(undefined2 *)(param_1 + 0xd) = 0;
  uVar2 = FUN_1801502d0(local_50,param_1 + 4,0);
  FUN_180151370(param_1 + 0xb,uVar2,0);
  if (7 < local_38) {
    operator_delete(local_50[0]);
  }
  uVar2 = FUN_180149330(param_1 + 0xb);
  param_1[10] = uVar2;
  if (7 < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 7;
  param_2[2] = 0;
  *(undefined2 *)param_2 = 0;
  return param_1;
}


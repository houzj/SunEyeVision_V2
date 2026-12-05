
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180149330(longlong param_1)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  undefined1 auStack_f8 [32];
  undefined8 local_d8;
  undefined8 *local_d0;
  undefined1 local_c8 [32];
  undefined **local_a8 [3];
  undefined1 local_90 [16];
  undefined8 local_80;
  undefined8 local_78;
  undefined **local_70 [3];
  undefined1 local_58 [16];
  undefined8 local_48;
  undefined8 local_40;
  undefined1 local_38 [32];
  ulonglong local_18;
  
  local_d8 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  if (*(longlong *)(param_1 + 8) == 0) {
    uVar1 = FUN_180151220(local_38,param_1 + 0x10);
    puVar2 = (undefined8 *)FUN_180150750(local_c8,"Cannot use size() on closed file ",uVar1);
    local_d0 = puVar2;
    std::exception::exception((exception *)local_a8);
    local_a8[0] = spdlog::spdlog_ex::vftable;
    local_78 = 0xf;
    local_80 = 0;
    local_90[0] = 0;
    FUN_18001f540(local_90,puVar2);
    if (0xf < (ulonglong)puVar2[3]) {
      operator_delete((void *)*puVar2);
    }
    puVar2[3] = 0xf;
    puVar2[2] = 0;
    *(undefined1 *)puVar2 = 0;
    std::exception::exception((exception *)local_70,(exception *)local_a8);
    local_70[0] = spdlog::spdlog_ex::vftable;
    local_40 = 0xf;
    local_48 = 0;
    local_58[0] = 0;
    FUN_180006470(local_58,local_90,0,0xffffffffffffffff);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_70,(ThrowInfo *)&DAT_1802a03d8);
  }
  FUN_1801491b0();
  return;
}


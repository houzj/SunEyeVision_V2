
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180153ee0(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined1 auStack_f8 [32];
  undefined1 local_d8;
  undefined7 uStack_d7;
  undefined8 local_c8;
  ulonglong local_c0;
  longlong local_b8;
  longlong *local_b0;
  undefined1 *local_a8;
  longlong *local_a0;
  undefined8 local_98;
  undefined **local_90 [3];
  undefined1 local_78 [16];
  undefined8 local_68;
  undefined8 local_60;
  undefined **local_58 [3];
  undefined1 local_40 [16];
  undefined8 local_30;
  undefined8 local_28;
  ulonglong local_20;
  
  local_98 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  FUN_1801540a0(param_1 + 0x78,&local_b8);
  if (local_b8 != 0) {
    uVar4 = FUN_180154760(param_1 + 0x68,&local_a8);
    FUN_180153d90(local_b8,uVar4,param_2,*(undefined4 *)(param_1 + 0x88));
    if (local_a0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_a0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_a0)(local_a0);
        LOCK();
        piVar2 = (int *)((longlong)local_a0 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_a0 + 8))(local_a0);
        }
      }
    }
    plVar1 = local_b0;
    if (local_b0 != (longlong *)0x0) {
      LOCK();
      plVar3 = local_b0 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*local_b0)(local_b0);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_b0 + 8))();
        }
      }
    }
    return;
  }
  local_c0 = 0xf;
  local_c8 = 0;
  local_d8 = 0;
  FUN_180006300(&local_d8,"async log: thread pool doesn\'t exist anymore",0x2c);
  local_a8 = &local_d8;
  std::exception::exception((exception *)local_90);
  local_90[0] = spdlog::spdlog_ex::vftable;
  local_60 = 0xf;
  local_68 = 0;
  local_78[0] = 0;
  FUN_18001f540(local_78,&local_d8);
  if (0xf < local_c0) {
    operator_delete((void *)CONCAT71(uStack_d7,local_d8));
  }
  local_c0 = 0xf;
  local_c8 = 0;
  local_d8 = 0;
  std::exception::exception((exception *)local_58,(exception *)local_90);
  local_58[0] = spdlog::spdlog_ex::vftable;
  local_28 = 0xf;
  local_30 = 0;
  local_40[0] = 0;
  FUN_180006470(local_40,local_78,0,0xffffffffffffffff);
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_58,(ThrowInfo *)&DAT_1802a03d8);
}


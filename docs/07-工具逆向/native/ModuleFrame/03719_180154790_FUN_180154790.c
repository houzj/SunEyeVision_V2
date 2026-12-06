
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180154790(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined1 auStack_e8 [32];
  undefined1 local_c8;
  undefined7 uStack_c7;
  undefined8 local_b8;
  ulonglong local_b0;
  longlong local_a8;
  longlong *local_a0;
  undefined1 *local_98;
  longlong *local_90;
  undefined8 local_88;
  undefined **local_80 [3];
  undefined1 local_68 [16];
  undefined8 local_58;
  undefined8 local_50;
  undefined **local_48 [3];
  undefined1 local_30 [16];
  undefined8 local_20;
  undefined8 local_18;
  ulonglong local_10;
  
  local_88 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  FUN_1801540a0(param_1 + 0x78,&local_a8);
  if (local_a8 != 0) {
    uVar4 = FUN_180154760(param_1 + 0x68,&local_98);
    FUN_180154580(local_a8,uVar4,*(undefined4 *)(param_1 + 0x88));
    if (local_90 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_90 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_90)(local_90);
        LOCK();
        piVar2 = (int *)((longlong)local_90 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_90 + 8))(local_90);
        }
      }
    }
    plVar1 = local_a0;
    if (local_a0 != (longlong *)0x0) {
      LOCK();
      plVar3 = local_a0 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*local_a0)(local_a0);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_a0 + 8))();
        }
      }
    }
    return;
  }
  local_b0 = 0xf;
  local_b8 = 0;
  local_c8 = 0;
  FUN_180006300(&local_c8,"async flush: thread pool doesn\'t exist anymore",0x2e);
  local_98 = &local_c8;
  std::exception::exception((exception *)local_80);
  local_80[0] = spdlog::spdlog_ex::vftable;
  local_50 = 0xf;
  local_58 = 0;
  local_68[0] = 0;
  FUN_18001f540(local_68,&local_c8);
  if (0xf < local_b0) {
    operator_delete((void *)CONCAT71(uStack_c7,local_c8));
  }
  local_b0 = 0xf;
  local_b8 = 0;
  local_c8 = 0;
  std::exception::exception((exception *)local_48,(exception *)local_80);
  local_48[0] = spdlog::spdlog_ex::vftable;
  local_18 = 0xf;
  local_20 = 0;
  local_30[0] = 0;
  FUN_180006470(local_30,local_68,0,0xffffffffffffffff);
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_48,(ThrowInfo *)&DAT_1802a03d8);
}



/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001801549ea) */
/* WARNING: Removing unreachable block (ram,0x0001801549f0) */

undefined8 *
FUN_180154950(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
             undefined4 param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined1 auStack_108 [32];
  undefined4 local_e8;
  undefined4 local_d8;
  undefined8 local_d0;
  undefined8 uStack_c8;
  undefined8 local_c0;
  longlong lStack_b8;
  undefined8 *local_a8;
  undefined8 *puStack_a0;
  undefined1 local_98 [16];
  undefined8 local_88;
  undefined8 local_80;
  undefined8 *local_78;
  undefined8 *local_70;
  undefined8 *local_68;
  undefined8 local_60;
  undefined8 *local_58;
  ulonglong local_50;
  
  local_60 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  local_d8 = param_5;
  local_d0 = 0;
  uStack_c8 = 0;
  if (&local_d0 != param_3) {
    uStack_c8 = param_3[1];
    param_3[1] = 0;
    local_d0 = *param_3;
    *param_3 = 0;
  }
  lStack_b8 = param_4[1];
  local_c0 = *param_4;
  if (lStack_b8 != 0) {
    LOCK();
    *(int *)(lStack_b8 + 0xc) = *(int *)(lStack_b8 + 0xc) + 1;
    UNLOCK();
  }
  local_a8 = &local_d0;
  puStack_a0 = &local_c0;
  local_80 = 0xf;
  local_88 = 0;
  local_98[0] = 0;
  local_78 = param_3;
  local_70 = param_1;
  local_68 = param_4;
  local_58 = param_2;
  FUN_18001f540(local_98,param_2);
  local_e8 = local_d8;
  FUN_180153000(param_1,local_98,&local_a8,&local_c0);
  _eh_vector_destructor_iterator_(&local_d0,0x10,1,FUN_18001d910);
  *param_1 = spdlog::async_logger::vftable;
  if (0xf < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  plVar3 = (longlong *)param_3[1];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  plVar3 = (longlong *)param_4[1];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    piVar2 = (int *)((longlong)plVar3 + 0xc);
    *piVar2 = *piVar2 + -1;
    UNLOCK();
    if (*piVar2 == 0) {
      (**(code **)(*plVar3 + 8))();
    }
  }
  return param_1;
}


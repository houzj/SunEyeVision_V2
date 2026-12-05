
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018015306d) */
/* WARNING: Removing unreachable block (ram,0x000180153073) */

undefined8 *
FUN_180153000(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
             undefined4 param_5)

{
  int *piVar1;
  longlong *plVar2;
  undefined1 auStack_c8 [32];
  undefined8 *local_a8;
  undefined4 local_a0;
  undefined8 local_98;
  longlong lStack_90;
  undefined1 local_88 [16];
  undefined8 local_78;
  undefined8 local_70;
  undefined8 *local_68;
  undefined8 local_60;
  undefined8 *local_58;
  ulonglong local_50;
  
  local_60 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  lStack_90 = param_4[1];
  local_98 = *param_4;
  if (lStack_90 != 0) {
    LOCK();
    *(int *)(lStack_90 + 0xc) = *(int *)(lStack_90 + 0xc) + 1;
    UNLOCK();
  }
  local_70 = 0xf;
  local_78 = 0;
  local_88[0] = 0;
  local_68 = param_4;
  local_58 = param_2;
  FUN_18001f540(local_88,param_2);
  local_a0 = param_5;
  local_a8 = &local_98;
  FUN_180152ed0(param_1,local_88,*param_3,param_3[1]);
  *param_1 = spdlog::async_logger::vftable;
  if (0xf < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  plVar2 = (longlong *)param_4[1];
  if (plVar2 != (longlong *)0x0) {
    LOCK();
    piVar1 = (int *)((longlong)plVar2 + 0xc);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (*piVar1 == 0) {
      (**(code **)(*plVar2 + 8))();
    }
  }
  return param_1;
}



/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180154580(undefined8 param_1,undefined8 *param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined1 auStack_158 [32];
  undefined8 local_138;
  undefined4 local_128;
  undefined4 local_124;
  undefined8 local_120;
  undefined8 local_118;
  undefined **local_110;
  undefined1 *local_108;
  undefined8 local_100;
  undefined8 local_f8;
  undefined1 local_f0 [176];
  undefined8 local_40;
  undefined4 local_38;
  undefined8 local_30;
  undefined8 local_28;
  longlong *plStack_20;
  ulonglong local_18;
  
  local_138 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  local_128 = 1;
  local_124 = 6;
  local_120 = 0;
  local_118 = 0;
  local_100 = 0;
  local_110 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
  local_108 = local_f0;
  local_f8 = 0xb0;
  local_40 = 0;
  local_38 = 0;
  local_30 = 0;
  local_28 = 0;
  plStack_20 = (longlong *)0x0;
  if (&local_28 != param_2) {
    plStack_20 = (longlong *)param_2[1];
    param_2[1] = 0;
    local_28 = *param_2;
    *param_2 = 0;
  }
  FUN_1801543b0(0,&local_128);
  plVar3 = plStack_20;
  if (plStack_20 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_20 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_20)(plStack_20);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  local_110 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
  if (local_108 != local_f0) {
    operator_delete(local_108);
  }
  return;
}


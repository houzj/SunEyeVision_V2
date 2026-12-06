
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180151c80(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  void *pvVar5;
  undefined8 uVar6;
  void *pvVar7;
  longlong lVar8;
  ulonglong uVar9;
  undefined1 auStack_168 [32];
  longlong local_148;
  undefined8 local_140;
  undefined1 local_138 [24];
  undefined **local_120;
  undefined1 *local_118;
  undefined1 local_100 [208];
  longlong *local_30;
  ulonglong local_28;
  
  local_140 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_168;
  local_148 = param_1;
  for (uVar9 = 0;
      uVar9 < (ulonglong)(*(longlong *)(param_1 + 0x58) - *(longlong *)(param_1 + 0x50) >> 4);
      uVar9 = uVar9 + 1) {
    uVar6 = FUN_180151b10(local_138);
    FUN_180154100(param_1,uVar6);
    plVar4 = local_30;
    if (local_30 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_30 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_30)(local_30);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    local_120 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
    if (local_118 != local_100) {
      operator_delete(local_118);
    }
  }
  lVar3 = *(longlong *)(param_1 + 0x58);
  for (lVar8 = *(longlong *)(param_1 + 0x50); lVar8 != lVar3; lVar8 = lVar8 + 0x10) {
    FUN_180151be0(lVar8);
  }
  plVar4 = *(longlong **)(param_1 + 0x80);
  if (plVar4 != (longlong *)0x0) {
    (**(code **)(*plVar4 + 0x20))(plVar4,plVar4 != (longlong *)(param_1 + 0x68));
    *(undefined8 *)(param_1 + 0x80) = 0;
  }
  plVar4 = *(longlong **)(param_1 + 0x80);
  if (plVar4 != (longlong *)0x0) {
    (**(code **)(*plVar4 + 0x20))(plVar4,plVar4 != (longlong *)(param_1 + 0x68));
    *(undefined8 *)(param_1 + 0x80) = 0;
  }
  pvVar5 = *(void **)(param_1 + 0x50);
  if (pvVar5 != (void *)0x0) {
    for (pvVar7 = pvVar5; pvVar7 != *(void **)(param_1 + 0x58);
        pvVar7 = (void *)((longlong)pvVar7 + 0x10)) {
      if (*(int *)((longlong)pvVar7 + 8) != 0) {
                    /* WARNING: Subroutine does not return */
        terminate();
      }
    }
    operator_delete(pvVar5);
    *(undefined8 *)(param_1 + 0x50) = 0;
    *(undefined8 *)(param_1 + 0x58) = 0;
    *(undefined8 *)(param_1 + 0x60) = 0;
  }
  if (*(longlong *)(param_1 + 0x30) != 0) {
    FUN_180152030();
    operator_delete(*(void **)(param_1 + 0x30));
    *(undefined8 *)(param_1 + 0x30) = 0;
    *(undefined8 *)(param_1 + 0x38) = 0;
    *(undefined8 *)(param_1 + 0x40) = 0;
  }
  _Cnd_destroy(param_1 + 0x10);
  _Cnd_destroy(param_1 + 8);
  _Mtx_destroy(param_1);
  return;
}


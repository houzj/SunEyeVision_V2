
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180641be0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  code *pcVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong lVar7;
  ulonglong uVar8;
  undefined1 auStack_168 [32];
  longlong lStack_148;
  undefined8 uStack_140;
  undefined1 auStack_138 [24];
  undefined *puStack_120;
  undefined1 *puStack_118;
  undefined1 auStack_100 [208];
  longlong *plStack_30;
  ulonglong uStack_28;
  
  uStack_140 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_168;
  lStack_148 = param_1;
  for (uVar8 = 0;
      uVar8 < (ulonglong)(*(longlong *)(param_1 + 0x58) - *(longlong *)(param_1 + 0x50) >> 4);
      uVar8 = uVar8 + 1) {
    uVar5 = FUN_180641850(auStack_138);
    FUN_180645860(param_1,uVar5);
    plVar3 = plStack_30;
    if (plStack_30 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_30 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_30)(plStack_30);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
    puStack_120 = &UNK_1807e43e8;
    if (puStack_118 != auStack_100) {
      __3_YAXPEAX_Z();
    }
  }
  lVar6 = *(longlong *)(param_1 + 0x58);
  for (lVar7 = *(longlong *)(param_1 + 0x50); lVar7 != lVar6; lVar7 = lVar7 + 0x10) {
    FUN_18063cbf0(lVar7);
  }
  plVar3 = *(longlong **)(param_1 + 0x80);
  if (plVar3 != (longlong *)0x0) {
    (**(code **)(*plVar3 + 0x20))(plVar3,plVar3 != (longlong *)(param_1 + 0x68));
    *(undefined8 *)(param_1 + 0x80) = 0;
  }
  plVar3 = *(longlong **)(param_1 + 0x80);
  if (plVar3 != (longlong *)0x0) {
    (**(code **)(*plVar3 + 0x20))(plVar3,plVar3 != (longlong *)(param_1 + 0x68));
    *(undefined8 *)(param_1 + 0x80) = 0;
  }
  lVar7 = *(longlong *)(param_1 + 0x50);
  if (lVar7 != 0) {
    for (lVar6 = lVar7; lVar6 != *(longlong *)(param_1 + 0x58); lVar6 = lVar6 + 0x10) {
      if (*(int *)(lVar6 + 8) != 0) {
        _terminate__YAXXZ();
        pcVar4 = (code *)swi(3);
        (*pcVar4)();
        return;
      }
    }
    __3_YAXPEAX_Z(lVar7);
    *(undefined8 *)(param_1 + 0x50) = 0;
    *(undefined8 *)(param_1 + 0x58) = 0;
    *(undefined8 *)(param_1 + 0x60) = 0;
  }
  if (*(longlong *)(param_1 + 0x30) != 0) {
    FUN_1806465c0();
    __3_YAXPEAX_Z(*(undefined8 *)(param_1 + 0x30));
    *(undefined8 *)(param_1 + 0x30) = 0;
    *(undefined8 *)(param_1 + 0x38) = 0;
    *(undefined8 *)(param_1 + 0x40) = 0;
  }
  _Cnd_destroy(param_1 + 0x10);
  _Cnd_destroy(param_1 + 8);
  _Mtx_destroy(param_1);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_168);
  return;
}


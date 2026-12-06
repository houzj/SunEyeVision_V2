
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180641f10(undefined8 param_1,undefined8 *param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined1 auStack_158 [32];
  undefined8 uStack_138;
  undefined4 uStack_128;
  undefined4 uStack_124;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined *puStack_110;
  undefined1 *puStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined1 auStack_f0 [176];
  undefined8 uStack_40;
  undefined4 uStack_38;
  undefined8 uStack_30;
  undefined8 uStack_28;
  longlong *plStack_20;
  ulonglong uStack_18;
  
  uStack_138 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  uStack_128 = 1;
  uStack_124 = 6;
  uStack_120 = 0;
  uStack_118 = 0;
  uStack_100 = 0;
  puStack_110 = &UNK_1807e43e8;
  puStack_108 = auStack_f0;
  uStack_f8 = 0xb0;
  uStack_40 = 0;
  uStack_38 = 0;
  uStack_30 = 0;
  uStack_28 = 0;
  plStack_20 = (longlong *)0x0;
  if (&uStack_28 != param_2) {
    plStack_20 = (longlong *)param_2[1];
    param_2[1] = 0;
    uStack_28 = *param_2;
    *param_2 = 0;
  }
  FUN_180642030(0,&uStack_128);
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
  puStack_110 = &UNK_1807e43e8;
  if (puStack_108 != auStack_f0) {
    __3_YAXPEAX_Z();
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_158);
  return;
}


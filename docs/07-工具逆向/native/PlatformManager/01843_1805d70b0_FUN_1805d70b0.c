
void FUN_1805d70b0(longlong param_1,undefined8 *param_2)

{
  int *piVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong *plStack_40;
  longlong lStack_38;
  undefined8 *puStack_30;
  undefined8 uStack_28;
  
  uStack_28 = 0;
  puStack_30 = (undefined8 *)FUN_18058c5d0(param_1,0,0);
  FUN_180699da0(param_1 + 0x7d490,&puStack_30);
  FUN_18059fa80(param_2);
  plStack_40 = (longlong *)0x0;
  lStack_38 = 0;
  plVar3 = (longlong *)FUN_1805a1950(&plStack_40,0,0);
  puVar6 = puStack_30;
  plStack_40 = plVar3;
  for (puVar5 = (undefined8 *)*puStack_30; puVar5 != puVar6; puVar5 = (undefined8 *)*puVar5) {
    if (puVar5[2] != 0) {
      plVar4 = (longlong *)*plVar3;
      *plVar3 = (longlong)plVar3;
      plStack_40[1] = (longlong)plStack_40;
      lStack_38 = 0;
      if (plVar4 != plStack_40) {
        do {
          plVar3 = (longlong *)*plVar4;
          if (0xf < (ulonglong)plVar4[5]) {
            __3_YAXPEAX_Z(plVar4[2]);
          }
          plVar4[5] = 0xf;
          plVar4[4] = 0;
          *(undefined1 *)(plVar4 + 2) = 0;
          __3_YAXPEAX_Z(plVar4);
          plVar4 = plVar3;
        } while (plVar3 != plStack_40);
      }
      (**(code **)(*(longlong *)puVar5[2] + 0xa8))((longlong *)puVar5[2],&plStack_40);
      plVar3 = plStack_40;
      if (lStack_38 != 0) {
        FUN_1805a2a90(param_2,*param_2,*plStack_40);
        plVar3 = plStack_40;
      }
    }
  }
  plVar4 = (longlong *)*plVar3;
  *plVar3 = (longlong)plVar3;
  plStack_40[1] = (longlong)plStack_40;
  lStack_38 = 0;
  if (plVar4 != plStack_40) {
    do {
      plVar3 = (longlong *)*plVar4;
      if (0xf < (ulonglong)plVar4[5]) {
        __3_YAXPEAX_Z(plVar4[2]);
      }
      plVar4[5] = 0xf;
      plVar4[4] = 0;
      *(undefined1 *)(plVar4 + 2) = 0;
      __3_YAXPEAX_Z(plVar4);
      plVar4 = plVar3;
    } while (plVar3 != plStack_40);
  }
  __3_YAXPEAX_Z();
  puVar5 = (undefined8 *)*puVar6;
  *puVar6 = puVar6;
  puVar6[1] = puVar6;
  if (puVar5 != puVar6) {
    do {
      puVar2 = (undefined8 *)*puVar5;
      plVar3 = (longlong *)puVar5[3];
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar3 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        puVar6 = puStack_30;
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          puVar6 = puStack_30;
          if (*piVar1 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
            puVar6 = puStack_30;
          }
        }
      }
      __3_YAXPEAX_Z(puVar5);
      puVar5 = puVar2;
    } while (puVar2 != puVar6);
  }
  __3_YAXPEAX_Z(puVar6);
  return;
}



undefined4
FUN_1806246b0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
             longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined4 uVar11;
  longlong lVar12;
  longlong lStack_30;
  longlong *plStack_28;
  
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    FUN_18057a4b0(uVar9,2,&UNK_1807e0aa0,&UNK_1807e0978,0x1295);
  }
  uVar11 = 0;
  lVar3 = *param_2;
  lVar12 = -1;
  if ((param_2[1] - lVar3 & 0xffffffffffffffe0U) == 0x60) {
    puVar10 = (undefined8 *)(lVar3 + 0x20);
    if (0xf < *(ulonglong *)(lVar3 + 0x38)) {
      puVar10 = (undefined8 *)*puVar10;
    }
    uVar7 = atoi(puVar10);
    puVar10 = (undefined8 *)(*param_2 + 0x40);
    if (0xf < *(ulonglong *)(*param_2 + 0x58)) {
      puVar10 = (undefined8 *)*puVar10;
    }
    uVar8 = atoi(puVar10);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805dd580(0x180879580,&lStack_30,uVar7);
    if (lStack_30 != 0) {
      (**(code **)(*(longlong *)(lStack_30 + 0x218) + 0x20))((longlong *)(lStack_30 + 0x218),uVar8);
      plVar5 = plStack_28;
      lVar12 = -1;
      if (plStack_28 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_28 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_28)(plStack_28);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_28 + 8))();
          }
        }
      }
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x0001806248d7;
    }
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,4,&UNK_1807dae48,&UNK_1807e0978,0x12a2,uVar7);
    }
    plVar5 = plStack_28;
    uVar11 = 0xe0000316;
    if (plStack_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_28 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_28)(plStack_28);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_28 + 8))();
        }
      }
    }
  }
  else {
    uVar11 = 0xe0000109;
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      lVar3 = param_2[1];
      lVar4 = *param_2;
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,4,&UNK_1807deda0,&UNK_1807e0978,0x129a,3,lVar3 - lVar4 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,uVar11);
code_r0x0001806248d7:
  do {
    lVar12 = lVar12 + 1;
  } while (*(char *)(param_3 + lVar12) != '\0');
  *param_5 = lVar12;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    FUN_18057a4b0(uVar9,2,&UNK_1807e0a70,&UNK_1807e0978,0x12aa);
  }
  return uVar11;
}


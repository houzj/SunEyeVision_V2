
undefined4
FUN_18061afb0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
             longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  undefined4 uVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined4 uVar10;
  longlong lVar11;
  longlong lStack_30;
  longlong *plStack_28;
  
  cVar6 = FUN_18057a5b0(1);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    FUN_18057a4b0(uVar8,1,&UNK_1807df258,&UNK_1807df288,0xb20);
  }
  uVar10 = 0;
  lVar3 = *param_2;
  lVar11 = -1;
  if ((param_2[1] - lVar3 & 0xffffffffffffffe0U) == 0x40) {
    puVar9 = (undefined8 *)(lVar3 + 0x20);
    if (0xf < *(ulonglong *)(lVar3 + 0x38)) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar7 = atoi(puVar9);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805dd580(0x180879580,&lStack_30,uVar7);
    if (lStack_30 != 0) {
      uVar7 = (**(code **)(*(longlong *)(lStack_30 + 0x218) + 0x38))();
      _snprintf(param_3,param_4 + -1,&UNK_1807d7d24,uVar7);
      plVar5 = plStack_28;
      uVar7 = 0;
      if (plStack_28 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_28 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        uVar7 = uVar10;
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
      goto code_r0x00018061b1c0;
    }
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807df210,&UNK_1807df288,0xb2a,uVar7);
    }
    plVar5 = plStack_28;
    uVar7 = 0xe0000316;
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
    uVar7 = 0xe0000109;
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      lVar3 = param_2[1];
      lVar4 = *param_2;
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807deda0,&UNK_1807df288,0xb25,2,lVar3 - lVar4 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,uVar7);
code_r0x00018061b1c0:
  do {
    lVar11 = lVar11 + 1;
  } while (*(char *)(param_3 + lVar11) != '\0');
  *param_5 = lVar11;
  return uVar7;
}


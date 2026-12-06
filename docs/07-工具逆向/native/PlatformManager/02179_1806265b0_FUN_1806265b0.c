
undefined4 FUN_1806265b0(undefined8 param_1,longlong *param_2,undefined8 param_3,longlong param_4)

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
  undefined8 in_stack_ffffffffffffffd0;
  undefined8 uVar12;
  longlong lStack_20;
  longlong *plStack_18;
  
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffffd0 >> 0x20);
  uVar12 = 0xfffffffffffffffe;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    FUN_18057a4b0(uVar9,2,&UNK_1807e0f18,&UNK_1807e0f50,0x1411);
  }
  uVar11 = 0;
  lVar3 = *param_2;
  if ((param_2[1] - lVar3 & 0xffffffffffffffe0U) == 0x40) {
    puVar10 = (undefined8 *)(lVar3 + 0x20);
    if (0xf < *(ulonglong *)(lVar3 + 0x38)) {
      puVar10 = (undefined8 *)*puVar10;
    }
    uVar7 = atoi(puVar10);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805dd580(0x180879580,&lStack_20,uVar7);
    if (lStack_20 != 0) {
      uVar8 = (**(code **)(*(longlong *)(lStack_20 + 0x218) + 0x28))();
      _snprintf(param_3,param_4 + -1,&UNK_1807e08a0,uVar8);
      plVar5 = plStack_18;
      uVar8 = 0;
      if (plStack_18 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_18 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        uVar8 = uVar11;
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_18)(plStack_18);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_18 + 8))();
          }
        }
      }
      goto code_r0x0001806267ac;
    }
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar12 = FUN_18057a310();
      FUN_18057a4b0(uVar12,4,&UNK_1807dae48,&UNK_1807e0f50,0x1422,CONCAT44(uVar8,uVar7));
    }
    plVar5 = plStack_18;
    uVar8 = 0xe0000316;
    if (plStack_18 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_18 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_18)(plStack_18);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_18 + 8))();
        }
      }
    }
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      lVar3 = param_2[1];
      lVar4 = *param_2;
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,4,&UNK_1807e0ed0,&UNK_1807e0f50,0x1418,lVar3 - lVar4 >> 5,uVar12);
    }
    uVar8 = 0xe0000109;
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,uVar8);
code_r0x0001806267ac:
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar12 = FUN_18057a310();
    FUN_18057a4b0(uVar12,2,&UNK_1807e0e90,&UNK_1807e0f50,0x1430);
  }
  return uVar8;
}


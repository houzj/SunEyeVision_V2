
void FUN_180698490(longlong param_1,int param_2)

{
  longlong lVar1;
  longlong *plVar2;
  int *piVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  char cVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 **ppuVar11;
  undefined8 *apuStackX_8 [2];
  undefined8 *puStackX_18;
  longlong lStackX_20;
  undefined8 uVar12;
  undefined1 auStack_40 [16];
  longlong *plStack_30;
  
  uVar12 = 0xfffffffffffffffe;
  cVar7 = FUN_18057a5b0(2);
  if (cVar7 != '\0') {
    uVar8 = FUN_18057a310();
    FUN_18057a4b0(uVar8,2,&UNK_1807e9b80,&UNK_1807e9ba0,0x131,param_2,uVar12);
  }
  lVar1 = param_1 + 8;
  lStackX_20 = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  puVar4 = *(undefined8 **)(param_1 + 0x30);
  cVar7 = *(char *)((longlong)puVar4[1] + 0x19);
  puVar5 = puVar4;
  puVar10 = (undefined8 *)puVar4[1];
  while (cVar7 == '\0') {
    if (*(int *)(puVar10 + 4) < param_2) {
      puVar9 = (undefined8 *)puVar10[2];
      puVar10 = puVar5;
    }
    else {
      puVar9 = (undefined8 *)*puVar10;
    }
    puVar5 = puVar10;
    puVar10 = puVar9;
    cVar7 = *(char *)((longlong)puVar9 + 0x19);
  }
  if ((puVar5 == puVar4) || (param_2 < *(int *)(puVar5 + 4))) {
    puStackX_18 = puVar4;
    ppuVar11 = &puStackX_18;
  }
  else {
    apuStackX_8[0] = puVar5;
    ppuVar11 = apuStackX_8;
  }
  puVar5 = *ppuVar11;
  if (puVar5 != puVar4) {
    (**(code **)(*(longlong *)puVar5[5] + 0x48))();
    plVar6 = (longlong *)puVar5[6];
    puVar5[6] = 0;
    puVar5[5] = 0;
    plStack_30 = plVar6;
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar2 = plVar6 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar3 = (int *)((longlong)plVar6 + 0xc);
        *piVar3 = *piVar3 + -1;
        UNLOCK();
        if (*piVar3 == 0) {
          (**(code **)(*plStack_30 + 8))();
        }
      }
    }
    FUN_1805a01a0((longlong *)(param_1 + 0x30),auStack_40,puVar5);
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}


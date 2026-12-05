
int FUN_18062dfa0(longlong param_1,undefined4 param_2,undefined1 param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puStack_30;
  undefined8 uStack_28;
  longlong lStack_20;
  longlong *plStack_18;
  
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    FUN_18057a4b0(uVar8,2,&UNK_1807e26c0,&UNK_1807e26e8,0x19bb);
  }
  *(undefined4 *)(param_1 + 0x7fc38) = 3;
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805d6520(0x180879580,&lStack_20,param_2);
  if (lStack_20 == 0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e26e8,0x19bf,&UNK_1807e26a0);
    }
    iVar7 = -0x1ffffcfe;
  }
  else {
    *(undefined1 *)(lStack_20 + 0x1d0) = param_3;
    uStack_28 = 0;
    puStack_30 = (undefined8 *)FUN_1805a18b0();
    FUN_18062d830();
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar7 = FUN_1805f19f0(0x180879580,0,&puStack_30);
    if (iVar7 == 0) {
      iVar7 = 0;
    }
    else {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18057a310();
        FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e26e8,0x19c6,&UNK_1807e25e8);
      }
    }
    puVar4 = puStack_30;
    puVar3 = (undefined8 *)*puStack_30;
    *puStack_30 = puStack_30;
    puStack_30[1] = puStack_30;
    while (puVar3 != puVar4) {
      puVar3 = (undefined8 *)*puVar3;
      __3_YAXPEAX_Z();
    }
    __3_YAXPEAX_Z(puVar4);
  }
  plVar5 = plStack_18;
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
  return iVar7;
}


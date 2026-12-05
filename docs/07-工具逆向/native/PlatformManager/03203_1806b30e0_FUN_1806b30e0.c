
undefined8 FUN_1806b30e0(ulonglong param_1,longlong *param_2,longlong *param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 *puVar5;
  char cVar6;
  longlong lVar7;
  undefined8 uVar8;
  ulonglong uStackX_8;
  longlong lStackX_10;
  longlong *plStackX_18;
  undefined1 auStack_30 [24];
  
  plStackX_18 = param_3;
  if ((*param_2 == 0) || (plVar3 = (longlong *)*param_3, plVar3 == (longlong *)0x0)) {
    uStackX_8 = param_1;
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807ed2c0,&UNK_1807ed2e0,0x263);
    }
    plVar3 = (longlong *)param_3[1];
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
  }
  else {
    uStackX_8 = param_1 & 0xffffffffffffff00;
    lVar7 = (**(code **)(*plVar3 + 0x30))(plVar3,&uStackX_8);
    lStackX_10 = lVar7;
    if (lVar7 != 0) {
      lVar4 = *param_2;
      puVar5 = *(undefined8 **)(lVar4 + 0x20);
      if (puVar5 != (undefined8 *)0x0) {
        (**(code **)*puVar5)(puVar5,1);
      }
      *(longlong *)(lVar4 + 0x20) = lVar7;
      *(uint *)(lVar4 + 0x10) = *(uint *)(lVar4 + 0x10) | 4;
      if ((char)uStackX_8 != '\0') {
        FUN_180660330(param_4,auStack_30);
      }
      FUN_1805819f0(param_3);
      return 0;
    }
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807e63b0,&UNK_1807ed2e0,0x26a);
    }
    FUN_1805819f0(param_3);
  }
  return 0xe0000003;
}


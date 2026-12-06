
undefined8
FUN_180057f30(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined8 uVar9;
  longlong *local_20;
  undefined8 local_18;
  
  uVar9 = 0;
  local_18 = 0;
  local_20 = (longlong *)FUN_18001f150(param_1,0,0,param_4,0xfffffffffffffffe);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  iVar6 = FUN_180115740(&DAT_1802b2890,&local_20);
  plVar8 = local_20;
  if (iVar6 == 0) {
    for (plVar7 = (longlong *)*local_20; plVar7 != plVar8; plVar7 = (longlong *)*plVar7) {
      cVar5 = FUN_1800dd590(plVar7[2]);
      if (cVar5 != '\0') {
        uVar9 = 1;
        break;
      }
    }
  }
  plVar7 = (longlong *)*plVar8;
  *plVar8 = (longlong)plVar8;
  plVar8[1] = (longlong)plVar8;
  if (plVar7 != plVar8) {
    do {
      plVar3 = (longlong *)*plVar7;
      plVar4 = (longlong *)plVar7[3];
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        plVar8 = local_20;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          plVar8 = local_20;
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
            plVar8 = local_20;
          }
        }
      }
      operator_delete(plVar7);
      plVar7 = plVar3;
    } while (plVar3 != plVar8);
  }
  operator_delete(plVar8);
  return uVar9;
}


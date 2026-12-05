
int FUN_1806b1cf0(undefined8 param_1,undefined4 param_2,ulonglong param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  ulonglong auStackX_18 [2];
  longlong *plStack_28;
  longlong *plStack_20;
  
  auStackX_18[0] = param_3;
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,2,&UNK_1807ed138,&UNK_1807ecf08,0x13d,param_2);
  }
  auStackX_18[0] = auStackX_18[0] & 0xffffffffffffff00;
  puVar7 = (undefined8 *)0x0;
  plStack_28 = (longlong *)0x0;
  plStack_20 = (longlong *)0x0;
  iVar5 = FUN_1806b0ec0(0,param_2,&plStack_28);
  if (iVar5 == 0) {
    puVar7 = (undefined8 *)(**(code **)(*plStack_28 + 0x30))(plStack_28,auStackX_18);
    if (puVar7 == (undefined8 *)0x0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807ed118,&UNK_1807ecf08,0x14e);
      }
      iVar5 = -0x1fffffff;
    }
    else {
      cVar4 = FUN_1806f6200(puVar7,param_4);
      if (cVar4 == '\0') {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar6 = FUN_18057a310();
          FUN_18057a4b0(uVar6,4,&UNK_1807e63c8,&UNK_1807ecf08,0x157);
        }
        plVar3 = plStack_20;
        iVar5 = -0x1fffff01;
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
              (**(code **)(*plStack_20 + 8))();
            }
          }
        }
        goto code_r0x0001806b1efc;
      }
    }
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807d1428,&UNK_1807ecf08,0x147);
    }
  }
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
        (**(code **)(*plStack_20 + 8))();
      }
    }
  }
code_r0x0001806b1efc:
  if (((char)auStackX_18[0] != '\0') && (puVar7 != (undefined8 *)0x0)) {
    (**(code **)*puVar7)(puVar7,1);
  }
  return iVar5;
}


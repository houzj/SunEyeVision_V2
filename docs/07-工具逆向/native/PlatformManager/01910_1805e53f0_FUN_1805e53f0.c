
int FUN_1805e53f0(longlong param_1,int param_2)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined8 *puVar8;
  undefined8 *puStack_40;
  undefined8 uStack_38;
  undefined1 auStack_30 [8];
  longlong *plStack_28;
  
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807d8de8,&UNK_1807d8e08,0x155a,param_2);
  }
  if (param_2 - 20000U < 1000) {
    iVar4 = FUN_1805e4ee0();
  }
  else {
    iVar4 = FUN_1805df790(param_1,param_2);
  }
  if (iVar4 == 0) {
    if ((3999 < param_2 - 0x18a88U) && (9999 < param_2 - 110000U)) {
      uStack_38 = 0;
      puVar6 = (undefined8 *)FUN_1805a18b0();
      puStack_40 = puVar6;
      lVar7 = FUN_1805a2b50();
      uStack_38 = 1;
      puVar6[1] = lVar7;
      **(longlong **)(lVar7 + 8) = lVar7;
      FUN_1805f49e0(param_1,param_2,&puStack_40);
      puVar8 = (undefined8 *)*puVar6;
      *puVar6 = puVar6;
      puVar6[1] = puVar6;
      while (puVar8 != puVar6) {
        puVar8 = (undefined8 *)*puVar8;
        __3_YAXPEAX_Z();
      }
      __3_YAXPEAX_Z(puVar6);
    }
    cVar3 = FUN_18057a5b0(2);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,2,&UNK_1807d8d88,&UNK_1807d8e08,0x1573,param_2,0);
    }
    if ((param_2 - 0x18a88U < 4000) || (param_2 - 110000U < 10000)) {
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      puVar8 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_30);
      lVar7 = (**(code **)(*(longlong *)*puVar8 + 0x60))();
      if (plStack_28 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_28 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_28)(plStack_28);
          LOCK();
          piVar2 = (int *)((longlong)plStack_28 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_28 + 8))(plStack_28);
          }
        }
      }
    }
    else {
      lVar7 = param_1 + 0x7d490;
    }
    if (lVar7 == 0) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807d8e88,&UNK_1807d8e08,0x1581);
      }
      iVar4 = -0x1ffffcfe;
    }
    else {
      FUN_1805d5b20(param_1,param_2,lVar7);
      FUN_180698490(lVar7,param_2);
      iVar4 = 0;
    }
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807d8db8,&UNK_1807d8e08,0x1568,param_2,iVar4);
    }
  }
  return iVar4;
}


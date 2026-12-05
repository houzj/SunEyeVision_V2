
int FUN_1805ec5a0(longlong param_1,int param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  int aiStackX_10 [2];
  int *piStackX_18;
  undefined8 *puStackX_20;
  undefined8 in_stack_ffffffffffffff88;
  undefined4 uVar13;
  undefined8 *puStack_50;
  undefined8 uStack_48;
  undefined1 auStack_40 [8];
  longlong *plStack_38;
  
  uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffff88 >> 0x20);
  aiStackX_10[0] = param_2;
  if (param_3[1] == 0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807da5d8,&UNK_1807da4a0,CONCAT44(uVar13,0x1c5e),aiStackX_10[0]);
    }
    iVar6 = -0x1fffffff;
  }
  else {
    puStack_50 = (undefined8 *)0x0;
    uStack_48 = 0;
    puStack_50 = (undefined8 *)FUN_1805a1d40();
    cVar5 = *(char *)((longlong)puStack_50[1] + 0x19);
    puVar9 = (undefined8 *)puStack_50[1];
    puVar12 = puStack_50;
    while (puVar11 = puVar9, cVar5 == '\0') {
      if (*(int *)(puVar11 + 4) < aiStackX_10[0]) {
        puVar9 = (undefined8 *)puVar11[2];
        puVar11 = puVar12;
      }
      else {
        puVar9 = (undefined8 *)*puVar11;
      }
      cVar5 = *(char *)((longlong)puVar9 + 0x19);
      puVar12 = puVar11;
    }
    if ((puVar12 == puStack_50) || (aiStackX_10[0] < *(int *)(puVar12 + 4))) {
      piStackX_18 = aiStackX_10;
      lVar8 = FUN_1805a33a0(&puStack_50,aiStackX_10[0],&piStackX_18);
      FUN_1805a3420(&puStack_50,&puStackX_20,puVar12,lVar8 + 0x20,lVar8);
      uVar13 = (undefined4)((ulonglong)lVar8 >> 0x20);
      puVar12 = puStackX_20;
    }
    if (puVar12 + 5 != param_3) {
      FUN_1805a2030(puVar12 + 5,*(undefined8 *)*param_3,(undefined8 *)*param_3);
    }
    iVar6 = FUN_1805ec1b0(param_1,&puStack_50);
    if (iVar6 == 0) {
      if ((aiStackX_10[0] - 0x18a88U < 4000) || (aiStackX_10[0] - 110000U < 10000)) {
        uVar7 = FUN_1805a7250();
        puVar9 = (undefined8 *)FUN_1805a8080(uVar7,auStack_40);
        uVar7 = (**(code **)(*(longlong *)*puVar9 + 0x60))();
        iVar6 = FUN_180698770(uVar7,&puStack_50);
        if (plStack_38 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_38 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_38)(plStack_38);
            LOCK();
            piVar2 = (int *)((longlong)plStack_38 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_38 + 8))(plStack_38);
            }
          }
        }
      }
      else {
        iVar6 = FUN_180698770(param_1 + 0x7d490,&puStack_50);
      }
    }
    else {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        FUN_18057a4b0(uVar7,4,&UNK_1807da598,&UNK_1807da4a0,CONCAT44(uVar13,0x1c68),aiStackX_10[0],
                      iVar6);
      }
    }
    cVar5 = *(char *)((longlong)puStack_50[1] + 0x19);
    plVar1 = (longlong *)puStack_50[1];
    while (cVar5 == '\0') {
      FUN_1805a1ad0(&puStack_50,plVar1[2]);
      plVar3 = (longlong *)*plVar1;
      plVar4 = (longlong *)plVar1[5];
      plVar10 = (longlong *)*plVar4;
      *plVar4 = (longlong)plVar4;
      *(longlong *)(plVar1[5] + 8) = plVar1[5];
      plVar1[6] = 0;
      if (plVar10 != (longlong *)plVar1[5]) {
        do {
          plVar10 = (longlong *)*plVar10;
          __3_YAXPEAX_Z();
        } while (plVar10 != (longlong *)plVar1[5]);
      }
      __3_YAXPEAX_Z(plVar1[5]);
      __3_YAXPEAX_Z(plVar1);
      plVar1 = plVar3;
      cVar5 = *(char *)((longlong)plVar3 + 0x19);
    }
    puStack_50[1] = puStack_50;
    *puStack_50 = puStack_50;
    puStack_50[2] = puStack_50;
    uStack_48 = 0;
    __3_YAXPEAX_Z(puStack_50);
  }
  return iVar6;
}


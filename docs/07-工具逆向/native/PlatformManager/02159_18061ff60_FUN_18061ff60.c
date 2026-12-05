
int FUN_18061ff60(undefined8 param_1,longlong param_2,int param_3,longlong *param_4,longlong param_5
                 ,longlong param_6,longlong *param_7)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong lVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined1 auStack_20 [8];
  longlong *plStack_18;
  
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807e0020,&UNK_1807e0058,0x101f);
  }
  puVar8 = (undefined8 *)*param_4;
  puVar9 = puVar8;
  if (0xf < (ulonglong)puVar8[3]) {
    puVar9 = (undefined8 *)*puVar8;
  }
  lVar10 = -1;
  lVar6 = -1;
  do {
    lVar6 = lVar6 + 1;
  } while (*(char *)((longlong)puVar9 + lVar6) != '\0');
  if (0xf < (ulonglong)puVar8[3]) {
    puVar8 = (undefined8 *)*puVar8;
  }
  lVar7 = -1;
  do {
    lVar7 = lVar7 + 1;
  } while (*(char *)((longlong)puVar8 + lVar7) != '\0');
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar8 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_20);
  iVar4 = (**(code **)(*(longlong *)*puVar8 + 0x28))
                    ((longlong *)*puVar8,param_2 + lVar6 + 1,(param_3 - (int)lVar7) + -1);
  if (plStack_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_18)(plStack_18);
      LOCK();
      piVar2 = (int *)((longlong)plStack_18 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_18 + 8))(plStack_18);
      }
    }
  }
  if (iVar4 == 0) {
    _snprintf(param_5,param_6 + -1,&UNK_1807d7774);
  }
  else {
    _snprintf(param_5,param_6 + -1,&UNK_1807d7c04,iVar4);
  }
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_5 + lVar10) != '\0');
  *param_7 = lVar10;
  cVar3 = FUN_18057a5b0(0);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,0,&UNK_1807dfff0,&UNK_1807e0058,0x1028);
  }
  return iVar4;
}


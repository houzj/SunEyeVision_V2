
int FUN_18062a8f0(undefined8 param_1,longlong param_2,int param_3,longlong *param_4,longlong param_5
                 ,longlong param_6,longlong *param_7)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  int iVar9;
  undefined8 *puVar10;
  longlong lVar11;
  longlong lVar12;
  undefined1 auStack_50 [8];
  longlong *plStack_48;
  undefined1 auStack_40 [8];
  longlong *plStack_38;
  undefined8 *puStack_30;
  undefined8 *puStack_28;
  undefined8 uStack_20;
  
  cVar4 = FUN_18057a5b0(0);
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,0,&UNK_1807e1d70,&UNK_1807e1c30,0x170d);
  }
  lVar12 = param_2 + 1 + *(longlong *)(*param_4 + 0x10);
  iVar9 = (param_3 - (int)*(longlong *)(*param_4 + 0x10)) + -1;
  puStack_30 = (undefined8 *)0x0;
  puStack_28 = (undefined8 *)0x0;
  uStack_20 = 0;
  iVar5 = FUN_18058ce70(lVar12,iVar9,&UNK_1807cc60c,&puStack_30);
  puVar10 = puStack_28;
  puVar3 = puStack_30;
  lVar11 = -1;
  if ((iVar5 == 0) && (6 < (ulonglong)((longlong)puStack_28 - (longlong)puStack_30 >> 5))) {
    puVar8 = puStack_30;
    if (0xf < (ulonglong)puStack_30[3]) {
      puVar8 = (undefined8 *)*puStack_30;
    }
    iVar5 = atoi(puVar8);
    puVar8 = puVar3;
    if (iVar5 - 0x18a88U < 4000) {
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      puVar7 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_50);
      iVar5 = (**(code **)(*(longlong *)*puVar7 + 0x20))((longlong *)*puVar7,lVar12,iVar9);
      if (plStack_48 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_48 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar3 = puStack_30;
        puVar8 = puStack_30;
        puVar10 = puStack_28;
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_48)(plStack_48);
code_r0x00018062aa92:
          LOCK();
          piVar2 = (int *)((longlong)plStack_48 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar3 = puStack_30;
          puVar8 = puStack_30;
          puVar10 = puStack_28;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_48 + 8))(plStack_48);
            puVar3 = puStack_30;
            puVar8 = puStack_30;
            puVar10 = puStack_28;
          }
        }
      }
    }
    else {
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      puVar7 = (undefined8 *)FUN_1805a8040(0x180879460,auStack_40);
      iVar5 = (**(code **)(*(longlong *)*puVar7 + 0x20))((longlong *)*puVar7,lVar12,iVar9);
      if (plStack_38 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_38 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar3 = puStack_30;
        puVar8 = puStack_30;
        puVar10 = puStack_28;
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_38)(plStack_38);
          plStack_48 = plStack_38;
          goto code_r0x00018062aa92;
        }
      }
    }
    for (; puVar3 != puVar10; puVar3 = puVar3 + 4) {
      if (0xf < (ulonglong)puVar3[3]) {
        __3_YAXPEAX_Z(*puVar3);
      }
      puVar3[3] = 0xf;
      puVar3[2] = 0;
      *(undefined1 *)puVar3 = 0;
    }
    __3_YAXPEAX_Z(puVar8);
    if (iVar5 == 0) {
      _snprintf(param_5,param_6 + -1,&UNK_1807d7774);
      goto code_r0x00018062abd0;
    }
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807cca18,&UNK_1807e1c30,0x1718,
                    (longlong)puVar10 - (longlong)puVar3 >> 5,7);
    }
    iVar5 = -0x1ffffef7;
    puVar8 = puVar3;
    if (puVar3 != (undefined8 *)0x0) {
      for (; puVar8 != puVar10; puVar8 = puVar8 + 4) {
        if (0xf < (ulonglong)puVar8[3]) {
          __3_YAXPEAX_Z(*puVar8);
        }
        puVar8[3] = 0xf;
        puVar8[2] = 0;
        *(undefined1 *)puVar8 = 0;
      }
      __3_YAXPEAX_Z(puVar3);
    }
  }
  _snprintf(param_5,param_6 + -1,&UNK_1807d7c04,iVar5);
code_r0x00018062abd0:
  do {
    lVar11 = lVar11 + 1;
  } while (*(char *)(param_5 + lVar11) != '\0');
  *param_7 = lVar11;
  cVar4 = FUN_18057a5b0(0);
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,0,&UNK_1807e1d48,&UNK_1807e1c30,0x1727);
  }
  return iVar5;
}


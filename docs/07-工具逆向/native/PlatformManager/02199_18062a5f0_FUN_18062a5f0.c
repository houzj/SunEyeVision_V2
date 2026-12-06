
undefined4
FUN_18062a5f0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
             longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong lVar4;
  undefined8 *puVar5;
  char cVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined4 uVar11;
  undefined1 auStack_50 [8];
  longlong *plStack_48;
  undefined8 *puStack_40;
  undefined8 *puStack_38;
  undefined8 uStack_30;
  
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar7 = FUN_18057a310();
    FUN_18057a4b0(uVar7,2,&UNK_1807e1cc8,&UNK_1807e1b78,0x16f1);
  }
  uVar11 = 0;
  lVar10 = -1;
  if ((param_2[1] - *param_2 & 0xffffffffffffffe0U) == 0x40) {
    puStack_40 = (undefined8 *)0x0;
    puStack_38 = (undefined8 *)0x0;
    uStack_30 = 0;
    FUN_18058cf50(*param_2 + 0x20,&UNK_1807d5258,&puStack_40);
    if (1 < (ulonglong)(param_2[1] - *param_2 >> 5)) {
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      puVar8 = (undefined8 *)FUN_1805a8040(0x180879460,auStack_50);
      puVar9 = puStack_40;
      (**(code **)(*(longlong *)*puVar8 + 0x58))((longlong *)*puVar8,puStack_40,puStack_40 + 4);
      if (plStack_48 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_48 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar9 = puStack_40;
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_48)(plStack_48);
          LOCK();
          piVar2 = (int *)((longlong)plStack_48 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar9 = puStack_40;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_48 + 8))(plStack_48);
            puVar9 = puStack_40;
          }
        }
      }
      puVar5 = puStack_38;
      puVar8 = puVar9;
      if (puVar9 != (undefined8 *)0x0) {
        for (; puVar8 != puVar5; puVar8 = puVar8 + 4) {
          if (0xf < (ulonglong)puVar8[3]) {
            __3_YAXPEAX_Z(*puVar8);
          }
          puVar8[3] = 0xf;
          puVar8[2] = 0;
          *(undefined1 *)puVar8 = 0;
        }
        __3_YAXPEAX_Z(puVar9);
      }
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x00018062a875;
    }
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807e1c98,&UNK_1807e1b78,0x16fc);
    }
    puVar5 = puStack_38;
    puVar8 = puStack_40;
    puVar9 = puStack_40;
    if (puStack_40 != (undefined8 *)0x0) {
      for (; puVar9 != puVar5; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
      __3_YAXPEAX_Z(puVar8);
    }
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      lVar3 = param_2[1];
      lVar4 = *param_2;
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807deda0,&UNK_1807e1b78,0x16f6,2,lVar3 - lVar4 >> 5);
    }
  }
  uVar11 = 0xe0000109;
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,0xe0000109);
code_r0x00018062a875:
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_3 + lVar10) != '\0');
  *param_5 = lVar10;
  cVar6 = FUN_18057a5b0(1);
  if (cVar6 != '\0') {
    uVar7 = FUN_18057a310();
    FUN_18057a4b0(uVar7,1,&UNK_1807e1c60,&UNK_1807e1b78,0x1706,uVar11);
  }
  return uVar11;
}



undefined8 FUN_18069a3d0(undefined8 param_1,undefined4 param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  code *pcVar5;
  longlong *plVar6;
  char cVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined8 *puVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined8 uVar13;
  undefined8 *puStack_30;
  undefined8 uStack_28;
  longlong *plStack_20;
  longlong *plStack_18;
  
  uVar13 = 0xfffffffffffffffe;
  FUN_1806985d0(param_1,&plStack_20,param_2);
  if (plStack_20 == (longlong *)0x0) {
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807cd220,&UNK_1807e9e50,0x22f,param_2,uVar13);
    }
    uVar13 = 0xe0000302;
  }
  else {
    lVar4 = *param_3;
    lVar9 = FUN_1805a2b50();
    lVar11 = 0xaaaaaaaaaaaaaa9 - param_3[1];
    if (lVar11 == 0) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
      pcVar5 = (code *)swi(3);
      uVar13 = (*pcVar5)();
      return uVar13;
    }
    param_3[1] = param_3[1] + 1;
    *(longlong *)(lVar4 + 8) = lVar9;
    **(longlong **)(lVar9 + 8) = lVar9;
    puStack_30 = (undefined8 *)0x0;
    uStack_28 = 0;
    puStack_30 = (undefined8 *)FUN_1805a18b0(lVar11,0,0);
    (**(code **)(*plStack_20 + 0x128))(plStack_20,&puStack_30);
    for (puVar12 = (undefined8 *)*puStack_30; puVar10 = puStack_30, puVar12 != puStack_30;
        puVar12 = (undefined8 *)*puVar12) {
      iVar3 = *(int *)(puVar12 + 2);
      if ((iVar3 - 21000U < 999) || (iVar3 - 0x18a88U < 3999)) {
        FUN_18069a3d0(param_1,iVar3,param_3);
      }
      else {
        lVar4 = *param_3;
        lVar9 = FUN_1805a2b50();
        if (param_3[1] == 0xaaaaaaaaaaaaaa9) {
          puVar10 = (undefined8 *)__Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        param_3[1] = param_3[1] + 1;
        *(longlong *)(lVar4 + 8) = lVar9;
        **(longlong **)(lVar9 + 8) = lVar9;
      }
    }
    puVar12 = (undefined8 *)*puVar10;
    *puVar10 = puVar10;
    puStack_30[1] = puStack_30;
    uVar13 = 0;
    uStack_28 = 0;
    if (puVar12 != puStack_30) {
      do {
        puVar12 = (undefined8 *)*puVar12;
        __3_YAXPEAX_Z();
      } while (puVar12 != puStack_30);
    }
    __3_YAXPEAX_Z(puStack_30);
  }
  plVar6 = plStack_18;
  if (plStack_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_18)(plStack_18);
      LOCK();
      piVar2 = (int *)((longlong)plVar6 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_18 + 8))();
      }
    }
  }
  return uVar13;
}


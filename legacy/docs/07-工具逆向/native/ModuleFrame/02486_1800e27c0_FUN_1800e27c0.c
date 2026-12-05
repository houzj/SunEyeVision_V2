
void FUN_1800e27c0(longlong param_1)

{
  int *piVar1;
  longlong *plVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  longlong *plVar6;
  int iVar7;
  undefined8 uVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  undefined8 *puVar13;
  longlong *local_50;
  undefined8 local_48;
  undefined8 *local_40;
  undefined8 local_38;
  undefined8 *local_30;
  undefined8 local_28;
  
  local_48 = 0;
  local_50 = (longlong *)FUN_18001f150(param_1,0,0);
  local_38 = 0;
  local_40 = (undefined8 *)FUN_18001f150();
  local_28 = 0;
  local_30 = (undefined8 *)FUN_18001f150();
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  iVar7 = FUN_180115850(&DAT_1802b2890,*(undefined4 *)(param_1 + 0x50),&local_50,&local_40,&local_30
                       );
  puVar11 = local_30;
  puVar13 = local_40;
  plVar9 = local_50;
  if (iVar7 == 0) {
    for (plVar12 = (longlong *)*local_50; plVar12 != plVar9; plVar12 = (longlong *)*plVar12) {
      uVar3 = *(undefined4 *)(plVar12[2] + 0x2c);
      uVar8 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0x198));
      FUN_1800cbd70(uVar8,uVar3);
    }
    for (puVar10 = (undefined8 *)*puVar13; puVar10 != puVar13; puVar10 = (undefined8 *)*puVar10) {
      uVar3 = *(undefined4 *)(puVar10[2] + 0x2c);
      uVar8 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0x198));
      FUN_1800cbd70(uVar8,uVar3);
    }
    for (puVar10 = (undefined8 *)*puVar11; puVar10 != puVar11; puVar10 = (undefined8 *)*puVar10) {
      uVar3 = *(undefined4 *)(puVar10[2] + 0x2c);
      uVar8 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0x198));
      FUN_1800cbd70(uVar8,uVar3);
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    if (*(int *)(param_1 + 0x50) == 100000) {
      DAT_1802b29e0 = 1;
    }
    else {
      ((_IMAGE_RUNTIME_FUNCTION_ENTRY *)
      ((longlong)&_IMAGE_RUNTIME_FUNCTION_ENTRY_1802bd5bc + (longlong)*(int *)(param_1 + 0x50) * -4)
      )->BeginAddress = 1;
    }
  }
  puVar10 = (undefined8 *)*puVar11;
  *puVar11 = puVar11;
  puVar11[1] = puVar11;
  if (puVar10 != puVar11) {
    do {
      puVar4 = (undefined8 *)*puVar10;
      plVar9 = (longlong *)puVar10[3];
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar12 = plVar9 + 1;
        *(int *)plVar12 = (int)*plVar12 + -1;
        UNLOCK();
        puVar11 = local_30;
        if ((int)*plVar12 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          puVar11 = local_30;
          if (*piVar1 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
            puVar11 = local_30;
          }
        }
      }
      operator_delete(puVar10);
      plVar9 = local_50;
      puVar10 = puVar4;
      puVar13 = local_40;
    } while (puVar4 != puVar11);
  }
  operator_delete(puVar11);
  puVar11 = (undefined8 *)*puVar13;
  *puVar13 = puVar13;
  puVar13[1] = puVar13;
  if (puVar11 != puVar13) {
    do {
      puVar10 = (undefined8 *)*puVar11;
      plVar9 = (longlong *)puVar11[3];
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar12 = plVar9 + 1;
        *(int *)plVar12 = (int)*plVar12 + -1;
        UNLOCK();
        puVar13 = local_40;
        if ((int)*plVar12 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          puVar13 = local_40;
          if (*piVar1 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
            puVar13 = local_40;
          }
        }
      }
      operator_delete(puVar11);
      plVar9 = local_50;
      puVar11 = puVar10;
    } while (puVar10 != puVar13);
  }
  operator_delete(puVar13);
  plVar12 = (longlong *)*plVar9;
  *plVar9 = (longlong)plVar9;
  plVar9[1] = (longlong)plVar9;
  if (plVar12 != plVar9) {
    do {
      plVar5 = (longlong *)*plVar12;
      plVar6 = (longlong *)plVar12[3];
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar6 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        plVar9 = local_50;
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar1 = (int *)((longlong)plVar6 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar9 = local_50;
          if (*piVar1 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
            plVar9 = local_50;
          }
        }
      }
      operator_delete(plVar12);
      plVar12 = plVar5;
    } while (plVar5 != plVar9);
  }
                    /* WARNING: Could not recover jumptable at 0x0001800e2a9b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(plVar9);
  return;
}



undefined8 FUN_180101190(undefined8 param_1,longlong *param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  undefined4 uVar4;
  longlong *plVar5;
  undefined8 uVar6;
  char cVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined4 uVar11;
  undefined4 uVar12;
  undefined8 uVar13;
  longlong lVar14;
  longlong local_70;
  longlong *local_68;
  longlong local_60;
  longlong *local_58;
  undefined1 local_50 [8];
  longlong *local_48;
  
  lVar14 = *param_2;
  if (lVar14 == 0) {
    plVar5 = (longlong *)param_2[1];
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar5 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar5)(plVar5);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar5 + 8))(plVar5);
        }
      }
    }
    plVar5 = (longlong *)param_3[3];
    if (plVar5 != (longlong *)0x0) {
      (**(code **)(*plVar5 + 0x20))(plVar5,plVar5 != param_3);
      param_3[3] = 0;
    }
    plVar5 = (longlong *)param_3[3];
    if (plVar5 != (longlong *)0x0) {
      (**(code **)(*plVar5 + 0x20))(plVar5,plVar5 != param_3);
      param_3[3] = 0;
    }
    return 0xe0000001;
  }
  uVar6 = *(undefined8 *)(lVar14 + 0xf8);
  iVar3 = *(int *)(lVar14 + 0x28);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180108f30(&DAT_1802b2890,&local_70,iVar3);
  lVar14 = local_70;
  if ((local_70 != 0) && (*(char *)(local_70 + 0x130) == '\0')) {
    uVar9 = FUN_18008e6f0();
    FUN_18010b280(uVar9,iVar3);
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  if (iVar3 == 100000) {
    DAT_1802b29e0 = 1;
  }
  else {
    ((_IMAGE_RUNTIME_FUNCTION_ENTRY *)
    ((longlong)&_IMAGE_RUNTIME_FUNCTION_ENTRY_1802bd5bc + (longlong)iVar3 * -4))->BeginAddress = 1;
  }
  uVar11 = *(undefined4 *)(*param_2 + 0x2c);
  uVar9 = FUN_18008e7e0(uVar6);
  FUN_1800cbd70(uVar9,uVar11);
  if ((DAT_1802b40c0 & 1) == 0) {
    DAT_1802b40c0 = DAT_1802b40c0 | 1;
    atexit((_func_5014 *)&DAT_1802033b0);
  }
  iVar8 = FUN_1800b9c50();
  if (iVar8 == 0) {
    iVar8 = (**(code **)(*(longlong *)*param_2 + 8))();
    if ((iVar8 == 0) || (iVar8 == 5)) {
      uVar11 = *(undefined4 *)(*param_2 + 0x7c);
      uVar12 = *(undefined4 *)(*param_2 + 0x2c);
      uVar9 = FUN_18008e7e0(uVar6);
      uVar13 = 0;
      goto LAB_1801013c7;
    }
  }
  else {
    *(undefined4 *)(*param_2 + 0x84) = 3;
    *(int *)(*param_2 + 0x7c) = iVar8;
    cVar7 = FUN_18001dbc0(1);
    if (cVar7 != '\0') {
      uVar11 = *(undefined4 *)(*param_2 + 0x2c);
      uVar9 = FUN_18001db50();
      FUN_180015b40(uVar9,1,"[%s@%d] Module[%d] is not run due to update running param failed",
                    "CWorkFlow::JustRunModuleSelf",0x178,uVar11);
    }
  }
  uVar11 = *(undefined4 *)(*param_2 + 0x7c);
  uVar12 = *(undefined4 *)(*param_2 + 0x2c);
  uVar9 = FUN_18008e7e0(uVar6);
  uVar13 = 1;
LAB_1801013c7:
  FUN_1800cbc80(uVar9,uVar12,uVar13,uVar11);
  uVar11 = *(undefined4 *)(*param_2 + 0x2c);
  uVar9 = FUN_18008e7e0(uVar6);
  FUN_1800cb190(uVar9,&local_60,uVar11);
  plVar5 = local_58;
  if (local_60 != 0) {
    *(undefined4 *)(local_60 + 0x74) = 2;
  }
  if (local_58 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_58 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    lVar14 = local_70;
    if ((int)*plVar1 == 0) {
      (**(code **)*local_58)(local_58);
      LOCK();
      piVar2 = (int *)((longlong)plVar5 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      lVar14 = local_70;
      if (*piVar2 == 0) {
        (**(code **)(*local_58 + 8))();
        lVar14 = local_70;
      }
    }
  }
  uVar11 = *(undefined4 *)(lVar14 + 0xe0);
  uVar12 = *(undefined4 *)(*param_2 + 0x2c);
  uVar4 = *(undefined4 *)(*param_2 + 0x28);
  uVar9 = FUN_18008e7e0(uVar6);
  FUN_1800cd350(uVar9,uVar4,uVar12);
  uVar12 = *(undefined4 *)(lVar14 + 0xe0);
  uVar9 = FUN_18008e7e0(0);
  FUN_1800cead0(uVar9,iVar3,uVar12);
  if (*(int *)(*param_2 + 0x30) == 3) {
    puVar10 = (undefined8 *)FUN_1800d3740(local_50);
    FUN_1800d3830(*puVar10,*(undefined4 *)(*param_2 + 0x28),*(undefined4 *)(*param_2 + 0x2c),uVar6,
                  uVar11);
    if (local_48 != (longlong *)0x0) {
      LOCK();
      plVar5 = local_48 + 1;
      *(int *)plVar5 = (int)*plVar5 + -1;
      UNLOCK();
      if ((int)*plVar5 == 0) {
        (**(code **)*local_48)(local_48);
        LOCK();
        piVar2 = (int *)((longlong)local_48 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_48 + 8))(local_48);
        }
      }
    }
  }
  uVar11 = *(undefined4 *)(*param_2 + 0x2c);
  if ((DAT_1802b3f70 & 1) == 0) {
    DAT_1802b3f70 = DAT_1802b3f70 | 1;
    FUN_180093940();
    atexit(FUN_1802032e0);
  }
  FUN_180093c40(&DAT_1802b3f80,uVar11);
  if ((longlong *)param_3[3] != (longlong *)0x0) {
    (**(code **)(*(longlong *)param_3[3] + 0x10))();
  }
  plVar5 = local_68;
  if (local_68 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_68 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_68)(local_68);
      LOCK();
      piVar2 = (int *)((longlong)plVar5 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_68 + 8))();
      }
    }
  }
  plVar5 = (longlong *)param_2[1];
  if (plVar5 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar5 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar5)(plVar5);
      LOCK();
      piVar2 = (int *)((longlong)plVar5 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar5 + 8))(plVar5);
      }
    }
  }
  plVar5 = (longlong *)param_3[3];
  if (plVar5 != (longlong *)0x0) {
    (**(code **)(*plVar5 + 0x20))(plVar5,plVar5 != param_3);
    param_3[3] = 0;
  }
  plVar5 = (longlong *)param_3[3];
  if (plVar5 != (longlong *)0x0) {
    (**(code **)(*plVar5 + 0x20))(plVar5,plVar5 != param_3);
    param_3[3] = 0;
  }
  return 0;
}


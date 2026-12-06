
int FUN_1800e2ab0(longlong param_1)

{
  int *piVar1;
  bool bVar2;
  bool bVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  longlong *plVar7;
  undefined8 uVar8;
  undefined1 local_40 [8];
  longlong *local_38;
  undefined1 local_30 [8];
  longlong *local_28;
  
  bVar2 = false;
  iVar6 = 0;
  if (*(char *)(param_1 + 0xea) == '\0') {
    plVar7 = (longlong *)FUN_1800ffdf0(param_1 + 200,local_40);
    bVar2 = true;
    if (*plVar7 == 0) goto LAB_1800e2b06;
    bVar3 = false;
  }
  else {
LAB_1800e2b06:
    bVar3 = true;
  }
  if ((bVar2) && (local_38 != (longlong *)0x0)) {
    LOCK();
    plVar7 = local_38 + 1;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)*plVar7 == 0) {
      (**(code **)*local_38)(local_38);
      LOCK();
      piVar1 = (int *)((longlong)local_38 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_38 + 8))(local_38);
      }
    }
  }
  bVar2 = false;
  if (!bVar3) {
    return 0;
  }
  iVar5 = _Mtx_lock(param_1 + 0x108);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  if (*(char *)(param_1 + 0xea) == '\0') {
    plVar7 = (longlong *)FUN_1800ffdf0(param_1 + 200,local_30);
    bVar2 = true;
    if (*plVar7 != 0) {
      bVar3 = false;
      goto LAB_1800e2b92;
    }
  }
  bVar3 = true;
LAB_1800e2b92:
  if ((bVar2) && (local_28 != (longlong *)0x0)) {
    LOCK();
    plVar7 = local_28 + 1;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)*plVar7 == 0) {
      (**(code **)*local_28)(local_28);
      LOCK();
      piVar1 = (int *)((longlong)local_28 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_28 + 8))(local_28);
      }
    }
  }
  if (bVar3) {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    iVar6 = FUN_18010b280(&DAT_1802b2890,*(undefined4 *)(param_1 + 0x50));
    if ((iVar6 != 0) && (cVar4 = FUN_18001dbc0(4), cVar4 != '\0')) {
      uVar8 = FUN_18001db50();
      FUN_180015b40(uVar8,4,"[%s@%d] UpdateProcedureTopology %d fail, error code=%x",
                    "CProcedure::UpdateProcedureTopology",0x58c,*(undefined4 *)(param_1 + 0x50),
                    iVar6);
    }
    *(undefined1 *)(param_1 + 0xea) = 0;
    FUN_1800def30(param_1);
  }
  iVar5 = _Mtx_unlock(param_1 + 0x108);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return iVar6;
}


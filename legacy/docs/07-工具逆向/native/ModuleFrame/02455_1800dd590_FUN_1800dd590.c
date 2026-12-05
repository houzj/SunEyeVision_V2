
undefined8 FUN_1800dd590(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  char *pcVar7;
  undefined4 uVar8;
  undefined4 uVar9;
  undefined8 uVar10;
  undefined1 local_20 [8];
  longlong *local_18;
  
  uVar10 = 0xfffffffffffffffe;
  if ((*(char *)(param_1 + 0xe9) == '\0') && (*(int *)(param_1 + 0xd8) != 2)) {
    puVar5 = (undefined8 *)FUN_1800d3740(local_20);
    cVar4 = FUN_1800d5660(*puVar5,*(undefined4 *)(param_1 + 0x50),*(undefined8 *)(param_1 + 0x198));
    if (local_18 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_18 + 1;
      lVar3 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar3 == 1) {
        (**(code **)*local_18)(local_18);
        LOCK();
        piVar2 = (int *)((longlong)local_18 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_18 + 8))(local_18);
        }
      }
    }
    if (cVar4 != '\0') {
      return 0;
    }
    if (DAT_1802b229e != '\0') {
      return 1;
    }
    cVar4 = FUN_18001dbc0(2);
    if (cVar4 == '\0') {
      return 1;
    }
    uVar6 = FUN_18001db50();
    uVar9 = *(undefined4 *)(param_1 + 0x50);
    uVar8 = 0x144;
    pcVar7 = "[%s@%d] Procedure is busy, result is dispatching, Id=%d";
  }
  else {
    if (DAT_1802b229e != '\0') {
      return 1;
    }
    cVar4 = FUN_18001dbc0(2);
    if (cVar4 == '\0') {
      return 1;
    }
    uVar6 = FUN_18001db50();
    uVar9 = *(undefined4 *)(param_1 + 0x50);
    uVar8 = 0x13b;
    pcVar7 = "[%s@%d] Procedure is busy, module is running, Id=%d";
  }
  FUN_180015b40(uVar6,2,pcVar7,"CProcedure::IsBusy",uVar8,uVar9,uVar10);
  return 1;
}


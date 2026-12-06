
void FUN_1800e24f0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  char cVar4;
  char *pcVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  char *pcVar8;
  char *pcVar9;
  undefined1 local_20 [8];
  longlong *local_18;
  
  if ((*(char *)(param_1 + 0x1a9) != '\0') && (pcVar5 = (char *)FUN_18008ec00(), *pcVar5 != '\0')) {
    uVar6 = FUN_18008ec00();
    cVar3 = FUN_1800ec9a0(uVar6,*(undefined4 *)(param_1 + 0x50));
    if (cVar3 != '\0') {
      if ((DAT_1802b229e == '\0') && (*(longlong *)(param_1 + 0xf0) != 0)) {
        FUN_180079890(*(longlong *)(param_1 + 0xf0),*(undefined4 *)(param_1 + 0xe0));
      }
      puVar7 = (undefined8 *)FUN_1800d3740(local_20);
      FUN_1800d3830(*puVar7,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x50),
                    *(undefined8 *)(param_1 + 0x198));
      if (local_18 == (longlong *)0x0) {
        return;
      }
      LOCK();
      plVar1 = local_18 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 != 0) {
        return;
      }
      (**(code **)*local_18)(local_18);
      LOCK();
      piVar2 = (int *)((longlong)local_18 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 != 0) {
        return;
      }
      (**(code **)(*local_18 + 8))(local_18);
      return;
    }
  }
  cVar3 = FUN_18001dbc0(1);
  if (cVar3 != '\0') {
    pcVar5 = (char *)FUN_18008ec00();
    cVar3 = *pcVar5;
    uVar6 = FUN_18008ec00();
    cVar4 = FUN_1800ec9a0(uVar6,*(undefined4 *)(param_1 + 0x50));
    pcVar5 = "false";
    pcVar9 = "false";
    if (cVar4 != '\0') {
      pcVar9 = "true";
    }
    pcVar8 = "false";
    if (cVar3 != '\0') {
      pcVar8 = "true";
    }
    if (*(char *)(param_1 + 0x1a9) != '\0') {
      pcVar5 = "true";
    }
    uVar6 = FUN_18001db50();
    FUN_180015b40(uVar6,1,
                  "[%s@%d] Procedure[%d] result is not uploaded, upload=%s, running control upload=%s, select upload=%s"
                  ,"CProcedure::DispatchOutput",0x541,*(undefined4 *)(param_1 + 0x50),pcVar5,pcVar8,
                  pcVar9);
  }
  return;
}


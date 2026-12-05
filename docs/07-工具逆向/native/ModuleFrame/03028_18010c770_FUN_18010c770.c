
int FUN_18010c770(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  char cVar8;
  int iVar9;
  undefined8 uVar10;
  int iVar11;
  longlong local_20;
  longlong *local_18;
  
  iVar11 = 0;
  puVar3 = *(undefined8 **)(param_1 + 0x10);
  puVar4 = (undefined8 *)*puVar3;
  while (puVar4 != puVar3) {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_180108f30(&DAT_1802b2890,&local_20,*(undefined4 *)(puVar4 + 4));
    if (((local_20 != 0) && (iVar9 = FUN_1800e2ab0(), iVar9 != 0)) &&
       (cVar8 = FUN_18001dbc0(4), iVar11 = iVar9, cVar8 != '\0')) {
      uVar10 = FUN_18001db50();
      FUN_180015b40(uVar10,4,"[%s@%d] Proceudre[%d] update topology fail, error code %x",
                    "CTopoDataMgr::UpdateAllProcedureTopology",0x2c1,*(undefined4 *)(puVar4 + 4),
                    iVar9);
    }
    plVar6 = local_18;
    if (local_18 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_18 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_18)(local_18);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_18 + 8))();
        }
      }
    }
    if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
      puVar5 = (undefined8 *)puVar4[2];
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        cVar8 = *(char *)((longlong)*puVar5 + 0x19);
        puVar4 = puVar5;
        puVar5 = (undefined8 *)*puVar5;
        while (cVar8 == '\0') {
          cVar8 = *(char *)((longlong)*puVar5 + 0x19);
          puVar4 = puVar5;
          puVar5 = (undefined8 *)*puVar5;
        }
      }
      else {
        cVar8 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar7 = (undefined8 *)puVar4[1];
        puVar5 = puVar4;
        while ((puVar4 = puVar7, cVar8 == '\0' && (puVar5 == (undefined8 *)puVar4[2]))) {
          cVar8 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar7 = (undefined8 *)puVar4[1];
          puVar5 = puVar4;
        }
      }
    }
  }
  return iVar11;
}


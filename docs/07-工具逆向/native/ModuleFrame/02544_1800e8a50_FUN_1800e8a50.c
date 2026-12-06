
undefined8 FUN_1800e8a50(longlong param_1,undefined4 param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  char cVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined8 uVar9;
  undefined4 local_res10 [2];
  
  local_res10[0] = param_2;
  lVar7 = FUN_1800eb600(param_1 + 0x28,local_res10);
  if (*(longlong *)(lVar7 + 8) != 0) {
    plVar8 = (longlong *)FUN_1800eb600(param_1 + 0x28,local_res10);
    puVar3 = (undefined8 *)*plVar8;
    for (puVar4 = (undefined8 *)*puVar3; puVar4 != puVar3; puVar4 = (undefined8 *)*puVar4) {
      plVar5 = (longlong *)puVar4[3];
      uVar9 = puVar4[2];
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
        UNLOCK();
      }
      cVar6 = FUN_1800dd590(uVar9);
      if (cVar6 == '\0') {
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
          UNLOCK();
        }
        plVar8 = (longlong *)param_3[1];
        param_3[1] = plVar5;
        *param_3 = uVar9;
        if (plVar8 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar8 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar8)(plVar8);
            LOCK();
            piVar2 = (int *)((longlong)plVar8 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar8 + 8))();
            }
          }
        }
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar8 = plVar5 + 1;
          *(int *)plVar8 = (int)*plVar8 + -1;
          UNLOCK();
          if ((int)*plVar8 == 0) {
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
        return 0;
      }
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
    }
    if ((ulonglong)(longlong)*(int *)(param_1 + 0xb8) <= (ulonglong)plVar8[1]) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18001db50();
        FUN_180015b40(uVar9,4,
                      "[%s@%d] Procedure[%d] duplicate number exceed the limit %d, can not create any copy"
                      ,"CReentrantObjMgr::CreateDupProcedure",0x2d,local_res10[0],
                      *(undefined4 *)(param_1 + 0xb8));
      }
      return 0xe0000326;
    }
  }
  uVar9 = FUN_1800e9130(param_1,local_res10[0],param_3);
  return uVar9;
}


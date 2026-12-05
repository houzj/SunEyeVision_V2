
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_QueryModuleRunningState(longlong param_1,int param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  longlong *plVar6;
  char cVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  int local_80;
  undefined8 *local_78;
  undefined8 *local_68;
  longlong *local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x147230  157  VM_M_QueryModuleRunningState */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (((param_1 == 0) || (param_3 == (undefined8 *)0x0)) || (param_2 < 1)) {
    uVar8 = 0xe0000001;
  }
  else {
    cVar7 = FUN_18001dbc0(2);
    if (cVar7 != '\0') {
      uVar8 = FUN_18001db50();
      local_88 = 0xae2;
      local_80 = param_2;
      FUN_180015b40(uVar8,2,"[%s@%d] VM_M_QueryModuleRunningState(nArrySize=%d)",
                    "VM_M_QueryModuleRunningState");
    }
    lVar10 = 0;
    if (0 < param_2) {
      do {
        if ((DAT_1802b3d98 & 1) == 0) {
          DAT_1802b3d98 = DAT_1802b3d98 | 1;
          FUN_1800d8ff0();
          atexit((_func_5014 *)&LAB_180203090);
        }
        FUN_1800d9740(&DAT_1802b3da0,&local_68,*(undefined4 *)(param_1 + lVar10 * 4));
        plVar6 = local_60;
        if (local_68 == (undefined8 *)0x0) {
          if (local_60 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_60 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_60)(local_60);
              LOCK();
              piVar2 = (int *)((longlong)plVar6 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_60 + 8))();
              }
            }
          }
          cVar7 = FUN_18001dbc0(4);
          if (cVar7 != '\0') {
            puVar9 = (undefined8 *)FUN_18008f870(local_58,0xe0001101);
            if (0xf < (ulonglong)puVar9[3]) {
              puVar9 = (undefined8 *)*puVar9;
            }
            uVar8 = FUN_18001db50();
            local_80 = *(int *)(param_1 + lVar10 * 4);
            local_88 = 0xaea;
            local_78 = puVar9;
            FUN_180015b40(uVar8,4,"[%s@%d] Get module[%d] running state failed, error code=%s",
                          "VM_M_QueryModuleRunningState");
            if (0xf < local_40) {
              operator_delete(local_58[0]);
            }
          }
        }
        else {
          uVar8 = local_68[1];
          *param_3 = *local_68;
          param_3[1] = uVar8;
          uVar3 = *(undefined4 *)((longlong)local_68 + 0x14);
          uVar4 = *(undefined4 *)(local_68 + 3);
          uVar5 = *(undefined4 *)((longlong)local_68 + 0x1c);
          *(undefined4 *)(param_3 + 2) = *(undefined4 *)(local_68 + 2);
          *(undefined4 *)((longlong)param_3 + 0x14) = uVar3;
          *(undefined4 *)(param_3 + 3) = uVar4;
          *(undefined4 *)((longlong)param_3 + 0x1c) = uVar5;
          param_3[4] = local_68[4];
          if (local_60 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_60 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_60)(local_60);
              LOCK();
              piVar2 = (int *)((longlong)plVar6 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_60 + 8))();
              }
            }
          }
        }
        lVar10 = lVar10 + 1;
        param_3 = param_3 + 5;
      } while (lVar10 < param_2);
    }
    uVar8 = 0;
  }
  return uVar8;
}


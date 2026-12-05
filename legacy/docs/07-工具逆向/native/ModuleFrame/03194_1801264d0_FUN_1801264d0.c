
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1801264d0(undefined8 param_1,int *param_2,longlong param_3,int param_4,undefined8 *param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined4 *puVar7;
  undefined8 uVar8;
  longlong *plVar9;
  undefined1 auStack_108 [32];
  undefined8 *local_e8;
  int local_e0;
  undefined8 *local_d8;
  undefined8 local_d0;
  longlong local_c8;
  longlong local_b8;
  longlong *plStack_b0;
  longlong local_a8;
  longlong *local_a0;
  undefined4 local_98;
  undefined4 uStack_94;
  undefined4 uStack_90;
  undefined4 uStack_8c;
  undefined1 local_88 [8];
  longlong *local_80;
  undefined8 local_78;
  undefined1 local_70 [16];
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_78 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  if ((((param_2 == (int *)0x0) || (param_3 == 0)) || (param_4 < 1)) ||
     (param_5 == (undefined8 *)0x0)) {
    iVar5 = -0x1fffffff;
  }
  else {
    FUN_18008e770();
    iVar3 = *param_2;
    if (iVar3 == -1) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18001db50();
        local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,0x983);
        FUN_180015b40(uVar6,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::AllocateAlgMemory");
      }
      iVar5 = -0x1ffffffa;
    }
    else {
      uVar6 = FUN_18008e6f0();
      FUN_18010aa90(uVar6,&local_a8,iVar3);
      if (local_a8 == 0) {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          uVar6 = FUN_18001db50();
          local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,0x98a);
          local_e0 = iVar3;
          FUN_180015b40(uVar6,4,"[%s@%d] Can not find any module from the module Id %d",
                        "CUserModuleDelegate::AllocateAlgMemory");
        }
        iVar5 = -0x1ffffcfe;
      }
      else {
        puVar7 = (undefined4 *)FUN_1801e5980(local_70);
        local_98 = *puVar7;
        uStack_94 = puVar7[1];
        uStack_90 = puVar7[2];
        uStack_8c = puVar7[3];
        uVar6 = FUN_1801e4340(&local_98);
        uVar8 = FUN_18008ecc0();
        plVar9 = (longlong *)FUN_1800b4890(uVar8,local_88,uVar6);
        local_b8 = 0;
        plStack_b0 = (longlong *)0x0;
        if (&local_b8 != plVar9) {
          plStack_b0 = (longlong *)plVar9[1];
          plVar9[1] = 0;
          local_b8 = *plVar9;
          *plVar9 = 0;
        }
        if (local_80 != (longlong *)0x0) {
          LOCK();
          plVar9 = local_80 + 1;
          *(int *)plVar9 = (int)*plVar9 + -1;
          UNLOCK();
          if ((int)*plVar9 == 0) {
            (**(code **)*local_80)(local_80);
            LOCK();
            piVar2 = (int *)((longlong)local_80 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_80 + 8))(local_80);
            }
          }
        }
        if (local_b8 == 0) {
          iVar5 = -0x1fffffe8;
        }
        else {
          local_e8 = param_5;
          iVar5 = FUN_1800b3ab0(local_b8,iVar3,param_3,param_4);
          if ((iVar5 == 0) && (cVar4 = FUN_18001dbc0(0), cVar4 != '\0')) {
            local_d8 = (undefined8 *)FUN_18001ec50(local_a8,local_60);
            if (0xf < (ulonglong)local_d8[3]) {
              local_d8 = (undefined8 *)*local_d8;
            }
            uVar6 = FUN_18001db50();
            local_d0 = *param_5;
            local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,0x997);
            local_e0 = iVar3;
            local_c8 = param_3;
            FUN_180015b40(uVar6,0,
                          "[%s@%d] Allocate alg memory for module [%d, %s], addr=0x%x, size=%d",
                          "CUserModuleDelegate::AllocateAlgMemory");
            if (0xf < local_48) {
              operator_delete(local_60[0]);
            }
          }
        }
        plVar9 = plStack_b0;
        if (plStack_b0 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_b0 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_b0)(plStack_b0);
            LOCK();
            piVar2 = (int *)((longlong)plVar9 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_b0 + 8))();
            }
          }
        }
      }
      plVar9 = local_a0;
      if (local_a0 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_a0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_a0)(local_a0);
          LOCK();
          piVar2 = (int *)((longlong)plVar9 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_a0 + 8))();
          }
        }
      }
    }
  }
  return iVar5;
}


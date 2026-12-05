
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180126780(undefined8 param_1,int *param_2,longlong param_3)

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
  undefined1 auStack_e8 [32];
  undefined4 local_c8;
  int local_c0;
  undefined8 *local_b8;
  longlong local_b0;
  longlong local_a8;
  longlong *plStack_a0;
  longlong local_98;
  longlong *local_90;
  undefined4 local_88;
  undefined4 uStack_84;
  undefined4 uStack_80;
  undefined4 uStack_7c;
  undefined1 local_78 [8];
  longlong *local_70;
  undefined8 local_68;
  undefined1 local_60 [16];
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_68 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  if ((param_2 == (int *)0x0) || (param_3 == 0)) {
    iVar5 = -0x1fffffff;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    iVar3 = *param_2;
    if (iVar3 == -1) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18001db50();
        local_c8 = 0x9a7;
        FUN_180015b40(uVar6,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::ReleaseAlgMemory");
      }
      iVar5 = -0x1ffffffa;
    }
    else {
      uVar6 = FUN_18008e6f0();
      FUN_18010aa90(uVar6,&local_98,iVar3);
      if (local_98 == 0) {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          uVar6 = FUN_18001db50();
          local_c8 = 0x9ae;
          local_c0 = iVar3;
          FUN_180015b40(uVar6,4,"[%s@%d] Can not find any module from the module Id %d",
                        "CUserModuleDelegate::ReleaseAlgMemory");
        }
        iVar5 = -0x1ffffcfe;
      }
      else {
        puVar7 = (undefined4 *)FUN_1801e5980(local_60);
        local_88 = *puVar7;
        uStack_84 = puVar7[1];
        uStack_80 = puVar7[2];
        uStack_7c = puVar7[3];
        uVar6 = FUN_1801e4340(&local_88);
        uVar8 = FUN_18008ecc0();
        plVar9 = (longlong *)FUN_1800b4890(uVar8,local_78,uVar6);
        local_a8 = 0;
        plStack_a0 = (longlong *)0x0;
        if (&local_a8 != plVar9) {
          plStack_a0 = (longlong *)plVar9[1];
          plVar9[1] = 0;
          local_a8 = *plVar9;
          *plVar9 = 0;
        }
        if (local_70 != (longlong *)0x0) {
          LOCK();
          plVar9 = local_70 + 1;
          *(int *)plVar9 = (int)*plVar9 + -1;
          UNLOCK();
          if ((int)*plVar9 == 0) {
            (**(code **)*local_70)(local_70);
            LOCK();
            piVar2 = (int *)((longlong)local_70 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_70 + 8))(local_70);
            }
          }
        }
        if (local_a8 == 0) {
          iVar5 = -0x1fffffe8;
        }
        else {
          iVar5 = FUN_1800b4160(local_a8);
          if ((iVar5 == 0) && (cVar4 = FUN_18001dbc0(0), cVar4 != '\0')) {
            local_b8 = (undefined8 *)FUN_18001ec50(local_98,local_50);
            if (0xf < (ulonglong)local_b8[3]) {
              local_b8 = (undefined8 *)*local_b8;
            }
            uVar6 = FUN_18001db50();
            local_c8 = 0x9bb;
            local_c0 = iVar3;
            local_b0 = param_3;
            FUN_180015b40(uVar6,0,"[%s@%d] Release alg memory for module [%d, %s], addr=0x%x",
                          "CUserModuleDelegate::ReleaseAlgMemory");
            if (0xf < local_38) {
              operator_delete(local_50[0]);
            }
          }
        }
        plVar9 = plStack_a0;
        if (plStack_a0 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_a0 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_a0)(plStack_a0);
            LOCK();
            piVar2 = (int *)((longlong)plVar9 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_a0 + 8))();
            }
          }
        }
      }
      plVar9 = local_90;
      if (local_90 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_90 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_90)(local_90);
          LOCK();
          piVar2 = (int *)((longlong)plVar9 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_90 + 8))();
          }
        }
      }
    }
  }
  return iVar5;
}


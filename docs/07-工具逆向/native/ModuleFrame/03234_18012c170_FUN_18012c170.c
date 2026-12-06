
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18012c170(undefined8 param_1,undefined4 param_2,char *param_3,undefined4 param_4,
                 longlong param_5,int param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 auStack_118 [32];
  longlong local_f8;
  undefined8 *local_f0;
  longlong local_e8;
  undefined8 local_e0;
  int local_d8;
  undefined4 local_c8;
  undefined4 local_c4;
  longlong local_c0;
  longlong *local_b8;
  longlong local_b0;
  longlong *local_a8;
  undefined8 local_a0;
  longlong local_98;
  undefined8 local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_90 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_98 = param_5;
  if ((param_3 == (char *)0x0) || (param_5 == 0)) {
    return -0x1fffffff;
  }
  local_70 = 0xf;
  lVar8 = 0;
  local_78 = 0;
  local_88 = 0;
  lVar7 = lVar8;
  if (*param_3 != '\0') {
    lVar7 = -1;
    do {
      lVar7 = lVar7 + 1;
    } while (param_3[lVar7] != '\0');
  }
  local_c8 = param_2;
  local_c4 = param_4;
  FUN_180006300(&local_88,param_3,lVar7);
  FUN_18012ce90();
  if (0xf < local_70) {
    operator_delete((void *)CONCAT71(uStack_87,local_88));
  }
  local_a0 = 0;
  lVar7 = param_5;
  if (DAT_1802b22a0 == 1) {
    if (DAT_1802b229c == '\0') goto LAB_18012c37a;
  }
  else if (DAT_1802b22a0 != 0) goto LAB_18012c37a;
  if ((DAT_1802b3c00 & 1) == 0) {
    DAT_1802b3c00 = DAT_1802b3c00 | 1;
    FUN_1800b4c80();
    atexit(FUN_180202f30);
  }
  if (param_6 == 0) {
    iVar5 = -0x1fffffff;
  }
  else {
    FUN_1800cb190(&DAT_1802b3c10,&local_b0,param_2);
    plVar3 = local_a8;
    if (local_b0 == 0) {
      if (local_a8 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_a8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_a8)(local_a8);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_a8 + 8))();
          }
        }
      }
      iVar5 = -0x1ffffffd;
    }
    else {
      local_f0 = &local_a0;
      local_f8 = (longlong)param_6;
      iVar5 = FUN_1800f96c0();
      plVar3 = local_a8;
      if (local_a8 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_a8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_a8)(local_a8);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_a8 + 8))();
          }
        }
      }
      lVar7 = local_98;
      param_2 = local_c8;
      if (iVar5 == 0) {
LAB_18012c37a:
        uVar6 = local_a0;
        local_50 = 0xf;
        local_58 = 0;
        local_68 = 0;
        if (*param_3 != '\0') {
          lVar8 = -1;
          do {
            lVar8 = lVar8 + 1;
          } while (param_3[lVar8] != '\0');
        }
        FUN_180006300(&local_68,param_3,lVar8);
        if ((DAT_1802b3c00 & 1) == 0) {
          DAT_1802b3c00 = DAT_1802b3c00 | 1;
          FUN_1800b4c80();
          atexit(FUN_180202f30);
        }
        if (lVar7 == 0) {
          iVar5 = -0x1fffffff;
        }
        else {
          FUN_1800cb190(&DAT_1802b3c10,&local_c0,param_2);
          plVar3 = local_b8;
          if (local_c0 == 0) {
            if (local_b8 != (longlong *)0x0) {
              LOCK();
              plVar1 = local_b8 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*local_b8)(local_b8);
                LOCK();
                piVar2 = (int *)((longlong)plVar3 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*local_b8 + 8))();
                }
              }
            }
            iVar5 = -0x1ffffffd;
          }
          else {
            local_f8 = (longlong)param_6;
            local_e0 = uVar6;
            iVar5 = FUN_1800f4d30(local_c0,&local_68,local_c4,lVar7);
            plVar3 = local_b8;
            if (local_b8 != (longlong *)0x0) {
              LOCK();
              plVar1 = local_b8 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*local_b8)(local_b8);
                LOCK();
                piVar2 = (int *)((longlong)plVar3 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*local_b8 + 8))();
                }
              }
            }
          }
        }
        if (0xf < local_50) {
          operator_delete((void *)CONCAT71(uStack_67,local_68));
        }
        return iVar5;
      }
    }
  }
  cVar4 = FUN_18001dbc0(4);
  if (cVar4 == '\0') {
    return iVar5;
  }
  uVar6 = FUN_18001db50();
  local_e0 = CONCAT44(local_e0._4_4_,param_6);
  local_e8 = param_5;
  local_f0 = (undefined8 *)CONCAT44(local_f0._4_4_,local_c8);
  local_f8 = CONCAT44(local_f8._4_4_,0xe3f);
  local_d8 = iVar5;
  FUN_180015b40(uVar6,4,"[%s@%d] Module[%d] save image[addr=%llp, len=%d] as sharedmemory fail[%d]",
                "CUserModuleDelegate::SetInputImage");
  return iVar5;
}


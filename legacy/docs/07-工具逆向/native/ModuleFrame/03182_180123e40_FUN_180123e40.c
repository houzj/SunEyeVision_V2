
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180123e40(undefined8 param_1,int *param_2,int *param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong lVar10;
  longlong *plVar11;
  undefined1 auStack_e8 [32];
  undefined4 local_c8;
  int local_c0;
  undefined8 *local_b8;
  longlong *local_a8;
  undefined8 local_a0;
  undefined8 local_98;
  void *local_90 [3];
  ulonglong local_78;
  void *local_70 [3];
  ulonglong local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_98 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  if ((param_2 == (int *)0x0) || (param_3 == (int *)0x0)) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18001db50();
      local_c8 = 0x706;
      FUN_180015b40(uVar8,4,"[%s@%d] Param value is null","CUserModuleDelegate::GetNextModuleList");
    }
    iVar7 = -0x1fffffff;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    iVar3 = *param_2;
    if (iVar3 == -1) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18001db50();
        local_c8 = 0x70d;
        FUN_180015b40(uVar8,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::GetNextModuleList");
      }
      iVar7 = -0x1ffffffa;
    }
    else {
      local_a0 = 0;
      local_a8 = (longlong *)FUN_18001f150();
      FUN_18008e6b0();
      iVar7 = FUN_180046b90();
      plVar11 = local_a8;
      if (iVar7 == 0) {
        memset(param_3,0,0x24484);
        plVar9 = (longlong *)*plVar11;
        if (plVar9 != plVar11) {
          lVar10 = 0;
          iVar7 = 0;
          do {
            FUN_18001ec50(plVar9[2],local_90);
            sprintf_s((char *)(param_3 + (longlong)iVar7 * 0x91 + 2),0x40,"%s");
            if (0xf < local_78) {
              operator_delete(local_90[0]);
            }
            FUN_18001ec90(plVar9[2],local_70);
            sprintf_s((char *)(param_3 + (longlong)iVar7 * 0x91 + 0x12),0x100,"%s");
            if (0xf < local_58) {
              operator_delete(local_70[0]);
            }
            *(undefined4 *)((longlong)param_3 + lVar10 + 4) = *(undefined4 *)(plVar9[2] + 0x2c);
            *param_3 = *param_3 + 1;
            iVar7 = iVar7 + 1;
            lVar10 = lVar10 + 0x244;
            plVar9 = (longlong *)*plVar9;
          } while (plVar9 != plVar11);
        }
        cVar6 = FUN_18001dbc0(1);
        if (cVar6 != '\0') {
          local_b8 = (undefined8 *)FUN_180107310(local_50,param_3);
          if (0xf < (ulonglong)local_b8[3]) {
            local_b8 = (undefined8 *)*local_b8;
          }
          uVar8 = FUN_18001db50();
          local_c8 = 0x72c;
          local_c0 = iVar3;
          FUN_180015b40(uVar8,1,"[%s@%d] [Module %d] %s","CUserModuleDelegate::GetNextModuleList");
          if (0xf < local_38) {
            operator_delete(local_50[0]);
          }
        }
        iVar7 = 0;
      }
      plVar9 = (longlong *)*plVar11;
      *plVar11 = (longlong)plVar11;
      plVar11[1] = (longlong)plVar11;
      if (plVar9 != plVar11) {
        do {
          plVar4 = (longlong *)*plVar9;
          plVar5 = (longlong *)plVar9[3];
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar5 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            plVar11 = local_a8;
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              plVar11 = local_a8;
              if (*piVar2 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
                plVar11 = local_a8;
              }
            }
          }
          operator_delete(plVar9);
          plVar9 = plVar4;
        } while (plVar4 != plVar11);
      }
      operator_delete(plVar11);
    }
  }
  return iVar7;
}


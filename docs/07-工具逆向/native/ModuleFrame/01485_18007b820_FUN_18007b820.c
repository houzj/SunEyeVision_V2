
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18007b820(longlong param_1,longlong *param_2,undefined4 param_3,longlong param_4,
                 longlong *param_5,undefined4 *param_6)

{
  longlong *plVar1;
  int *piVar2;
  uint uVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined1 *puVar9;
  undefined1 auStack_118 [32];
  longlong local_f8;
  longlong *local_f0;
  longlong *local_e8;
  undefined4 local_e0;
  int local_d8;
  undefined1 *local_d0;
  undefined4 local_c8;
  undefined8 *local_c0;
  undefined4 local_b8;
  undefined4 local_b4;
  undefined4 local_b0;
  int local_ac;
  int *local_a8;
  longlong *local_a0;
  undefined8 local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  ulonglong local_50;
  
  local_98 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_b4 = param_3;
  if (((param_4 == 0) || (param_5 == (longlong *)0x0)) || (param_6 == (undefined4 *)0x0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      local_f8 = CONCAT44(local_f8._4_4_,0x2ba);
      FUN_180015b40(uVar7,4,"[%s@%d] Param value is null","CCustomOutputHandler::GetPointset");
    }
    iVar6 = -0x1fffffff;
  }
  else {
    FUN_18007c290(param_1,&local_a8,param_2);
    if (local_a8 == (int *)0x0) {
      cVar5 = FUN_18001dbc0(0);
      if (cVar5 != '\0') {
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (longlong *)*param_2;
        }
        uVar7 = FUN_18001db50();
        local_f8 = CONCAT44(local_f8._4_4_,0x2c2);
        local_f0 = param_2;
        FUN_180015b40(uVar7,0,"[%s@%d] Can not find any subscribe record, output name=%s",
                      "CCustomOutputHandler::GetPointset");
      }
      iVar6 = -0x1ffffce5;
    }
    else {
      lVar8 = 0;
      local_b8 = 0;
      if (*local_a8 == 3) {
        local_ac = local_a8[0x23];
        piVar2 = local_a8 + 0x24;
        local_78 = 0xf;
        local_80 = 0;
        local_90 = 0;
        if ((char)*piVar2 != '\0') {
          lVar8 = -1;
          do {
            lVar8 = lVar8 + 1;
          } while (*(char *)((longlong)piVar2 + lVar8) != '\0');
        }
        FUN_180006300(&local_90,piVar2,lVar8);
        local_b0 = FUN_18007c3c0(param_1,local_a8 + 1,local_b4);
        uVar3 = local_a8[1];
        uVar7 = FUN_18008e7e0(*(undefined8 *)(param_1 + 8));
        local_e8 = (longlong *)&local_b8;
        local_f0 = param_5;
        local_f8 = param_4;
        iVar6 = FUN_1800caf30(uVar7,local_ac,&local_90,local_b0);
        if (iVar6 == 0) {
          if ((uVar3 & 0xfffffffd) == 0) {
            local_b8 = 1;
          }
        }
        else {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            local_c0 = (undefined8 *)FUN_18008f870(&local_70,iVar6);
            if (0xf < (ulonglong)local_c0[3]) {
              local_c0 = (undefined8 *)*local_c0;
            }
            puVar9 = &local_90;
            if (0xf < local_78) {
              puVar9 = (undefined1 *)CONCAT71(uStack_8f,local_90);
            }
            if (0xf < (ulonglong)param_2[3]) {
              param_2 = (longlong *)*param_2;
            }
            uVar7 = FUN_18001db50();
            local_c8 = local_b0;
            local_d8 = local_ac;
            local_e0 = local_b4;
            local_f0 = (longlong *)CONCAT44(local_f0._4_4_,*(undefined4 *)(param_1 + 4));
            local_f8 = CONCAT44(local_f8._4_4_,0x2dd);
            local_e8 = param_2;
            local_d0 = puVar9;
            FUN_180015b40(uVar7,4,
                          "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                          ,"CCustomOutputHandler::GetPointset");
            if (0xf < local_58) {
              operator_delete((void *)CONCAT71(uStack_6f,local_70));
            }
            local_58 = 0xf;
            local_60 = 0;
            local_70 = 0;
          }
        }
        if (0xf < local_78) {
          operator_delete((void *)CONCAT71(uStack_8f,local_90));
        }
      }
      else {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          if (0xf < (ulonglong)param_2[3]) {
            param_2 = (longlong *)*param_2;
          }
          uVar7 = FUN_18001db50();
          local_f8 = CONCAT44(local_f8._4_4_,0x2e4);
          local_f0 = param_2;
          FUN_180015b40(uVar7,4,
                        "[%s@%d] Subscribe parameter error, can not find any match, szName=%s",
                        "CCustomOutputHandler::GetPointset");
        }
        local_b8 = 0;
        iVar6 = -0x1ffffce4;
      }
      *param_6 = local_b8;
    }
    plVar4 = local_a0;
    if (local_a0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_a0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_a0)(local_a0);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_a0 + 8))();
        }
      }
    }
  }
  return iVar6;
}


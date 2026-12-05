
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18007b4f0(longlong param_1,longlong *param_2,undefined4 param_3,undefined8 param_4,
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
  undefined1 auStack_128 [32];
  undefined8 local_108;
  longlong *local_100;
  longlong *local_f8;
  undefined8 local_f0;
  undefined8 local_e8;
  undefined1 *local_e0;
  undefined4 local_d8;
  undefined8 *local_d0;
  undefined4 local_c8;
  undefined4 local_c4;
  undefined4 local_c0;
  int local_bc;
  int *local_b8;
  longlong *local_b0;
  undefined8 local_a8;
  undefined8 local_a0;
  undefined1 local_98;
  undefined7 uStack_97;
  undefined8 local_88;
  ulonglong local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  ulonglong local_58;
  
  local_a0 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  local_c4 = param_3;
  local_a8 = param_4;
  if ((param_5 == (longlong *)0x0) || (param_6 == (undefined4 *)0x0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      local_108 = CONCAT44(local_108._4_4_,0x280);
      FUN_180015b40(uVar7,4,"[%s@%d] Param value is null","CCustomOutputHandler::GetImage");
    }
    iVar6 = -0x1fffffff;
  }
  else {
    FUN_18007c290(param_1,&local_b8,param_2);
    if (local_b8 == (int *)0x0) {
      cVar5 = FUN_18001dbc0(0);
      if (cVar5 != '\0') {
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (longlong *)*param_2;
        }
        uVar7 = FUN_18001db50();
        local_108 = CONCAT44(local_108._4_4_,0x288);
        local_100 = param_2;
        FUN_180015b40(uVar7,0,"[%s@%d] Can not find any subscribe record, output name=%s",
                      "CCustomOutputHandler::GetImage");
      }
      iVar6 = -0x1ffffce5;
    }
    else {
      lVar8 = 0;
      local_c8 = 0;
      if (*local_b8 == 3) {
        iVar6 = local_b8[0x23];
        piVar2 = local_b8 + 0x24;
        local_80 = 0xf;
        local_88 = 0;
        local_98 = 0;
        if ((char)*piVar2 != '\0') {
          lVar8 = -1;
          do {
            lVar8 = lVar8 + 1;
          } while (*(char *)((longlong)piVar2 + lVar8) != '\0');
        }
        local_bc = iVar6;
        FUN_180006300(&local_98,piVar2,lVar8);
        local_c0 = FUN_18007c3c0(param_1,local_b8 + 1,local_c4);
        uVar3 = local_b8[1];
        uVar7 = FUN_18008e7e0();
        local_e8 = 0;
        local_f0 = 0;
        local_f8 = (longlong *)&local_c8;
        local_100 = param_5;
        local_108 = local_a8;
        iVar6 = FUN_1800cadf0(uVar7,iVar6,&local_98,local_c0);
        if (iVar6 == 0) {
          if ((uVar3 & 0xfffffffd) == 0) {
            local_c8 = 1;
          }
        }
        else {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            local_d0 = (undefined8 *)FUN_18008f870(&local_78,iVar6);
            if (0xf < (ulonglong)local_d0[3]) {
              local_d0 = (undefined8 *)*local_d0;
            }
            puVar9 = &local_98;
            if (0xf < local_80) {
              puVar9 = (undefined1 *)CONCAT71(uStack_97,local_98);
            }
            if (0xf < (ulonglong)param_2[3]) {
              param_2 = (longlong *)*param_2;
            }
            uVar7 = FUN_18001db50();
            local_d8 = local_c0;
            local_e8 = CONCAT44(local_e8._4_4_,local_bc);
            local_f0 = CONCAT44(local_f0._4_4_,local_c4);
            local_100 = (longlong *)CONCAT44(local_100._4_4_,*(undefined4 *)(param_1 + 4));
            local_108 = CONCAT44(local_108._4_4_,0x2a3);
            local_f8 = param_2;
            local_e0 = puVar9;
            FUN_180015b40(uVar7,4,
                          "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                          ,"CCustomOutputHandler::GetImage");
            if (0xf < local_60) {
              operator_delete((void *)CONCAT71(uStack_77,local_78));
            }
            local_60 = 0xf;
            local_68 = 0;
            local_78 = 0;
          }
        }
        if (0xf < local_80) {
          operator_delete((void *)CONCAT71(uStack_97,local_98));
        }
      }
      else {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          if (0xf < (ulonglong)param_2[3]) {
            param_2 = (longlong *)*param_2;
          }
          uVar7 = FUN_18001db50();
          local_108 = CONCAT44(local_108._4_4_,0x2aa);
          local_100 = param_2;
          FUN_180015b40(uVar7,4,
                        "[%s@%d] Subscribe parameter error, can not find any match, szName=%s",
                        "CCustomOutputHandler::GetImage");
        }
        local_c8 = 0;
        iVar6 = -0x1ffffce4;
      }
      *param_6 = local_c8;
    }
    plVar4 = local_b0;
    if (local_b0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_b0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_b0)(local_b0);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_b0 + 8))();
        }
      }
    }
  }
  return iVar6;
}


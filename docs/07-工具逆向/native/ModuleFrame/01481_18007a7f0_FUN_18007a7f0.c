
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18007a7f0(undefined4 *param_1,longlong *param_2,undefined4 param_3,int *param_4,
                 undefined4 *param_5)

{
  longlong *plVar1;
  int *piVar2;
  uint uVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  int iVar7;
  undefined8 uVar8;
  char *_Str;
  longlong lVar9;
  undefined1 *puVar10;
  undefined1 auStack_148 [32];
  int *local_128;
  longlong *local_120;
  longlong *local_118;
  undefined4 local_110;
  int local_108;
  undefined1 *local_100;
  undefined4 local_f8;
  undefined8 *local_f0;
  undefined4 local_e8;
  undefined4 local_e4;
  undefined4 local_e0;
  int local_dc;
  longlong local_d8;
  longlong *local_d0;
  int *local_c8;
  longlong *local_c0;
  undefined8 local_b8;
  undefined1 local_b0;
  undefined7 uStack_af;
  undefined8 local_a0;
  ulonglong local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  ulonglong local_50;
  
  local_b8 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_148;
  local_e4 = param_3;
  if ((param_4 == (int *)0x0) || (param_5 == (undefined4 *)0x0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18001db50();
      local_128 = (int *)CONCAT44(local_128._4_4_,0x196);
      FUN_180015b40(uVar8,4,"[%s@%d] Param value is null","CCustomOutputHandler::GetInt");
    }
    iVar6 = -0x1fffffff;
  }
  else {
    FUN_18007c290(param_1,&local_c8);
    if (local_c8 == (int *)0x0) {
      cVar5 = FUN_18001dbc0(0);
      if (cVar5 != '\0') {
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (longlong *)*param_2;
        }
        uVar8 = FUN_18001db50();
        local_128 = (int *)CONCAT44(local_128._4_4_,0x19e);
        local_120 = param_2;
        FUN_180015b40(uVar8,0,"[%s@%d] Can not find any subscribe record, output name=%s",
                      "CCustomOutputHandler::GetInt");
      }
      iVar6 = -0x1ffffce5;
    }
    else {
      iVar6 = 0;
      local_e8 = 0;
      iVar7 = *local_c8;
      if (iVar7 == 1) {
        iVar7 = atoi((char *)(local_c8 + 1));
        *param_4 = iVar7;
        local_e8 = 1;
      }
      else if (iVar7 == 2) {
        uVar8 = FUN_18008e6f0();
        FUN_180108f30(uVar8,&local_d8,*param_1);
        if (local_d8 == 0) {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            uVar8 = FUN_18001db50();
            local_120 = (longlong *)CONCAT44(local_120._4_4_,*param_1);
            local_128 = (int *)CONCAT44(local_128._4_4_,0x1b2);
            FUN_180015b40(uVar8,4,
                          "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d"
                          ,"CCustomOutputHandler::GetInt");
          }
          iVar6 = -0x1ffffcea;
        }
        else {
          _Str = (char *)FUN_18001ec90(local_d8,&local_70);
          if (0xf < *(ulonglong *)(_Str + 0x18)) {
            _Str = *(char **)_Str;
          }
          iVar6 = atoi(_Str);
          *param_4 = iVar6;
          if (0xf < local_58) {
            operator_delete((void *)CONCAT71(uStack_6f,local_70));
          }
          local_58 = 0xf;
          local_60 = 0;
          local_70 = 0;
          local_e8 = 1;
          iVar6 = 0;
        }
        plVar4 = local_d0;
        if (local_d0 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_d0 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_d0)(local_d0);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_d0 + 8))();
            }
          }
        }
      }
      else if (iVar7 == 3) {
        iVar6 = local_c8[0x23];
        local_98 = 0xf;
        local_a0 = 0;
        local_b0 = 0;
        if ((char)local_c8[0x24] != '\0') {
          lVar9 = -1;
          do {
            lVar9 = lVar9 + 1;
          } while (*(char *)((longlong)(local_c8 + 0x24) + lVar9) != '\0');
        }
        local_dc = iVar6;
        FUN_180006300(&local_b0);
        local_e0 = FUN_18007c3c0(param_1,local_c8 + 1,local_e4);
        uVar3 = local_c8[1];
        uVar8 = FUN_18008e7e0(*(undefined8 *)(param_1 + 2));
        local_120 = (longlong *)&local_e8;
        local_128 = param_4;
        iVar6 = FUN_1800ca890(uVar8,iVar6,&local_b0,local_e0);
        if (iVar6 == 0) {
          if ((uVar3 & 0xfffffffd) == 0) {
            local_e8 = 1;
          }
        }
        else {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            local_f0 = (undefined8 *)FUN_18008f870(&local_90,iVar6);
            if (0xf < (ulonglong)local_f0[3]) {
              local_f0 = (undefined8 *)*local_f0;
            }
            puVar10 = &local_b0;
            if (0xf < local_98) {
              puVar10 = (undefined1 *)CONCAT71(uStack_af,local_b0);
            }
            if (0xf < (ulonglong)param_2[3]) {
              param_2 = (longlong *)*param_2;
            }
            uVar8 = FUN_18001db50();
            local_f8 = local_e0;
            local_108 = local_dc;
            local_110 = local_e4;
            local_120 = (longlong *)CONCAT44(local_120._4_4_,param_1[1]);
            local_128 = (int *)CONCAT44(local_128._4_4_,0x1cd);
            local_118 = param_2;
            local_100 = puVar10;
            FUN_180015b40(uVar8,4,
                          "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                          ,"CCustomOutputHandler::GetInt");
            if (0xf < local_78) {
              operator_delete((void *)CONCAT71(uStack_8f,local_90));
            }
            local_78 = 0xf;
            local_80 = 0;
            local_90 = 0;
          }
        }
        if (0xf < local_98) {
          operator_delete((void *)CONCAT71(uStack_af,local_b0));
        }
      }
      else {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          if (0xf < (ulonglong)param_2[3]) {
            param_2 = (longlong *)*param_2;
          }
          uVar8 = FUN_18001db50();
          local_128 = (int *)CONCAT44(local_128._4_4_,0x1d4);
          local_120 = param_2;
          FUN_180015b40(uVar8,4,
                        "[%s@%d] Subscribe parameter error, can not find any match, szName=%s",
                        "CCustomOutputHandler::GetInt");
        }
        local_e8 = 0;
        iVar6 = -0x1ffffce4;
      }
      *param_5 = local_e8;
    }
    plVar4 = local_c0;
    if (local_c0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_c0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_c0)(local_c0);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_c0 + 8))();
        }
      }
    }
  }
  return iVar6;
}


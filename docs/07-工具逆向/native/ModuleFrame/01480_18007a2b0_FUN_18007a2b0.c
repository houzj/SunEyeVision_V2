
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18007a2b0(undefined4 *param_1,int *param_2,undefined4 param_3,char *param_4,int param_5,
                 int *param_6,undefined4 *param_7)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  uint uVar4;
  longlong *plVar5;
  undefined4 uVar6;
  char cVar7;
  int iVar8;
  undefined8 uVar9;
  longlong lVar10;
  longlong lVar11;
  undefined1 *puVar12;
  undefined1 auStack_158 [32];
  char *local_138;
  int *local_130;
  int *local_128;
  undefined4 *local_120;
  int local_118;
  undefined1 *local_110;
  undefined4 local_108;
  undefined8 *local_100;
  undefined4 local_f8;
  undefined4 local_f4;
  longlong local_f0;
  longlong *local_e8;
  int local_e0;
  undefined4 local_dc;
  int *local_d8;
  longlong *local_d0;
  undefined4 *local_c8;
  undefined8 local_c0;
  undefined1 local_b8;
  undefined7 uStack_b7;
  undefined8 local_a8;
  ulonglong local_a0;
  undefined1 local_98;
  undefined7 uStack_97;
  undefined8 local_88;
  ulonglong local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  ulonglong local_58;
  
  local_c0 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  local_c8 = param_7;
  local_f4 = param_3;
  if (((param_4 == (char *)0x0) || (param_6 == (int *)0x0)) || (param_7 == (undefined4 *)0x0)) {
    cVar7 = FUN_18001dbc0(4);
    if (cVar7 != '\0') {
      uVar9 = FUN_18001db50();
      local_138 = (char *)CONCAT44(local_138._4_4_,0x131);
      FUN_180015b40(uVar9,4,"[%s@%d] Param value is null","CCustomOutputHandler::GetString");
    }
    iVar8 = -0x1fffffff;
  }
  else {
    FUN_18007c290(param_1,&local_d8);
    if (local_d8 == (int *)0x0) {
      cVar7 = FUN_18001dbc0(0);
      if (cVar7 != '\0') {
        if (0xf < *(ulonglong *)(param_2 + 6)) {
          param_2 = *(int **)param_2;
        }
        uVar9 = FUN_18001db50();
        local_138 = (char *)CONCAT44(local_138._4_4_,0x139);
        local_130 = param_2;
        FUN_180015b40(uVar9,0,"[%s@%d] Can not find any subscribe record, output name=%s",
                      "CCustomOutputHandler::GetString");
      }
      iVar8 = -0x1ffffce5;
    }
    else {
      iVar8 = 0;
      local_f8 = 0;
      iVar3 = *local_d8;
      if (iVar3 == 1) {
        lVar11 = -1;
        do {
          lVar10 = lVar11;
          lVar11 = lVar10 + 1;
        } while (*(char *)((longlong)local_d8 + lVar10 + 5) != '\0');
        *param_6 = (int)lVar10 + 2;
        if ((int)(lVar10 + 1) < param_5) {
          sprintf_s(param_4,(longlong)param_5,"%s");
          local_f8 = 1;
        }
        else {
          cVar7 = FUN_18001dbc0(4);
          if (cVar7 != '\0') {
            uVar9 = FUN_18001db50();
            local_138 = (char *)CONCAT44(local_138._4_4_,0x148);
            FUN_180015b40(uVar9,4,"[%s@%d] Subscribe constant value, but buffer is not enough",
                          "CCustomOutputHandler::GetString");
          }
          iVar8 = -0x1fffffee;
        }
      }
      else if (iVar3 == 2) {
        uVar9 = FUN_18008e6f0();
        FUN_180108f30(uVar9,&local_f0,*param_1);
        if (local_f0 == 0) {
          cVar7 = FUN_18001dbc0(4);
          if (cVar7 != '\0') {
            uVar9 = FUN_18001db50();
            local_130 = (int *)CONCAT44(local_130._4_4_,*param_1);
            local_138 = (char *)CONCAT44(local_138._4_4_,0x158);
            FUN_180015b40(uVar9,4,
                          "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d"
                          ,"CCustomOutputHandler::GetString");
          }
          iVar8 = -0x1ffffcea;
        }
        else {
          FUN_18001ec90(local_f0,&local_b8);
          *param_6 = (int)local_a8 + 1;
          if ((int)local_a8 < param_5) {
            sprintf_s(param_4,(longlong)param_5,"%s");
            local_f8 = 1;
            iVar8 = 0;
          }
          else {
            cVar7 = FUN_18001dbc0(4);
            if (cVar7 != '\0') {
              uVar9 = FUN_18001db50();
              local_138 = (char *)CONCAT44(local_138._4_4_,0x162);
              FUN_180015b40(uVar9,4,"[%s@%d] Subscribe global value, but buffer is not enough",
                            "CCustomOutputHandler::GetString");
            }
            iVar8 = -0x1fffffee;
          }
          if (0xf < local_a0) {
            operator_delete((void *)CONCAT71(uStack_b7,local_b8));
          }
          local_a0 = 0xf;
          local_a8 = 0;
          local_b8 = 0;
        }
        plVar5 = local_e8;
        if (local_e8 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_e8 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_e8)(local_e8);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_e8 + 8))();
            }
          }
        }
      }
      else if (iVar3 == 3) {
        iVar8 = local_d8[0x23];
        local_80 = 0xf;
        local_88 = 0;
        local_98 = 0;
        if ((char)local_d8[0x24] != '\0') {
          lVar11 = -1;
          do {
            lVar11 = lVar11 + 1;
          } while (*(char *)((longlong)(local_d8 + 0x24) + lVar11) != '\0');
        }
        local_e0 = iVar8;
        FUN_180006300(&local_98);
        local_dc = FUN_18007c3c0(param_1,local_d8 + 1,local_f4);
        uVar4 = local_d8[1];
        uVar9 = FUN_18008e7e0(*(undefined8 *)(param_1 + 2));
        uVar6 = local_dc;
        local_120 = &local_f8;
        local_128 = param_6;
        local_130 = (int *)CONCAT44(local_130._4_4_,param_5);
        local_138 = param_4;
        iVar8 = FUN_1800ca390(uVar9,iVar8,&local_98,local_dc);
        if (iVar8 == 0) {
          if ((uVar4 & 0xfffffffd) == 0) {
            local_f8 = 1;
          }
        }
        else {
          cVar7 = FUN_18001dbc0(4);
          if (cVar7 != '\0') {
            local_100 = (undefined8 *)FUN_18008f870(&local_78,iVar8);
            if (0xf < (ulonglong)local_100[3]) {
              local_100 = (undefined8 *)*local_100;
            }
            puVar12 = &local_98;
            if (0xf < local_80) {
              puVar12 = (undefined1 *)CONCAT71(uStack_97,local_98);
            }
            if (0xf < *(ulonglong *)(param_2 + 6)) {
              param_2 = *(int **)param_2;
            }
            uVar9 = FUN_18001db50();
            local_108 = uVar6;
            local_118 = local_e0;
            local_120 = (undefined4 *)CONCAT44(local_120._4_4_,local_f4);
            local_130 = (int *)CONCAT44(local_130._4_4_,param_1[1]);
            local_138 = (char *)CONCAT44(local_138._4_4_,0x17f);
            local_128 = param_2;
            local_110 = puVar12;
            FUN_180015b40(uVar9,4,
                          "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                          ,"CCustomOutputHandler::GetString");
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
        cVar7 = FUN_18001dbc0(4);
        if (cVar7 != '\0') {
          if (0xf < *(ulonglong *)(param_2 + 6)) {
            param_2 = *(int **)param_2;
          }
          uVar9 = FUN_18001db50();
          local_138 = (char *)CONCAT44(local_138._4_4_,0x186);
          local_130 = param_2;
          FUN_180015b40(uVar9,4,
                        "[%s@%d] Subscribe parameter error, can not find any match, szName=%s",
                        "CCustomOutputHandler::GetString");
        }
        local_f8 = 0;
        iVar8 = -0x1ffffce4;
      }
      *local_c8 = local_f8;
    }
    plVar5 = local_d0;
    if (local_d0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_d0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_d0)(local_d0);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_d0 + 8))();
        }
      }
    }
  }
  return iVar8;
}


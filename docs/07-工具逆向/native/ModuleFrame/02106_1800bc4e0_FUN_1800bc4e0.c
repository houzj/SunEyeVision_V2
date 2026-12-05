
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1800bc4e0(undefined8 param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4,
                       longlong *param_5,char *param_6,int param_7,int *param_8,undefined4 *param_9)

{
  longlong *plVar1;
  int iVar2;
  uint uVar3;
  longlong *plVar4;
  longlong lVar5;
  char cVar6;
  undefined4 uVar7;
  int iVar8;
  uint uVar9;
  undefined8 uVar10;
  int *piVar11;
  ulonglong uVar12;
  longlong lVar13;
  undefined1 auStack_e8 [32];
  char *local_c8;
  int local_c0;
  int *local_b8;
  undefined4 *local_b0;
  undefined4 local_a8 [2];
  undefined4 *local_a0;
  longlong *local_98;
  longlong local_90;
  longlong *local_88;
  undefined *local_80;
  undefined8 local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_78 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  local_a0 = param_9;
  if (((param_6 == (char *)0x0) || (param_8 == (int *)0x0)) || (param_9 == (undefined4 *)0x0)) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar10 = FUN_18001db50();
      local_c8 = (char *)CONCAT44(local_c8._4_4_,0x226);
      FUN_180015b40(uVar10,4,"[%s@%d] Param value is null",
                    "CModuleParamBindingHandler::GetBindingString");
    }
    uVar12 = 0xe0000001;
  }
  else {
    uVar12 = 0;
    local_a8[0] = 0;
    piVar11 = (int *)*param_5;
    iVar2 = *piVar11;
    if (iVar2 == 1) {
      lVar5 = -1;
      do {
        lVar13 = lVar5;
        lVar5 = lVar13 + 1;
      } while (*(char *)((longlong)piVar11 + lVar13 + 5) != '\0');
      *param_8 = (int)lVar13 + 2;
      if ((int)(lVar13 + 1) < param_7) {
        sprintf_s(param_6,(longlong)param_7,"%s");
        local_a8[0] = 1;
      }
      else {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          uVar10 = FUN_18001db50();
          local_c8 = (char *)CONCAT44(local_c8._4_4_,0x235);
          FUN_180015b40(uVar10,4,"[%s@%d] Subscribe constant value, but buffer is not enough",
                        "CModuleParamBindingHandler::GetBindingString");
        }
        uVar12 = 0xe0000012;
      }
    }
    else if (iVar2 == 2) {
      uVar10 = FUN_18008e6f0();
      FUN_18010aa90(uVar10,&local_a0,param_2);
      if (local_a0 == (undefined4 *)0x0) {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          uVar10 = FUN_18001db50();
          local_c8 = (char *)CONCAT44(local_c8._4_4_,0x245);
          local_c0 = param_2;
          FUN_180015b40(uVar10,4,"[%s@%d] Invalid module id[%d], can not find any module from it",
                        "CModuleParamBindingHandler::GetBindingString");
        }
        uVar12 = 0xe0000302;
      }
      else {
        uVar7 = local_a0[10];
        uVar10 = FUN_18008e6f0();
        FUN_180108f30(uVar10,&local_90,uVar7);
        if (local_90 == 0) {
          cVar6 = FUN_18001dbc0(4);
          if (cVar6 != '\0') {
            uVar10 = FUN_18001db50();
            local_c8 = (char *)CONCAT44(local_c8._4_4_,0x24e);
            local_c0 = uVar7;
            FUN_180015b40(uVar10,4,
                          "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d"
                          ,"CModuleParamBindingHandler::GetBindingString");
          }
          uVar12 = 0xe0000316;
        }
        else {
          FUN_18001ec90(local_90,&local_70);
          *param_8 = (int)local_60 + 1;
          if ((int)local_60 < param_7) {
            sprintf_s(param_6,(longlong)param_7,"%s");
            local_a8[0] = 1;
          }
          else {
            cVar6 = FUN_18001dbc0(4);
            if (cVar6 != '\0') {
              uVar10 = FUN_18001db50();
              local_c8 = (char *)CONCAT44(local_c8._4_4_,600);
              FUN_180015b40(uVar10,4,"[%s@%d] Subscribe global value, but buffer is not enough",
                            "CModuleParamBindingHandler::GetBindingString");
            }
            uVar12 = 0xe0000012;
          }
          if (0xf < local_58) {
            operator_delete((void *)CONCAT71(uStack_6f,local_70));
          }
          local_58 = 0xf;
          local_60 = 0;
          local_70 = 0;
        }
        plVar4 = local_88;
        if (local_88 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_88 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_88)(local_88);
            LOCK();
            piVar11 = (int *)((longlong)plVar4 + 0xc);
            *piVar11 = *piVar11 + -1;
            UNLOCK();
            if (*piVar11 == 0) {
              (**(code **)(*local_88 + 8))();
            }
          }
        }
      }
      plVar4 = local_98;
      if (local_98 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_98 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_98)(local_98);
          LOCK();
          piVar11 = (int *)((longlong)plVar4 + 0xc);
          *piVar11 = *piVar11 + -1;
          UNLOCK();
          if (*piVar11 == 0) {
            (**(code **)(*local_98 + 8))();
          }
        }
      }
    }
    else if (iVar2 == 3) {
      iVar2 = piVar11[0x23];
      piVar11 = piVar11 + 0x24;
      local_38 = 0xf;
      local_40 = 0;
      local_50 = 0;
      if ((char)*piVar11 != '\0') {
        uVar12 = 0xffffffffffffffff;
        do {
          uVar12 = uVar12 + 1;
        } while (*(char *)((longlong)piVar11 + uVar12) != '\0');
      }
      FUN_180006300(&local_50,piVar11,uVar12);
      uVar7 = FUN_1800bcdb0();
      uVar3 = *(uint *)(*param_5 + 4);
      cVar6 = FUN_1800bd0b0(*param_5,iVar2);
      if (cVar6 == '\0') {
        uVar10 = FUN_18008e7e0(0);
        local_b0 = local_a8;
        local_b8 = param_8;
        local_c0 = param_7;
        local_c8 = param_6;
        uVar9 = FUN_1800ca390(uVar10,iVar2,&local_50,uVar7);
      }
      else {
        local_80 = &DAT_1802b2208;
        FUN_1801e56b0(&DAT_1802b2208);
        uVar10 = FUN_18008ea30();
        local_b0 = local_a8;
        local_b8 = param_8;
        local_c0 = param_7;
        local_c8 = param_6;
        iVar8 = FUN_1800ca390(uVar10,iVar2,&local_50,uVar7);
        uVar9 = 0;
        if (iVar8 != 0) {
          uVar10 = FUN_18008e7e0(0);
          local_b0 = local_a8;
          local_b8 = param_8;
          local_c0 = param_7;
          local_c8 = param_6;
          uVar9 = FUN_1800ca390(uVar10,iVar2,&local_50,uVar7);
        }
        FUN_1801e5770(&DAT_1802b2208);
        param_9 = local_a0;
      }
      uVar12 = (ulonglong)uVar9;
      if (uVar9 == 0) {
        if ((uVar3 & 0xfffffffd) == 0) {
          local_a8[0] = 1;
        }
      }
      else {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          uVar10 = FUN_18001db50();
          local_c8 = (char *)CONCAT44(local_c8._4_4_,0x282);
          FUN_180015b40(uVar10,4,"[%s@%d] Subscribe variable value, failed",
                        "CModuleParamBindingHandler::GetBindingString");
        }
      }
      if (0xf < local_38) {
        operator_delete((void *)CONCAT71(uStack_4f,local_50));
      }
    }
    else {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar10 = FUN_18001db50();
        local_c8 = (char *)CONCAT44(local_c8._4_4_,0x289);
        FUN_180015b40(uVar10,4,"[%s@%d] Subscribe parameter error, can not find any match",
                      "CModuleParamBindingHandler::GetBindingString");
      }
      local_a8[0] = 0;
      uVar12 = 0xe000031c;
    }
    *param_9 = local_a8[0];
  }
  return uVar12;
}


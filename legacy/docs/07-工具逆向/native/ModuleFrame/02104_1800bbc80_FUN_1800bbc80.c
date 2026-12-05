
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1800bbc80(undefined8 param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4,
                       longlong *param_5,float *param_6,undefined4 *param_7)

{
  longlong *plVar1;
  int iVar2;
  uint uVar3;
  longlong *plVar4;
  char cVar5;
  undefined4 uVar6;
  int iVar7;
  uint uVar8;
  undefined8 uVar9;
  char *_String;
  int *piVar10;
  ulonglong uVar11;
  double dVar12;
  undefined1 auStack_d8 [32];
  float *local_b8;
  undefined4 *local_b0;
  undefined4 local_a8 [2];
  longlong local_a0;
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
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  if ((param_6 == (float *)0x0) || (param_7 == (undefined4 *)0x0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18001db50();
      local_b8 = (float *)CONCAT44(local_b8._4_4_,0x16d);
      FUN_180015b40(uVar9,4,"[%s@%d] Param value is null",
                    "CModuleParamBindingHandler::GetBindingFloat");
    }
    uVar11 = 0xe0000001;
  }
  else {
    uVar11 = 0;
    local_a8[0] = 0;
    piVar10 = (int *)*param_5;
    iVar2 = *piVar10;
    if (iVar2 == 1) {
      dVar12 = atof((char *)(piVar10 + 1));
      *param_6 = (float)dVar12;
      local_a8[0] = 1;
    }
    else if (iVar2 == 2) {
      uVar9 = FUN_18008e6f0();
      FUN_18010aa90(uVar9,&local_a0,param_2);
      if (local_a0 == 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar9 = FUN_18001db50();
          local_b0 = (undefined4 *)CONCAT44(local_b0._4_4_,param_2);
          local_b8 = (float *)CONCAT44(local_b8._4_4_,0x181);
          FUN_180015b40(uVar9,4,"[%s@%d] Invalid module id[%d], can not find any module from it",
                        "CModuleParamBindingHandler::GetBindingFloat");
        }
        uVar11 = 0xe0000302;
      }
      else {
        uVar6 = *(undefined4 *)(local_a0 + 0x28);
        uVar9 = FUN_18008e6f0();
        FUN_180108f30(uVar9,&local_90,uVar6);
        if (local_90 == 0) {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            uVar9 = FUN_18001db50();
            local_b0 = (undefined4 *)CONCAT44(local_b0._4_4_,uVar6);
            local_b8 = (float *)CONCAT44(local_b8._4_4_,0x18a);
            FUN_180015b40(uVar9,4,
                          "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d"
                          ,"CModuleParamBindingHandler::GetBindingFloat");
          }
          uVar11 = 0xe0000316;
        }
        else {
          _String = (char *)FUN_18001ec90(local_90,&local_50);
          if (0xf < *(ulonglong *)(_String + 0x18)) {
            _String = *(char **)_String;
          }
          dVar12 = atof(_String);
          *param_6 = (float)dVar12;
          if (0xf < local_38) {
            operator_delete((void *)CONCAT71(uStack_4f,local_50));
          }
          local_38 = 0xf;
          local_40 = 0;
          local_50 = 0;
          local_a8[0] = 1;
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
            piVar10 = (int *)((longlong)plVar4 + 0xc);
            *piVar10 = *piVar10 + -1;
            UNLOCK();
            if (*piVar10 == 0) {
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
          piVar10 = (int *)((longlong)plVar4 + 0xc);
          *piVar10 = *piVar10 + -1;
          UNLOCK();
          if (*piVar10 == 0) {
            (**(code **)(*local_98 + 8))();
          }
        }
      }
    }
    else if (iVar2 == 3) {
      iVar2 = piVar10[0x23];
      piVar10 = piVar10 + 0x24;
      local_58 = 0xf;
      local_60 = 0;
      local_70 = 0;
      if ((char)*piVar10 != '\0') {
        uVar11 = 0xffffffffffffffff;
        do {
          uVar11 = uVar11 + 1;
        } while (*(char *)((longlong)piVar10 + uVar11) != '\0');
      }
      uVar9 = FUN_180006300(&local_70,piVar10,uVar11);
      uVar6 = FUN_1800bcdb0(uVar9,*param_5 + 4);
      uVar3 = *(uint *)(*param_5 + 4);
      cVar5 = FUN_1800bd0b0(*param_5,iVar2);
      if (cVar5 == '\0') {
        uVar9 = FUN_18008e7e0(0);
        local_b0 = local_a8;
        local_b8 = param_6;
        uVar8 = FUN_1800caab0(uVar9,iVar2,&local_70,uVar6);
      }
      else {
        local_80 = &DAT_1802b2208;
        FUN_1801e56b0(&DAT_1802b2208);
        uVar9 = FUN_18008ea30();
        local_b0 = local_a8;
        local_b8 = param_6;
        iVar7 = FUN_1800caab0(uVar9,iVar2,&local_70,uVar6);
        uVar8 = 0;
        if (iVar7 != 0) {
          uVar9 = FUN_18008e7e0(0);
          local_b0 = local_a8;
          local_b8 = param_6;
          uVar8 = FUN_1800caab0(uVar9,iVar2,&local_70,uVar6);
        }
        FUN_1801e5770(&DAT_1802b2208);
      }
      uVar11 = (ulonglong)uVar8;
      if (uVar8 == 0) {
        if ((uVar3 & 0xfffffffd) == 0) {
          local_a8[0] = 1;
        }
      }
      else {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar9 = FUN_18001db50();
          local_b8 = (float *)CONCAT44(local_b8._4_4_,0x1b2);
          FUN_180015b40(uVar9,4,"[%s@%d] Subscribe variable value, failed",
                        "CModuleParamBindingHandler::GetBindingFloat");
        }
      }
      if (0xf < local_58) {
        operator_delete((void *)CONCAT71(uStack_6f,local_70));
      }
    }
    else {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar9 = FUN_18001db50();
        local_b8 = (float *)CONCAT44(local_b8._4_4_,0x1b9);
        FUN_180015b40(uVar9,4,"[%s@%d] Subscribe parameter error, can not find any match",
                      "CModuleParamBindingHandler::GetBindingFloat");
      }
      local_a8[0] = 0;
      uVar11 = 0xe000031c;
    }
    *param_7 = local_a8[0];
  }
  return uVar11;
}


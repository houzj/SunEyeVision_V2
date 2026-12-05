
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180097a40(void)

{
  longlong *plVar1;
  int iVar2;
  uint uVar3;
  longlong *plVar4;
  longlong lVar5;
  char cVar6;
  undefined4 uVar7;
  uint uVar8;
  undefined8 uVar9;
  int *piVar10;
  ulonglong uVar11;
  longlong lVar12;
  ulonglong uVar13;
  longlong *in_stack_00000028;
  char *in_stack_00000030;
  int in_stack_00000038;
  int *in_stack_00000040;
  undefined4 *in_stack_00000048;
  undefined1 auStack_d8 [32];
  char *local_b8;
  int local_b0;
  int *local_a8;
  undefined4 *local_a0;
  undefined4 local_98 [2];
  longlong local_90;
  longlong *local_88;
  undefined8 local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  ulonglong local_38;
  
  local_80 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  if (((in_stack_00000030 == (char *)0x0) || (in_stack_00000040 == (int *)0x0)) ||
     (in_stack_00000048 == (undefined4 *)0x0)) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18001db50();
      local_b8 = (char *)CONCAT44(local_b8._4_4_,0x35e);
      FUN_180015b40(uVar9,4,"[%s@%d] Param value is null",
                    "CGlobalVarBindingHandler::GetBindingString");
    }
    uVar13 = 0xe0000001;
  }
  else {
    uVar11 = 0;
    uVar13 = 0;
    local_98[0] = 0;
    piVar10 = (int *)*in_stack_00000028;
    iVar2 = *piVar10;
    if (iVar2 == 1) {
      lVar5 = -1;
      do {
        lVar12 = lVar5;
        lVar5 = lVar12 + 1;
      } while (*(char *)((longlong)piVar10 + lVar12 + 5) != '\0');
      *in_stack_00000040 = (int)lVar12 + 2;
      if ((int)(lVar12 + 1) < in_stack_00000038) {
        sprintf_s(in_stack_00000030,(longlong)in_stack_00000038,"%s");
        local_98[0] = 1;
      }
      else {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18001db50();
          local_b8 = (char *)CONCAT44(local_b8._4_4_,0x36d);
          FUN_180015b40(uVar9,4,"[%s@%d] Subscribe constant value, but buffer is not enough",
                        "CGlobalVarBindingHandler::GetBindingString");
        }
        uVar13 = 0xe0000012;
      }
    }
    else if (iVar2 == 2) {
      uVar9 = FUN_18008e6f0();
      FUN_180108f30(uVar9,&local_90,10999);
      if (local_90 == 0) {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18001db50();
          local_b0 = 10999;
          local_b8 = (char *)CONCAT44(local_b8._4_4_,0x37d);
          FUN_180015b40(uVar9,4,
                        "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d"
                        ,"CGlobalVarBindingHandler::GetBindingString");
        }
        uVar13 = 0xe0000316;
      }
      else {
        FUN_18001ec90(local_90,&local_78);
        *in_stack_00000040 = (int)local_68 + 1;
        if ((int)local_68 < in_stack_00000038) {
          sprintf_s(in_stack_00000030,(longlong)in_stack_00000038,"%s");
          local_98[0] = 1;
        }
        else {
          cVar6 = FUN_18001dbc0(4);
          if (cVar6 != '\0') {
            uVar9 = FUN_18001db50();
            local_b8 = (char *)CONCAT44(local_b8._4_4_,0x387);
            FUN_180015b40(uVar9,4,"[%s@%d] Subscribe global value, but buffer is not enough",
                          "CGlobalVarBindingHandler::GetBindingString");
          }
          uVar11 = 0xe0000012;
        }
        if (0xf < local_60) {
          operator_delete((void *)CONCAT71(uStack_77,local_78));
        }
        local_60 = 0xf;
        local_68 = 0;
        local_78 = 0;
        uVar13 = uVar11;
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
    else if (iVar2 == 3) {
      iVar2 = piVar10[0x23];
      piVar10 = piVar10 + 0x24;
      local_40 = 0xf;
      local_48 = 0;
      local_58 = 0;
      if ((char)*piVar10 != '\0') {
        uVar11 = 0xffffffffffffffff;
        do {
          uVar11 = uVar11 + 1;
        } while (*(char *)((longlong)piVar10 + uVar11) != '\0');
      }
      FUN_180006300(&local_58,piVar10,uVar11);
      uVar7 = FUN_180099d00();
      uVar3 = *(uint *)(*in_stack_00000028 + 4);
      uVar9 = FUN_18008e7e0(0);
      local_a0 = local_98;
      local_a8 = in_stack_00000040;
      local_b0 = in_stack_00000038;
      local_b8 = in_stack_00000030;
      uVar8 = FUN_1800ca390(uVar9,iVar2,&local_58,uVar7);
      uVar13 = (ulonglong)uVar8;
      if (uVar8 == 0) {
        if ((uVar3 & 0xfffffffd) == 0) {
          local_98[0] = 1;
        }
      }
      else {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18001db50();
          local_b8 = (char *)CONCAT44(local_b8._4_4_,0x3a3);
          FUN_180015b40(uVar9,4,"[%s@%d] Subscribe variable value, failed",
                        "CGlobalVarBindingHandler::GetBindingString");
        }
      }
      if (0xf < local_40) {
        operator_delete((void *)CONCAT71(uStack_57,local_58));
      }
    }
    else {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18001db50();
        local_b8 = (char *)CONCAT44(local_b8._4_4_,0x3aa);
        FUN_180015b40(uVar9,4,"[%s@%d] Subscribe parameter error, can not find any match",
                      "CGlobalVarBindingHandler::GetBindingString");
      }
      local_98[0] = 0;
      uVar13 = 0xe000031c;
    }
    *in_stack_00000048 = local_98[0];
  }
  return uVar13;
}


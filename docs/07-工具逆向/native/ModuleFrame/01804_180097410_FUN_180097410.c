
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180097410(void)

{
  longlong *plVar1;
  int iVar2;
  uint uVar3;
  longlong *plVar4;
  char cVar5;
  undefined4 uVar6;
  uint uVar7;
  undefined8 uVar8;
  char *_String;
  int *piVar9;
  ulonglong uVar10;
  undefined4 in_R9D;
  double dVar11;
  longlong *in_stack_00000028;
  float *in_stack_00000030;
  undefined4 *in_stack_00000038;
  undefined1 auStack_c8 [32];
  float *local_a8;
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
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  if ((in_stack_00000030 == (float *)0x0) || (in_stack_00000038 == (undefined4 *)0x0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18001db50();
      local_a8 = (float *)CONCAT44(local_a8._4_4_,0x2d4);
      FUN_180015b40(uVar8,4,"[%s@%d] Param value is null",
                    "CGlobalVarBindingHandler::GetBindingFloat");
    }
    uVar10 = 0xe0000001;
  }
  else {
    uVar10 = 0;
    local_98[0] = 0;
    piVar9 = (int *)*in_stack_00000028;
    iVar2 = *piVar9;
    if (iVar2 == 1) {
      dVar11 = atof((char *)(piVar9 + 1));
      *in_stack_00000030 = (float)dVar11;
      local_98[0] = 1;
    }
    else if (iVar2 == 2) {
      uVar8 = FUN_18008e6f0();
      FUN_180108f30(uVar8,&local_90,10999);
      if (local_90 == 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar8 = FUN_18001db50();
          local_a0 = (undefined4 *)CONCAT44(local_a0._4_4_,10999);
          local_a8 = (float *)CONCAT44(local_a8._4_4_,0x2e8);
          FUN_180015b40(uVar8,4,
                        "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d"
                        ,"CGlobalVarBindingHandler::GetBindingFloat");
        }
        uVar10 = 0xe0000316;
      }
      else {
        _String = (char *)FUN_18001ec90(local_90,&local_58);
        if (0xf < *(ulonglong *)(_String + 0x18)) {
          _String = *(char **)_String;
        }
        dVar11 = atof(_String);
        *in_stack_00000030 = (float)dVar11;
        if (0xf < local_40) {
          operator_delete((void *)CONCAT71(uStack_57,local_58));
        }
        local_40 = 0xf;
        local_48 = 0;
        local_58 = 0;
        local_98[0] = 1;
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
          piVar9 = (int *)((longlong)plVar4 + 0xc);
          *piVar9 = *piVar9 + -1;
          UNLOCK();
          if (*piVar9 == 0) {
            (**(code **)(*local_88 + 8))();
          }
        }
      }
    }
    else if (iVar2 == 3) {
      iVar2 = piVar9[0x23];
      piVar9 = piVar9 + 0x24;
      local_60 = 0xf;
      local_68 = 0;
      local_78 = 0;
      if ((char)*piVar9 != '\0') {
        uVar10 = 0xffffffffffffffff;
        do {
          uVar10 = uVar10 + 1;
        } while (*(char *)((longlong)piVar9 + uVar10) != '\0');
      }
      uVar8 = FUN_180006300(&local_78,piVar9,uVar10);
      uVar6 = FUN_180099d00(uVar8,*in_stack_00000028 + 4,in_R9D);
      uVar3 = *(uint *)(*in_stack_00000028 + 4);
      uVar8 = FUN_18008e7e0(0);
      local_a0 = local_98;
      local_a8 = in_stack_00000030;
      uVar7 = FUN_1800caab0(uVar8,iVar2,&local_78,uVar6);
      uVar10 = (ulonglong)uVar7;
      if (uVar7 == 0) {
        if ((uVar3 & 0xfffffffd) == 0) {
          local_98[0] = 1;
        }
      }
      else {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar8 = FUN_18001db50();
          local_a8 = (float *)CONCAT44(local_a8._4_4_,0x302);
          FUN_180015b40(uVar8,4,"[%s@%d] Subscribe variable value, failed",
                        "CGlobalVarBindingHandler::GetBindingFloat");
        }
      }
      if (0xf < local_60) {
        operator_delete((void *)CONCAT71(uStack_77,local_78));
      }
    }
    else {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar8 = FUN_18001db50();
        local_a8 = (float *)CONCAT44(local_a8._4_4_,0x309);
        FUN_180015b40(uVar8,4,"[%s@%d] Subscribe parameter error, can not find any match",
                      "CGlobalVarBindingHandler::GetBindingFloat");
      }
      local_98[0] = 0;
      uVar10 = 0xe000031c;
    }
    *in_stack_00000038 = local_98[0];
  }
  return uVar10;
}


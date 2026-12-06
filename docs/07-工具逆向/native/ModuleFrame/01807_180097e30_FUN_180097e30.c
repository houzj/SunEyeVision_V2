
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180097e30(void)

{
  uint uVar1;
  char cVar2;
  undefined4 uVar3;
  int iVar4;
  undefined8 uVar5;
  int *piVar6;
  longlong lVar7;
  longlong *in_stack_00000028;
  undefined8 in_stack_00000030;
  longlong in_stack_00000038;
  undefined4 *in_stack_00000040;
  undefined8 in_stack_00000048;
  undefined1 auStack_b8 [32];
  undefined8 local_98;
  longlong local_90;
  undefined4 *local_88;
  undefined8 local_80;
  undefined8 local_78;
  undefined4 local_68 [2];
  undefined8 local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  ulonglong local_38;
  
  local_60 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if ((in_stack_00000038 == 0) || (in_stack_00000040 == (undefined4 *)0x0)) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18001db50();
      local_98 = CONCAT44(local_98._4_4_,0x3bc);
      FUN_180015b40(uVar5,4,"[%s@%d] Param value is null",
                    "CGlobalVarBindingHandler::GetBindingImage");
    }
    iVar4 = -0x1fffffff;
  }
  else {
    lVar7 = 0;
    uVar3 = 0;
    local_68[0] = 0;
    piVar6 = (int *)*in_stack_00000028;
    if (*piVar6 == 3) {
      iVar4 = piVar6[0x23];
      piVar6 = piVar6 + 0x24;
      local_40 = 0xf;
      local_48 = 0;
      local_58 = 0;
      if ((char)*piVar6 != '\0') {
        lVar7 = -1;
        do {
          lVar7 = lVar7 + 1;
        } while (*(char *)((longlong)piVar6 + lVar7) != '\0');
      }
      FUN_180006300(&local_58,piVar6,lVar7);
      uVar3 = FUN_180099d00();
      uVar1 = *(uint *)(*in_stack_00000028 + 4);
      uVar5 = FUN_18008e7e0(0);
      local_78 = 0x40;
      local_80 = in_stack_00000048;
      local_88 = local_68;
      local_90 = in_stack_00000038;
      local_98 = in_stack_00000030;
      iVar4 = FUN_1800cadf0(uVar5,iVar4,&local_58,uVar3);
      if (iVar4 == 0) {
        uVar3 = local_68[0];
        if ((uVar1 & 0xfffffffd) == 0) {
          uVar3 = 1;
        }
      }
      else {
        cVar2 = FUN_18001dbc0(4);
        uVar3 = local_68[0];
        if (cVar2 != '\0') {
          uVar5 = FUN_18001db50();
          local_98 = CONCAT44(local_98._4_4_,0x3d6);
          FUN_180015b40(uVar5,4,"[%s@%d] Subscribe variable value, failed",
                        "CGlobalVarBindingHandler::GetBindingImage");
          uVar3 = local_68[0];
        }
      }
      if (0xf < local_40) {
        operator_delete((void *)CONCAT71(uStack_57,local_58));
      }
    }
    else {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18001db50();
        local_98 = CONCAT44(local_98._4_4_,0x3dd);
        FUN_180015b40(uVar5,4,"[%s@%d] Subscribe parameter error, can not find any match",
                      "CGlobalVarBindingHandler::GetBindingImage");
      }
      iVar4 = -0x1ffffce4;
    }
    *in_stack_00000040 = uVar3;
  }
  return iVar4;
}


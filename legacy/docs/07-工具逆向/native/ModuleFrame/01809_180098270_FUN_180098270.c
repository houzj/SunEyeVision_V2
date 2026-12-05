
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180098270(void)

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
  undefined1 auStack_98 [32];
  undefined8 local_78;
  longlong local_70;
  undefined4 *local_68;
  undefined4 local_58 [2];
  undefined8 local_50;
  undefined1 local_48;
  undefined7 uStack_47;
  undefined8 local_38;
  ulonglong local_30;
  ulonglong local_28;
  
  local_50 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if ((in_stack_00000038 == 0) || (in_stack_00000040 == (undefined4 *)0x0)) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18001db50();
      local_78 = CONCAT44(local_78._4_4_,0x420);
      FUN_180015b40(uVar5,4,"[%s@%d] Param value is null",
                    "CGlobalVarBindingHandler::GetBindingBytes");
    }
    iVar4 = -0x1fffffff;
  }
  else {
    lVar7 = 0;
    uVar3 = 0;
    local_58[0] = 0;
    piVar6 = (int *)*in_stack_00000028;
    if (*piVar6 == 3) {
      iVar4 = piVar6[0x23];
      piVar6 = piVar6 + 0x24;
      local_30 = 0xf;
      local_38 = 0;
      local_48 = 0;
      if ((char)*piVar6 != '\0') {
        lVar7 = -1;
        do {
          lVar7 = lVar7 + 1;
        } while (*(char *)((longlong)piVar6 + lVar7) != '\0');
      }
      FUN_180006300(&local_48,piVar6,lVar7);
      uVar3 = FUN_180099d00();
      uVar1 = *(uint *)(*in_stack_00000028 + 4);
      uVar5 = FUN_18008e7e0(0);
      local_68 = local_58;
      local_70 = in_stack_00000038;
      local_78 = in_stack_00000030;
      iVar4 = FUN_1800cb060(uVar5,iVar4,&local_48,uVar3);
      if (iVar4 == 0) {
        uVar3 = local_58[0];
        if ((uVar1 & 0xfffffffd) == 0) {
          uVar3 = 1;
        }
      }
      else {
        cVar2 = FUN_18001dbc0(4);
        uVar3 = local_58[0];
        if (cVar2 != '\0') {
          uVar5 = FUN_18001db50();
          local_78 = CONCAT44(local_78._4_4_,0x43a);
          FUN_180015b40(uVar5,4,"[%s@%d] Subscribe variable value, failed",
                        "CGlobalVarBindingHandler::GetBindingBytes");
          uVar3 = local_58[0];
        }
      }
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
    }
    else {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18001db50();
        local_78 = CONCAT44(local_78._4_4_,0x441);
        FUN_180015b40(uVar5,4,"[%s@%d] Subscribe parameter error, can not find any match",
                      "CGlobalVarBindingHandler::GetBindingBytes");
      }
      iVar4 = -0x1ffffce4;
    }
    *in_stack_00000040 = uVar3;
  }
  return iVar4;
}


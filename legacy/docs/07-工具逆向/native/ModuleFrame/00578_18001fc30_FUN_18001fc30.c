
bool FUN_18001fc30(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  longlong lVar2;
  int iVar3;
  longlong local_res8;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    FUN_1801e56b0(param_1 + 0x18);
    lVar2 = *(longlong *)(param_1 + 8);
    plVar1 = (longlong *)(param_1 + 8);
    local_res8 = FUN_1800202d0(plVar1,param_2);
    if ((local_res8 == *plVar1) || (iVar3 = FUN_180020a60(param_2,local_res8 + 0x20), iVar3 < 0)) {
      local_res8 = *plVar1;
    }
    FUN_1801e5770(param_1 + 0x18);
    return local_res8 != lVar2;
  }
  return false;
}


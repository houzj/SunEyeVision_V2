
undefined8 * FUN_1801b3060(longlong *param_1,undefined8 *param_2,undefined8 param_3)

{
  undefined8 uVar1;
  int iVar2;
  undefined8 *puVar3;
  longlong local_res8;
  undefined8 local_18;
  undefined4 uStack_10;
  
  local_18 = 0;
  uStack_10 = 0;
  local_res8 = FUN_1801b36d0(param_1,param_3);
  if ((local_res8 == *param_1) || (iVar2 = FUN_180020a60(param_3,local_res8 + 0x20), iVar2 < 0)) {
    local_res8 = *param_1;
  }
  if (local_res8 == *param_1) {
    puVar3 = &local_18;
  }
  else {
    puVar3 = (undefined8 *)(local_res8 + 0x40);
  }
  uVar1 = puVar3[1];
  *param_2 = *puVar3;
  param_2[1] = uVar1;
  return param_2;
}


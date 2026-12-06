
undefined8 FUN_1801a6250(longlong *param_1,undefined4 *param_2)

{
  undefined4 uVar1;
  undefined4 *puVar2;
  undefined8 uVar3;
  undefined4 local_res8 [8];
  
  if (3 < (uint)((int)param_1[1] - (int)*param_1)) {
    puVar2 = (undefined4 *)*param_1;
    *param_1 = (longlong)(puVar2 + 1);
    uVar1 = *puVar2;
    *param_2 = uVar1;
    return CONCAT71((uint7)(uint3)((uint)uVar1 >> 8),1);
  }
  uVar3 = FUN_1801a5e10(param_1,local_res8,4);
  if ((char)uVar3 == '\0') {
    return uVar3;
  }
  *param_2 = local_res8[0];
  return CONCAT71((uint7)(uint3)((uint)local_res8[0] >> 8),1);
}


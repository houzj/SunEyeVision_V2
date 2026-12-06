
undefined8 * FUN_1801ae370(longlong param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 local_res8 [4];
  undefined4 local_38;
  undefined4 uStack_34;
  undefined8 uStack_30;
  undefined8 local_28;
  undefined8 uStack_20;
  undefined8 local_18;
  
  if (*(char *)(param_1 + 0xc) == '\0') {
    puVar1 = (undefined8 *)FUN_1801a9560(*(undefined8 *)(param_1 + 0x10),&local_38);
    uStack_30 = *puVar1;
    local_28 = puVar1[1];
    uStack_20 = puVar1[2];
    local_18 = puVar1[3];
    local_38 = 2;
    local_res8[0] = 0;
  }
  else {
    FUN_1801ae640(*(undefined8 *)(param_1 + 0x10),local_res8);
    local_38 = 1;
    uStack_30 = 0;
    local_18 = 0;
  }
  *param_2 = CONCAT44(uStack_34,local_38);
  param_2[1] = uStack_30;
  param_2[2] = local_28;
  param_2[3] = uStack_20;
  param_2[4] = local_18;
  param_2[5] = local_res8[0];
  return param_2;
}


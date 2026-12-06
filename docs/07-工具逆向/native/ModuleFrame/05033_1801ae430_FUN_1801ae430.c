
undefined4 * FUN_1801ae430(longlong param_1,undefined4 *param_2)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined4 local_78;
  undefined4 uStack_74;
  undefined8 local_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 local_48;
  undefined4 local_40 [2];
  undefined8 local_38;
  undefined8 uStack_30;
  undefined8 local_28;
  undefined8 uStack_20;
  undefined8 local_18;
  
  local_78 = 0;
  if (*(char *)(param_1 + 0xc) == '\0') {
    puVar5 = (undefined8 *)FUN_1801a9560(*(undefined8 *)(param_1 + 0x10),&local_70);
    local_40[0] = 2;
    local_18 = 0;
    local_70 = *puVar5;
    uStack_68 = puVar5[1];
    uStack_58 = puVar5[3];
    uStack_60 = puVar5[2];
    local_38 = *puVar5;
    uStack_30 = puVar5[1];
    puVar6 = (undefined8 *)local_40;
    local_28 = puVar5[2];
    uStack_20 = puVar5[3];
  }
  else {
    FUN_1801ae640(*(undefined8 *)(param_1 + 0x10),&local_78);
    local_70 = CONCAT44(local_70._4_4_,1);
    local_48 = CONCAT44(uStack_74,local_78);
    uStack_68 = 0;
    uStack_50 = 0;
    puVar6 = &local_70;
  }
  uVar1 = puVar6[1];
  uVar2 = puVar6[2];
  uVar3 = puVar6[3];
  uVar4 = puVar6[4];
  *param_2 = *(undefined4 *)puVar6;
  *(undefined8 *)(param_2 + 10) = puVar6[5];
  *(undefined8 *)(param_2 + 2) = uVar1;
  *(undefined8 *)(param_2 + 4) = uVar2;
  *(undefined8 *)(param_2 + 6) = uVar3;
  *(undefined8 *)(param_2 + 8) = uVar4;
  return param_2;
}


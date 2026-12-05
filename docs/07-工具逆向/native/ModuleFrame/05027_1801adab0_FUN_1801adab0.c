
undefined4 * FUN_1801adab0(longlong param_1,undefined4 *param_2)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 local_78;
  undefined8 uStack_70;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 local_50;
  undefined4 local_48;
  undefined4 local_40 [2];
  undefined8 local_38;
  undefined8 uStack_20;
  undefined8 local_18;
  
  puVar5 = &local_78;
  local_48 = 0;
  if (*(char *)(param_1 + 0xc) == '\0') {
    local_78 = 0;
    uStack_60 = 0;
    local_40[0] = 2;
    local_38 = 0;
    local_18 = 0;
    puVar5 = (undefined8 *)local_40;
    uStack_20 = 0;
  }
  else {
    local_78 = CONCAT44(local_78._4_4_,1);
    uStack_70 = 0;
    uStack_58 = 0;
    local_50 = **(undefined8 **)(param_1 + 0x10);
  }
  uVar1 = *(undefined8 *)((longlong)puVar5 + 8);
  uVar2 = *(undefined8 *)((longlong)puVar5 + 0x10);
  uVar3 = *(undefined8 *)((longlong)puVar5 + 0x18);
  uVar4 = *(undefined8 *)((longlong)puVar5 + 0x20);
  *param_2 = *(undefined4 *)puVar5;
  *(undefined8 *)(param_2 + 10) = *(undefined8 *)((longlong)puVar5 + 0x28);
  *(undefined8 *)(param_2 + 2) = uVar1;
  *(undefined8 *)(param_2 + 4) = uVar2;
  *(undefined8 *)(param_2 + 6) = uVar3;
  *(undefined8 *)(param_2 + 8) = uVar4;
  return param_2;
}


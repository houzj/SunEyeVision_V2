
undefined4 * FUN_1806ff450(longlong param_1,undefined4 *param_2)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined4 uStack_48;
  undefined4 auStack_40 [2];
  undefined8 uStack_38;
  undefined8 uStack_20;
  undefined8 uStack_18;
  
  puVar5 = &uStack_78;
  uStack_48 = 0;
  if (*(char *)(param_1 + 0xc) == '\0') {
    uStack_78 = 0;
    uStack_60 = 0;
    auStack_40[0] = 2;
    uStack_38 = 0;
    uStack_18 = 0;
    puVar5 = (undefined8 *)auStack_40;
    uStack_20 = 0;
  }
  else {
    uStack_78 = CONCAT44(uStack_78._4_4_,1);
    uStack_70 = 0;
    uStack_58 = 0;
    uStack_50 = **(undefined8 **)(param_1 + 0x10);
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

